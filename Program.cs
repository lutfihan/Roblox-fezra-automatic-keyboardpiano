using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using Silk.NET.Input;
using Silk.NET.OpenGL;
using Silk.NET.OpenGL.Extensions.ImGui;
using Silk.NET.Windowing;
using ImGuiNET;

namespace FezraKeyboardPiano
{
    static class Program
    {
        private static IWindow? _window;
        private static GL? _gl;
        private static IInputContext? _input;
        private static ImGuiController? _imgui;

        // Song lists
        private static List<SongPreset> _allPresets = new List<SongPreset>();
        private static List<SongPreset> _filteredPresets = new List<SongPreset>();
        private static string[] _presetTitles = Array.Empty<string>();

        // UI State Variables
        private static string _searchQuery = "";
        private static int _selectedPresetIndex = 0;
        private static string _sheetText = "Notaları buraya yapıştırın veya listeden seçin...";
        private static int _baseDelay = 200;
        private static int _countdownSec = 3;
        private static int _transpose = 0;
        private static string _statusText = "Haz\u0131r";
        private static Vector4 _statusColor = new Vector4(1f, 1f, 1f, 1f); // White

        // Autoplay thread state
        private static CancellationTokenSource? _cts;
        private static bool _isPlaying = false;
        private static int _currentPlayingIndex = 0;
        private static int _totalPlayingCount = 0;

        // Interactive keys highlight and animation states
        private static readonly HashSet<char> _activeNotes = new HashSet<char>();
        private static readonly object _activeNotesLock = new object();
        private static readonly float[] _keyIntensities = new float[61];

        // Modal windows states
        private static bool _showGuideModal = false;
        private static bool _showAddSongModal = false;

        // Add Custom Song Fields
        private static string _newSongTitle = "";
        private static string _newSongSheet = "";
        private static int _newSongDelay = 200;

        [STAThread]
        static void Main()
        {
            // Load base presets and custom songs
            LoadAllSongs();

            // Initialize MIDI Audio Synth
            MidiPlayer.Initialize();

            // Set up Silk.NET window options
            var options = WindowOptions.Default;
            options.Size = new Silk.NET.Maths.Vector2D<int>(980, 680);
            options.Title = "FEZRA KEYBOARD PIANO";
            options.WindowBorder = WindowBorder.Fixed;
            options.WindowState = WindowState.Normal;
            options.API = new GraphicsAPI(ContextAPI.OpenGL, ContextProfile.Compatability, ContextFlags.Default, new APIVersion(3, 3));

            _window = Window.Create(options);

            _window.Load += OnLoad;
            _window.Render += OnRender;
            _window.Closing += OnClosing;

            // Start global low-level keyboard hook for F8 acil durdurma
            GlobalKeyboardHook.Start(() =>
            {
                StopPlayback();
            });

            _window.Run();
        }

        private static void LoadAllSongs()
        {
            _allPresets.Clear();
            _allPresets.AddRange(SongLibrary.GetPresets());
            _allPresets.AddRange(SongPersistence.LoadCustomSongs());

            FilterSongs();
        }

        private static void FilterSongs()
        {
            string query = _searchQuery.Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(query))
            {
                _filteredPresets = new List<SongPreset>(_allPresets);
            }
            else
            {
                _filteredPresets = _allPresets.Where(s => s.Title.ToLowerInvariant().Contains(query)).ToList();
            }

            _presetTitles = _filteredPresets.Select(p => p.Title).ToArray();

            // Reset selection safely
            if (_selectedPresetIndex < 0 || _selectedPresetIndex >= _filteredPresets.Count)
            {
                _selectedPresetIndex = 0;
            }

            LoadSelectedSongData();
        }

        private static void LoadSelectedSongData()
        {
            if (_filteredPresets.Count > 0 && _selectedPresetIndex >= 0 && _selectedPresetIndex < _filteredPresets.Count)
            {
                var song = _filteredPresets[_selectedPresetIndex];
                _sheetText = song.Sheet;
                _baseDelay = song.DefaultDelayMs;
            }
            else
            {
                _sheetText = "";
            }
        }

