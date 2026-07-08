using System;
using System.Collections.Generic;

namespace FezraKeyboardPiano
{
    public class PianoEvent
    {
        public List<char> Notes { get; set; } = new List<char>();
        public double DelayMultiplier { get; set; } = 1.0;
    }

    public static class PianoSheetParser
    {
        // 61 chromatic keys from left to right
        public static readonly List<char> ChromaticKeys = new List<char>
        {
            '1', '!', '2', '@', '3', '4', '$', '5', '%', '6', '^', '7',
            '8', '*', '9', '(', '0', 'q', 'Q', 'w', 'W', 'e', 'E', 'r',
            't', 'T', 'y', 'Y', 'u', 'i', 'I', 'o', 'O', 'p', 'P', 'a',
            's', 'S', 'd', 'D', 'f', 'g', 'G', 'h', 'H', 'j', 'J', 'k',
            'l', 'L', 'z', 'Z', 'x', 'c', 'C', 'v', 'V', 'b', 'B', 'n', 'm'
        };

        public static List<PianoEvent> Parse(string sheet)
        {
            var events = new List<PianoEvent>();
            if (string.IsNullOrEmpty(sheet)) return events;

            for (int i = 0; i < sheet.Length; i++)
            {
                char c = sheet[i];

                if (c == '[' || c == '{')
                {
                    char closeChar = c == '[' ? ']' : '}';
                    int start = i + 1;
                    int end = sheet.IndexOf(closeChar, start);
                    if (end == -1) end = sheet.Length;

                    var chordNotes = new List<char>();
                    for (int j = start; j < end; j++)
                    {
                        char nc = sheet[j];
                        if (NativeInput.CharToKeyMap.ContainsKey(nc))
                        {
                            chordNotes.Add(nc);
                        }
                    }

                    if (chordNotes.Count > 0)
                    {
                        events.Add(new PianoEvent { Notes = chordNotes, DelayMultiplier = 1.0 });
                    }

                    i = end; // Skip to the closing bracket
                }
                else if (c == ' ')
                {
                    if (events.Count > 0)
                    {
                        // Add to the previous event's delay
                        events[events.Count - 1].DelayMultiplier += 1.0;
                    }
                }
                else if (c == '|' || c == '-')
                {
                    if (events.Count > 0)
                    {
                        events[events.Count - 1].DelayMultiplier += 2.0;
                    }
                }
                else if (c == '\n' || c == '\r')
                {
                    if (events.Count > 0)
                    {
                        events[events.Count - 1].DelayMultiplier += 1.0;
                    }
                }
                else if (NativeInput.CharToKeyMap.ContainsKey(c))
                {
                    events.Add(new PianoEvent { Notes = new List<char> { c }, DelayMultiplier = 1.0 });
                }
            }

            return events;
        }

        public static char TransposeNote(char note, int semitones)
        {
            if (semitones == 0) return note;

            int index = ChromaticKeys.IndexOf(note);
            if (index == -1) return note;

            int newIndex = index + semitones;
            if (newIndex < 0 || newIndex >= ChromaticKeys.Count)
            {
                // Note goes out of keyboard range, we can either:
                // 1. Clamp to range (so we still play something close)
                // 2. Ignore it (return original note, which might be out of range but safe)
                // Clamping to boundary keeps the chord structure somewhat, but let's clamp it.
                newIndex = Math.Clamp(newIndex, 0, ChromaticKeys.Count - 1);
            }

            return ChromaticKeys[newIndex];
        }

        public static List<PianoEvent> TransposeEvents(List<PianoEvent> originalEvents, int semitones)
        {
            if (semitones == 0) return originalEvents;

            var transposed = new List<PianoEvent>();
            foreach (var ev in originalEvents)
            {
                var newNotes = new List<char>();
                foreach (var note in ev.Notes)
                {
                    newNotes.Add(TransposeNote(note, semitones));
                }
                transposed.Add(new PianoEvent
                {
                    Notes = newNotes,
                    DelayMultiplier = ev.DelayMultiplier
                });
            }
            return transposed;
        }
    }
}
