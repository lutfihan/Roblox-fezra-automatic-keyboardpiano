using System;
using System.Runtime.InteropServices;

namespace FezraKeyboardPiano
{
    public static class MidiPlayer
    {
        [DllImport("winmm.dll")]
        private static extern int midiOutOpen(out IntPtr lphMidiOut, int uDeviceID, IntPtr dwCallback, IntPtr dwInstance, int dwFlags);

        [DllImport("winmm.dll")]
        private static extern int midiOutClose(IntPtr hMidiOut);

        [DllImport("winmm.dll")]
        private static extern int midiOutShortMsg(IntPtr hMidiOut, int dwMsg);

        private static IntPtr _midiOut = IntPtr.Zero;
        public static bool IsEnabled { get; set; } = true;

        public static void Initialize()
        {
            if (_midiOut == IntPtr.Zero)
            {
                int result = midiOutOpen(out _midiOut, -1, IntPtr.Zero, IntPtr.Zero, 0);
                if (result == 0 && _midiOut != IntPtr.Zero)
                {
                    // Set MIDI instrument to Acoustic Grand Piano (Program Change = 0 on Channel 0)
                    midiOutShortMsg(_midiOut, 0xC0 | (0 << 8));
                }
            }
        }

        public static void Shutdown()
        {
            if (_midiOut != IntPtr.Zero)
            {
                midiOutClose(_midiOut);
                _midiOut = IntPtr.Zero;
            }
        }

        public static void NoteOn(int note, int velocity = 110)
        {
            if (IsEnabled && _midiOut != IntPtr.Zero)
            {
                int msg = 0x90 | (note << 8) | (velocity << 16);
                midiOutShortMsg(_midiOut, msg);
            }
        }

        public static void NoteOff(int note)
        {
            if (_midiOut != IntPtr.Zero)
            {
                int msg = 0x80 | (note << 8) | (0 << 16);
                midiOutShortMsg(_midiOut, msg);
            }
        }

        public static void PlayNoteForChar(char c, int velocity = 110)
        {
            int idx = PianoSheetParser.ChromaticKeys.IndexOf(c);
            if (idx != -1)
            {
                // Map to MIDI note range 36 to 96 (C2 to C7)
                NoteOn(36 + idx, velocity);
            }
        }

        public static void StopNoteForChar(char c)
        {
            int idx = PianoSheetParser.ChromaticKeys.IndexOf(c);
            if (idx != -1)
            {
                NoteOff(36 + idx);
            }
        }
    }
}