        private static void OnLoad()
        {
            if (_window == null) return;

            _gl = _window.CreateOpenGL();
            _input = _window.CreateInput();

            // Initialize ImGuiController with custom font settings for Turkish characters
            _imgui = new ImGuiController(_gl, _window, _input, () =>
            {
                var io = ImGui.GetIO();
                string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Fonts", "segoeui.ttf");
                if (File.Exists(fontPath))
                {
                    unsafe
                    {
                        // Pin custom glyph ranges for Latin default + Turkish specific characters
                        ushort[] customRanges = new ushort[] {
                            0x0020, 0x00FF, // Default Latin range (includes ç, Ç, ö, Ö, ü, Ü)
                            0x011E, 0x011F, // Ğ, ğ
                            0x0130, 0x0131, // İ, ı
                            0x015E, 0x015F, // Ş, ş
                            0 // Null terminator
                        };
                        fixed (ushort* rangesPtr = customRanges)
                        {
                            io.Fonts.AddFontFromFileTTF(fontPath, 17.5f, null, (IntPtr)rangesPtr);
                        }
                    }
                }
            });

            // Configure input listeners for interactive key highlighting
            if (_input.Keyboards.Count > 0)
            {
                var kb = _input.Keyboards[0];
                kb.KeyDown += OnKeyDown;
                kb.KeyUp += OnKeyUp;
            }

            // Customize ImGui Theme to gamer neon dark aesthetics
            CustomizeImGuiTheme();
        }

        private static void OnClosing()
        {
            GlobalKeyboardHook.Stop();
            StopPlayback();
            MidiPlayer.Shutdown();

            _imgui?.Dispose();
            _input?.Dispose();
            _gl?.Dispose();
        }

        private static void OnRender(double delta)
        {
            if (_imgui == null || _gl == null) return;

            // Update smooth fade animations for visualizer keys
            float dt = (float)delta;
            lock (_activeNotesLock)
            {
                for (int i = 0; i < 61; i++)
                {
                    char noteChar = PianoSheetParser.ChromaticKeys[i];
                    if (_activeNotes.Contains(noteChar))
                    {
                        _keyIntensities[i] = 1.0f; // full brightness when active
                    }
                    else
                    {
                        // fade out intensity gradually over ~0.33 seconds
                        _keyIntensities[i] = Math.Max(0.0f, _keyIntensities[i] - dt * 3.0f);
                    }
                }
            }

            // Pulsing status text animation while playing
            if (_isPlaying && _window != null)
            {
                float pulse = (float)(Math.Sin(_window.Time * 6.0) + 1.0) / 2.0f; // Oscillation between 0.0 and 1.0
                // Interpolate status text color from bright neon green to a softer darker green
                _statusColor = new Vector4(
                    0f + (0.15f - 0f) * pulse,
                    0.95f + (0.55f - 0.95f) * pulse,
                    0.45f + (0.25f - 0.45f) * pulse,
                    1.0f
                );
            }

            _imgui.Update((float)delta);

            _gl.ClearColor(0.08f, 0.08f, 0.1f, 1f); // deep space dark
            _gl.Clear((uint)ClearBufferMask.ColorBufferBit);

            // Draw full client dashboard ImGui Window
            ImGui.SetNextWindowPos(Vector2.Zero);
            ImGui.SetNextWindowSize(new Vector2(_window?.Size.X ?? 980, _window?.Size.Y ?? 680));
            ImGui.Begin("FezraDashboard", 
                ImGuiWindowFlags.NoTitleBar | 
                ImGuiWindowFlags.NoResize | 
                ImGuiWindowFlags.NoMove | 
                ImGuiWindowFlags.NoCollapse | 
                ImGuiWindowFlags.NoBringToFrontOnFocus | 
                ImGuiWindowFlags.NoNavFocus);

            // Draw header bar inside ImGui
            ImGui.TextColored(new Vector4(0.35f, 0.40f, 0.95f, 1f), "FEZRA KEYBOARD PIANO"); // Discord blue accent
            ImGui.SameLine();
            ImGui.TextColored(new Vector4(0.6f, 0.6f, 0.6f, 1f), "| Roblox Auto Player");

            // Header actions: Guide & Add Custom Song (ASCII icons to prevent missing emoji glyph errors)
            ImGui.SameLine(ImGui.GetWindowWidth() - 170);
            if (ImGui.Button("Nas\u0131l \u00c7al\u0131n\u0131r?"))
            {
                _showGuideModal = true;
            }

            ImGui.SameLine(ImGui.GetWindowWidth() - 320);
            if (ImGui.Button("Yeni \u015eark\u0131 Ekle"))
            {
                _showAddSongModal = true;
            }

            ImGui.Separator();
            ImGui.Spacing();

            // Split into Left and Right Columns
            float windowW = ImGui.GetWindowWidth();
            float leftColW = windowW - 350f;
            if (leftColW < 400f) leftColW = 400f;

            ImGui.BeginChild("LeftColumn", new Vector2(leftColW, 420), false);
            {
                // Search box
                ImGui.TextColored(new Vector4(0.35f, 0.40f, 0.95f, 1f), "\u015eark\u0131 Arama:");
                ImGui.SetNextItemWidth(-1);
                if (ImGui.InputText("##SearchBox", ref _searchQuery, 100))
                {
                    FilterSongs();
                }

                ImGui.Spacing();

                // Dropdown presets
                ImGui.Text("Haz\u0131r \u015eark\u0131lar:");
                ImGui.SetNextItemWidth(-1);
                if (ImGui.Combo("##PresetsCombo", ref _selectedPresetIndex, _presetTitles, _presetTitles.Length))
                {
                    LoadSelectedSongData();
                }

                ImGui.Spacing();

                // Notes sheet text editor
                ImGui.Text("Notalar (Sheet):");
                ImGui.InputTextMultiline("##SheetText", ref _sheetText, 200000, new Vector2(-1, 280));
            }
            ImGui.EndChild();

            ImGui.SameLine();
            ImGui.SetCursorPosX(leftColW + 25f);

            ImGui.BeginChild("RightColumn", new Vector2(300, 420), false);
            {
                ImGui.Text("AYARLAR");
                ImGui.Separator();
                ImGui.Spacing();

                // Sliders
                ImGui.Text("Ana Nota Gecikmesi (ms):");
                ImGui.SetNextItemWidth(-1);
                ImGui.SliderInt("##DelaySlider", ref _baseDelay, 50, 800);

                ImGui.Spacing();

                ImGui.Text("Ba\u015flama Gecikmesi (sn):");
                ImGui.SetNextItemWidth(-1);
                ImGui.SliderInt("##CountdownSlider", ref _countdownSec, 1, 5);

                ImGui.Spacing();

                ImGui.Text("Transpoze (Yar\u0131m Ton):");
                ImGui.SetNextItemWidth(-1);
                ImGui.SliderInt("##TransposeSlider", ref _transpose, -12, 12);

                ImGui.Spacing();

                // Audio configuration
                bool audioEnabled = MidiPlayer.IsEnabled;
                if (ImGui.Checkbox("Ses Aktif (MIDI)", ref audioEnabled))
                {
                    MidiPlayer.IsEnabled = audioEnabled;
                }

                ImGui.Spacing();
                ImGui.Spacing();

                // Play & Stop buttons
                if (_isPlaying)
                {
                    ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.2f, 0.2f, 0.2f, 1f));
                    ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.2f, 0.2f, 0.2f, 1f));
                    ImGui.Button("OTOMAT\u0130K \u00c7AL", new Vector2(-1, 45));
                    ImGui.PopStyleColor(2);
                }
                else
                {
                    ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.35f, 0.40f, 0.95f, 1f)); // Discord Blurple
                    ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.42f, 0.48f, 1.00f, 1f));
                    if (ImGui.Button("OTOMAT\u0130K \u00c7AL", new Vector2(-1, 45)))
                    {
                        StartPlayback();
                    }
                    ImGui.PopStyleColor(2);
                }

                ImGui.Spacing();

                if (!_isPlaying)
                {
                    ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.2f, 0.2f, 0.2f, 1f));
                    ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.2f, 0.2f, 0.2f, 1f));
                    ImGui.Button("DURDUR (F8)", new Vector2(-1, 45));
                    ImGui.PopStyleColor(2);
                }
                else
                {
                    ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.85f, 0.25f, 0.30f, 1f)); // Discord Red
                    ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.95f, 0.30f, 0.35f, 1f));
                    if (ImGui.Button("DURDUR (F8)", new Vector2(-1, 45)))
                    {
                        StopPlayback();
                    }
                    ImGui.PopStyleColor(2);
                }

                ImGui.Spacing();
                ImGui.Spacing();

                // Status Bar
                ImGui.Text("DURUM:");
                ImGui.SetNextWindowBgAlpha(0.2f);
                ImGui.BeginChild("StatusFrame", new Vector2(-1, 55), true);
                {
                    ImGui.SetCursorPosY(18);
                    ImGui.SetCursorPosX(10);
                    ImGui.TextColored(_statusColor, _statusText);
                }
                ImGui.EndChild();
            }
            ImGui.EndChild();

            ImGui.Spacing();
            ImGui.Separator();
            ImGui.Spacing();

            // Draw Keyboard Visualizer at the bottom
            DrawKeyboardVisualizer();

            // Handle Modal Windows
            DrawGuideModal();
            DrawAddSongModal();

            ImGui.End();

            _imgui.Render();
        }

        private static void DrawKeyboardVisualizer()
        {
            ImGui.TextColored(new Vector4(0.6f, 0.6f, 0.6f, 1f), "G\u00f6rsel Piyano Klavyesi:");

            var drawList = ImGui.GetWindowDrawList();
            Vector2 screenPos = ImGui.GetCursorScreenPos();
            float canvasW = ImGui.GetContentRegionAvail().X;
            float canvasH = 110f;

            // Draw visualizer border/background
            drawList.AddRectFilled(screenPos, screenPos + new Vector2(canvasW, canvasH), ImGui.GetColorU32(ImGuiCol.FrameBg), 4f);

            int wCount = 36;
            float kW = canvasW / wCount;
            float kbW = kW * 0.6f;
            float kbH = canvasH * 0.6f;

            // Cache key properties
            bool[] isBlack = new bool[61];
            RectangleF[] rects = new RectangleF[61];

            int whiteIndex = 0;
            for (int i = 0; i < 61; i++)
            {
                int noteInOctave = i % 12;
                bool black = (noteInOctave == 1 || noteInOctave == 3 || noteInOctave == 6 || noteInOctave == 8 || noteInOctave == 10);
                isBlack[i] = black;

                if (!black)
                {
                    rects[i] = new RectangleF(screenPos.X + whiteIndex * kW, screenPos.Y, kW, canvasH);
                    whiteIndex++;
                }
            }

            for (int i = 0; i < 61; i++)
            {
                int noteInOctave = i % 12;
                int octave = i / 12;

                if (noteInOctave == 1) // C#
                {
                    int wIdx = octave * 7 + 0;
                    rects[i] = new RectangleF(screenPos.X + (wIdx + 1) * kW - kbW / 2, screenPos.Y, kbW, kbH);
                }
                else if (noteInOctave == 3) // D#
                {
                    int wIdx = octave * 7 + 1;
                    rects[i] = new RectangleF(screenPos.X + (wIdx + 1) * kW - kbW / 2, screenPos.Y, kbW, kbH);
                }
                else if (noteInOctave == 6) // F#
                {
                    int wIdx = octave * 7 + 3;
                    rects[i] = new RectangleF(screenPos.X + (wIdx + 1) * kW - kbW / 2, screenPos.Y, kbW, kbH);
                }
                else if (noteInOctave == 8) // G#
                {
                    int wIdx = octave * 7 + 4;
                    rects[i] = new RectangleF(screenPos.X + (wIdx + 1) * kW - kbW / 2, screenPos.Y, kbW, kbH);
                }
                else if (noteInOctave == 10) // A#
                {
                    int wIdx = octave * 7 + 5;
                    rects[i] = new RectangleF(screenPos.X + (wIdx + 1) * kW - kbW / 2, screenPos.Y, kbW, kbH);
                }
            }

            // Draw white keys with color fade interpolation
            for (int i = 0; i < 61; i++)
            {
                if (!isBlack[i])
                {
                    float intensity = _keyIntensities[i];
                    // Interpolate white key color: Idle (0.9f, 0.9f, 0.92f) -> Active Cyan (0f, 0.95f, 1f)
                    Vector4 colorVec = new Vector4(
                        0.9f + (0f - 0.9f) * intensity,
                        0.9f + (0.95f - 0.9f) * intensity,
                        0.92f + (1f - 0.92f) * intensity,
                        1f
                    );

                    uint color = ImGui.GetColorU32(colorVec);
                    var keyPos = new Vector2(rects[i].X, rects[i].Y);
                    var keySize = new Vector2(rects[i].Width, rects[i].Height);

                    drawList.AddRectFilled(keyPos, keyPos + keySize, color, 2f);
                    drawList.AddRect(keyPos, keyPos + keySize, ImGui.GetColorU32(new Vector4(0.6f, 0.6f, 0.65f, 1f)), 2f);
                }
            }

            // Draw black keys on top with color fade interpolation
            for (int i = 0; i < 61; i++)
            {
                if (isBlack[i])
                {
                    float intensity = _keyIntensities[i];
                    // Interpolate black key color: Idle (0.12f, 0.12f, 0.15f) -> Active Lime (0f, 0.9f, 0.45f)
                    Vector4 colorVec = new Vector4(
                        0.12f + (0f - 0.12f) * intensity,
                        0.12f + (0.9f - 0.12f) * intensity,
                        0.15f + (0.45f - 0.15f) * intensity,
                        1f
                    );

                    uint color = ImGui.GetColorU32(colorVec);
                    var keyPos = new Vector2(rects[i].X, rects[i].Y);
                    var keySize = new Vector2(rects[i].Width, rects[i].Height);

                    drawList.AddRectFilled(keyPos, keyPos + keySize, color, 1f);
                    drawList.AddRect(keyPos, keyPos + keySize, ImGui.GetColorU32(new Vector4(0.05f, 0.05f, 0.07f, 1f)), 1f);
                }
            }
        }

        private static void OnKeyDown(IKeyboard keyboard, Key key, int keyCode)
        {
            if (_isPlaying) return;

            bool shiftHeld = keyboard.IsKeyPressed(Key.ShiftLeft) || keyboard.IsKeyPressed(Key.ShiftRight);
            char? noteChar = MapKeyToChar(key, shiftHeld);
            if (noteChar != null)
            {
                lock (_activeNotesLock)
                {
                    _activeNotes.Add(noteChar.Value);
                }
                // Play audio ONLY on manual interactive key press
                MidiPlayer.PlayNoteForChar(noteChar.Value);
            }
        }

        private static void OnKeyUp(IKeyboard keyboard, Key key, int keyCode)
        {
            if (_isPlaying) return;

            // Check both shifted and unshifted keys to turn off
            char? charUnshifted = MapKeyToChar(key, false);
            char? charShifted = MapKeyToChar(key, true);

            lock (_activeNotesLock)
            {
                if (charUnshifted != null)
                {
                    _activeNotes.Remove(charUnshifted.Value);
                    MidiPlayer.StopNoteForChar(charUnshifted.Value);
                }
                if (charShifted != null)
                {
                    _activeNotes.Remove(charShifted.Value);
                    MidiPlayer.StopNoteForChar(charShifted.Value);
                }
            }
        }

        private static char? MapKeyToChar(Key key, bool shift)
        {
            switch (key)
            {
                case Key.Number1: return shift ? '!' : '1';
                case Key.Number2: return shift ? '@' : '2';
                case Key.Number3: return '3';
                case Key.Number4: return shift ? '$' : '4';
                case Key.Number5: return shift ? '%' : '5';
                case Key.Number6: return shift ? '^' : '6';
                case Key.Number7: return '7';
                case Key.Number8: return shift ? '*' : '8';
                case Key.Number9: return shift ? '(' : '9';
                case Key.Number0: return '0';
                case Key.Q: return shift ? 'Q' : 'q';
                case Key.W: return shift ? 'W' : 'w';
                case Key.E: return shift ? 'E' : 'e';
                case Key.R: return shift ? 'R' : 'r';
                case Key.T: return shift ? 'T' : 't';
                case Key.Y: return shift ? 'Y' : 'y';
                case Key.U: return shift ? 'U' : 'u';
                case Key.I: return shift ? 'I' : 'i';
                case Key.O: return shift ? 'O' : 'o';
                case Key.P: return shift ? 'P' : 'p';
                case Key.A: return shift ? 'A' : 'a';
                case Key.S: return shift ? 'S' : 's';
                case Key.D: return shift ? 'D' : 'd';
                case Key.F: return shift ? 'F' : 'f';
                case Key.G: return shift ? 'G' : 'g';
                case Key.H: return shift ? 'H' : 'h';
                case Key.J: return shift ? 'J' : 'j';
                case Key.K: return shift ? 'K' : 'k';
                case Key.L: return shift ? 'L' : 'l';
                case Key.Z: return shift ? 'Z' : 'z';
                case Key.X: return shift ? 'X' : 'x';
                case Key.C: return shift ? 'C' : 'c';
                case Key.V: return shift ? 'V' : 'v';
                case Key.B: return shift ? 'B' : 'b';
                case Key.N: return shift ? 'N' : 'n';
                case Key.M: return shift ? 'M' : 'm';
            }
            return null;
        }

        private static void StartPlayback()
        {
            if (_isPlaying) return;

            var originalEvents = PianoSheetParser.Parse(_sheetText);
            if (originalEvents.Count == 0)
            {
                _statusText = "Hata: Ge\u00e7ersiz Notalar!";
                _statusColor = new Vector4(1f, 0.2f, 0.3f, 1f); // Red
                return;
            }

            _isPlaying = true;
            _totalPlayingCount = originalEvents.Count;
            _currentPlayingIndex = 0;

            int countdownSec = _countdownSec;
            int baseDelay = _baseDelay;
            int transpose = _transpose;

            var events = PianoSheetParser.TransposeEvents(originalEvents, transpose);

            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            Task.Run(async () =>
            {
                var previousNotes = new List<char>();
                try
                {
                    // Countdown phase
                    for (int i = countdownSec; i > 0; i--)
                    {
                        if (token.IsCancellationRequested) break;
                        _statusText = $"Roblox Penceresine T\u0131klay\u0131n! ({i} sn)";
                        _statusColor = new Vector4(1f, 0.4f, 0.5f, 1f); // Orange
                        await Task.Delay(1000, token);
                    }

                    if (token.IsCancellationRequested) return;

                    _statusText = "\u00c7al\u0131n\u0131yor...";
                    _statusColor = new Vector4(0f, 0.95f, 0.45f, 1f); // Neon Green

                    for (int i = 0; i < events.Count; i++)
                    {
                        if (token.IsCancellationRequested) break;

                        var ev = events[i];
                        _currentPlayingIndex = i + 1;
                        _statusText = $"\u00c7al\u0131n\u0131yor ({_currentPlayingIndex}/{_totalPlayingCount})";

                        // Stop previous notes first to prevent bleed
                        foreach (var note in previousNotes)
                        {
                            MidiPlayer.StopNoteForChar(note);
                        }
                        previousNotes.Clear();

                        // Light up keys in visualizer
                        lock (_activeNotesLock)
                        {
                            _activeNotes.Clear();
                            foreach (var note in ev.Notes)
                            {
                                _activeNotes.Add(note);
                            }
                        }

                        // Play MIDI notes
                        foreach (var note in ev.Notes)
                        {
                            MidiPlayer.PlayNoteForChar(note, 110);
                        }
                        previousNotes.AddRange(ev.Notes);

                        // Press low-level hardware keys
                        if (ev.Notes.Count > 1)
                        {
                            NativeInput.PlayChord(ev.Notes, 15);
                        }
                        else if (ev.Notes.Count == 1)
                        {
                            NativeInput.PressKey(ev.Notes[0], 10);
                        }

                        int delay = (int)(baseDelay * ev.DelayMultiplier);
                        if (delay > 0)
                        {
                            Thread.Sleep(delay);
                        }
                    }
                }
                catch (TaskCanceledException)
                {
                    // cancelled
                }
                finally
                {
                    NativeInput.ReleaseAllKeys();
                    _isPlaying = false;
                    _statusText = "Haz\u0131r";
                    _statusColor = new Vector4(1f, 1f, 1f, 1f); // White
                    lock (_activeNotesLock)
                    {
                        _activeNotes.Clear();
                    }

                    // Ensure all notes are turned off on stop
                    for (int k = 0; k < 61; k++)
                    {
                        MidiPlayer.NoteOff(36 + k);
                    }
                }
            }, token);
        }

        private static void StopPlayback()
        {
            if (_isPlaying && _cts != null)
            {
                _cts.Cancel();
                _statusText = "Durduruldu!";
                _statusColor = new Vector4(1f, 0.2f, 0.3f, 1f); // Red
            }
        }

        private static void DrawGuideModal()
        {
            if (!_showGuideModal) return;

            ImGui.SetNextWindowSize(new Vector2(580, 480), ImGuiCond.Always);
            ImGui.Begin("Nas\u0131l \u00c7al\u0131n\u0131r? / Rehber", ref _showGuideModal, ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoCollapse);
            {
                ImGui.TextWrapped("FEZRA KEYBOARD PIANO - NOTASYON REHBERİ\n" +
                                 "=========================================\n\n" +
                                 "Kendi şarkılarınızı eklemek veya çalmak için piyanoda aşağıdaki kuralları kullanabilirsiniz:\n\n" +
                                 "1. DÜZ NOTALAR (Beyaz Tuşlar):\n" +
                                 "   QWERTY klavyenizdeki harfleri sırayla küçük harf olarak yazın.\n" +
                                 "   Örnek: t y u i o p\n\n" +
                                 "2. SHIFT NOTALARI (Siyah Tuşlar):\n" +
                                 "   Shift tuşuna basılarak çalınması gereken siyah tuşlar için BÜYÜK harf kullanın.\n" +
                                 "   Örnek: E (Si bemol) veya Q (Fa diyez)\n\n" +
                                 "3. AKORLAR (Birlikte Basılan Tuşlar):\n" +
                                 "   Aynı anda basılmasını istediğiniz notaları köşeli parantez '[ ]' içine yazın.\n" +
                                 "   Aparatta Shift çakışması olmaması için shifted ve unshifted notaları otomatik ayarlanır.\n" +
                                 "   Örnek: [et] veya [qf]\n\n" +
                                 "4. BEKLEMELER / BOŞLUKLAR (Notalar Arası Esler):\n" +
                                 "   Notalar arasına boşluk veya '-' (tire) koyarak ritim gecikmesini artırabilirsiniz.\n" +
                                 "   Her boşluk karakteri, 'Ana Nota Gecikmesi'nin 1 katı kadar fazladan bekleme ekler.\n" +
                                 "   Örnek: e - - r  (Burada e'den sonra 2 kat gecikme yapılıp r çalınır)\n\n" +
                                 "5. YENİ ŞARKI EKLEME:\n" +
                                 "   Yazılımın üzerindeki 'Yeni Şarkı Ekle' butonuna basarak kaynak kodları düzenlemeden doğrudan kendi şarkılarınızı kalıcı olarak ekleyebilirsiniz!\n");

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                if (ImGui.Button("Kapat", new Vector2(-1, 35)))
                {
                    _showGuideModal = false;
                }
            }
            ImGui.End();
        }

        private static void DrawAddSongModal()
        {
            if (!_showAddSongModal) return;

            ImGui.SetNextWindowSize(new Vector2(580, 480), ImGuiCond.Always);
            ImGui.Begin("Yeni \u015eark\u0131 Ekle", ref _showAddSongModal, ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoCollapse);
            {
                ImGui.TextColored(new Vector4(0.35f, 0.40f, 0.95f, 1f), "Yeni \u015eark\u0131 Detaylar\u0131:");
                ImGui.Separator();
                ImGui.Spacing();

                ImGui.Text("\u015eark\u0131 Ad\u0131:");
                ImGui.SetNextItemWidth(-1);
                ImGui.InputText("##NewSongTitle", ref _newSongTitle, 100);

                ImGui.Spacing();

                ImGui.Text("Varsay\u0131lan Gecikme (ms):");
                ImGui.SetNextItemWidth(-1);
                ImGui.SliderInt("##NewSongDelay", ref _newSongDelay, 50, 800);

                ImGui.Spacing();

                ImGui.Text("Notalar (Sheet):");
                ImGui.InputTextMultiline("##NewSongSheet", ref _newSongSheet, 100000, new Vector2(-1, 200));

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                if (ImGui.Button("Kaydet", new Vector2(270, 40)))
                {
                    if (!string.IsNullOrEmpty(_newSongTitle.Trim()) && !string.IsNullOrEmpty(_newSongSheet.Trim()))
                    {
                        var newPreset = new SongPreset
                        {
                            Title = _newSongTitle.Trim(),
                            Sheet = _newSongSheet.Trim(),
                            DefaultDelayMs = _newSongDelay
                        };

                        // Add to presets and save
                        _allPresets.Add(newPreset);
                        var customOnlyList = _allPresets.Skip(SongLibrary.GetPresets().Count).ToList();
                        SongPersistence.SaveCustomSongs(customOnlyList);

                        // Clear inputs and reload
                        _newSongTitle = "";
                        _newSongSheet = "";
                        _newSongDelay = 200;
                        _showAddSongModal = false;

                        LoadAllSongs();
                    }
                }

                ImGui.SameLine();
                if (ImGui.Button("\u0130ptal", new Vector2(270, 40)))
                {
                    _showAddSongModal = false;
                }
            }
            ImGui.End();
        }

        private static void CustomizeImGuiTheme()
        {
            var style = ImGui.GetStyle();
            
            // Premium Discord inspired color theme
            style.Colors[(int)ImGuiCol.Text] = new Vector4(0.95f, 0.95f, 0.97f, 1.00f);
            style.Colors[(int)ImGuiCol.TextDisabled] = new Vector4(0.45f, 0.46f, 0.49f, 1.00f);
            style.Colors[(int)ImGuiCol.WindowBg] = new Vector4(0.13f, 0.13f, 0.15f, 1.00f); // Discord deep dark background (#202225)
            style.Colors[(int)ImGuiCol.ChildBg] = new Vector4(0.18f, 0.19f, 0.21f, 0.50f); // Discord card background (#2F3136)
            style.Colors[(int)ImGuiCol.PopupBg] = new Vector4(0.13f, 0.13f, 0.15f, 0.94f);
            style.Colors[(int)ImGuiCol.Border] = new Vector4(0.35f, 0.40f, 0.95f, 0.35f); // Discord Blurple border line accent
            style.Colors[(int)ImGuiCol.BorderShadow] = new Vector4(0.00f, 0.00f, 0.00f, 0.00f);
            style.Colors[(int)ImGuiCol.FrameBg] = new Vector4(0.25f, 0.26f, 0.29f, 1.00f); // Input background (#40444B)
            style.Colors[(int)ImGuiCol.FrameBgHovered] = new Vector4(0.31f, 0.33f, 0.36f, 1.00f);
            style.Colors[(int)ImGuiCol.FrameBgActive] = new Vector4(0.35f, 0.40f, 0.95f, 0.30f);
            style.Colors[(int)ImGuiCol.TitleBg] = new Vector4(0.09f, 0.10f, 0.11f, 1.00f);
            style.Colors[(int)ImGuiCol.TitleBgActive] = new Vector4(0.35f, 0.40f, 0.95f, 1.00f);
            style.Colors[(int)ImGuiCol.TitleBgCollapsed] = new Vector4(0.00f, 0.00f, 0.00f, 0.51f);
            style.Colors[(int)ImGuiCol.MenuBarBg] = new Vector4(0.18f, 0.19f, 0.21f, 1.00f);
            style.Colors[(int)ImGuiCol.ScrollbarBg] = new Vector4(0.13f, 0.13f, 0.15f, 0.53f);
            style.Colors[(int)ImGuiCol.ScrollbarGrab] = new Vector4(0.25f, 0.26f, 0.29f, 1.00f);
            style.Colors[(int)ImGuiCol.ScrollbarGrabHovered] = new Vector4(0.31f, 0.33f, 0.36f, 1.00f);
            style.Colors[(int)ImGuiCol.ScrollbarGrabActive] = new Vector4(0.35f, 0.40f, 0.95f, 1.00f);
            style.Colors[(int)ImGuiCol.CheckMark] = new Vector4(0.35f, 0.40f, 0.95f, 1.00f);
            style.Colors[(int)ImGuiCol.SliderGrab] = new Vector4(0.35f, 0.40f, 0.95f, 1.00f); // Discord Blurple
            style.Colors[(int)ImGuiCol.SliderGrabActive] = new Vector4(0.42f, 0.48f, 1.00f, 1.00f);
            style.Colors[(int)ImGuiCol.Button] = new Vector4(0.35f, 0.40f, 0.95f, 0.50f);
            style.Colors[(int)ImGuiCol.ButtonHovered] = new Vector4(0.35f, 0.40f, 0.95f, 0.85f);
            style.Colors[(int)ImGuiCol.ButtonActive] = new Vector4(0.35f, 0.40f, 0.95f, 1.00f);
            style.Colors[(int)ImGuiCol.Header] = new Vector4(0.35f, 0.40f, 0.95f, 0.31f);
            style.Colors[(int)ImGuiCol.HeaderHovered] = new Vector4(0.35f, 0.40f, 0.95f, 0.80f);
            style.Colors[(int)ImGuiCol.HeaderActive] = new Vector4(0.35f, 0.40f, 0.95f, 1.00f);
            
            // Discord smooth layout rounded corner rounding settings
            style.WindowRounding = 8.0f;
            style.ChildRounding = 6.0f;
            style.FrameRounding = 5.0f;
            style.PopupRounding = 6.0f;
            style.ScrollbarRounding = 9.0f;
            style.GrabRounding = 4.0f;
            style.WindowBorderSize = 1.0f;
            style.ChildBorderSize = 1.0f;
            style.FrameBorderSize = 1.0f;
            style.PopupBorderSize = 1.0f;
        }
    }
}