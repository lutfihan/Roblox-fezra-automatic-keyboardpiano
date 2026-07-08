using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

namespace FezraKeyboardPiano
{
    public static class NativeInput
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll")]
        private static extern uint MapVirtualKey(uint uCode, uint uMapType);

        private const int INPUT_KEYBOARD = 1;
        private const uint KEYEVENTF_KEYUP = 0x0002;
        private const uint KEYEVENTF_SCANCODE = 0x0008;

        [StructLayout(LayoutKind.Sequential)]
        private struct INPUT
        {
            public uint type;
            public InputUnion U;
        }

        [StructLayout(LayoutKind.Explicit)]
        private struct InputUnion
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
            [FieldOffset(0)] public KEYBDINPUT ki;
            [FieldOffset(0)] public HARDWAREINPUT hi;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct HARDWAREINPUT
        {
            public uint uMsg;
            public ushort wParamL;
            public ushort wParamH;
        }

        private const byte VK_LSHIFT = 0xA0;

        // Map characters in sheets to Virtual Key Codes and Shift requirement
        public static readonly Dictionary<char, (byte vk, bool shift)> CharToKeyMap = new Dictionary<char, (byte, bool)>()
        {
            // White keys
            { '1', (0x31, false) }, { '2', (0x32, false) }, { '3', (0x33, false) }, { '4', (0x34, false) }, { '5', (0x35, false) },
            { '6', (0x36, false) }, { '7', (0x37, false) }, { '8', (0x38, false) }, { '9', (0x39, false) }, { '0', (0x30, false) },
            { 'q', (0x51, false) }, { 'w', (0x57, false) }, { 'e', (0x45, false) }, { 'r', (0x52, false) }, { 't', (0x54, false) },
            { 'y', (0x59, false) }, { 'u', (0x55, false) }, { 'i', (0x49, false) }, { 'o', (0x4F, false) }, { 'p', (0x50, false) },
            { 'a', (0x41, false) }, { 's', (0x53, false) }, { 'd', (0x44, false) }, { 'f', (0x46, false) }, { 'g', (0x47, false) },
            { 'h', (0x48, false) }, { 'j', (0x4A, false) }, { 'k', (0x4B, false) }, { 'l', (0x4C, false) },
            { 'z', (0x5A, false) }, { 'x', (0x58, false) }, { 'c', (0x43, false) }, { 'v', (0x56, false) }, { 'b', (0x42, false) },
            { 'n', (0x4E, false) }, { 'm', (0x4D, false) },

            // Black keys (Shift-modified)
            { '!', (0x31, true) },
            { '@', (0x32, true) },
            { '#', (0x33, true) }, // Additional coverage
            { '$', (0x34, true) },
            { '%', (0x35, true) },
            { '^', (0x36, true) },
            { '&', (0x37, true) }, // Additional coverage
            { '*', (0x38, true) },
            { '(', (0x39, true) },
            { ')', (0x30, true) }, // Additional coverage
            
            // Uppercase letters (Shift-modified lowercase)
            { 'Q', (0x51, true) }, { 'W', (0x57, true) }, { 'E', (0x45, true) }, { 'R', (0x52, true) }, { 'T', (0x54, true) },
            { 'Y', (0x59, true) }, { 'U', (0x55, true) }, { 'I', (0x49, true) }, { 'O', (0x4F, true) }, { 'P', (0x50, true) },
            { 'A', (0x41, true) }, { 'S', (0x53, true) }, { 'D', (0x44, true) }, { 'F', (0x46, true) }, { 'G', (0x47, true) },
            { 'H', (0x48, true) }, { 'J', (0x4A, true) }, { 'K', (0x4B, true) }, { 'L', (0x4C, true) },
            { 'Z', (0x5A, true) }, { 'X', (0x58, true) }, { 'C', (0x43, true) }, { 'V', (0x56, true) }, { 'B', (0x42, true) },
            { 'N', (0x4E, true) }, { 'M', (0x4D, true) }
        };

        private static void SendKeyEvent(byte vk, bool keyUp)
        {
            ushort scan = (ushort)MapVirtualKey(vk, 0);
            uint flags = KEYEVENTF_SCANCODE;
            if (keyUp)
            {
                flags |= KEYEVENTF_KEYUP;
            }

            INPUT[] inputs = new INPUT[1];
            inputs[0] = new INPUT
            {
                type = INPUT_KEYBOARD,
                U = new InputUnion
                {
                    ki = new KEYBDINPUT
                    {
                        wVk = 0, // 0 for scan code based input
                        wScan = scan,
                        dwFlags = flags,
                        time = 0,
                        dwExtraInfo = IntPtr.Zero
                    }
                }
            };

            SendInput(1, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

        public static void PressKey(char c, int holdTimeMs = 5)
        {
            if (CharToKeyMap.TryGetValue(c, out var keyInfo))
            {
                if (keyInfo.shift)
                {
                    SendKeyEvent(VK_LSHIFT, false); // Shift Down
                    Thread.Sleep(1);
                }

                SendKeyEvent(keyInfo.vk, false); // Key Down
                Thread.Sleep(holdTimeMs);
                SendKeyEvent(keyInfo.vk, true); // Key Up

                if (keyInfo.shift)
                {
                    Thread.Sleep(1);
                    SendKeyEvent(VK_LSHIFT, true); // Shift Up
                }
            }
        }

        public static void PlayChord(List<char> notes, int holdTimeMs = 15)
        {
            var unshifted = new List<byte>();
            var shifted = new List<byte>();

            foreach (var c in notes)
            {
                if (CharToKeyMap.TryGetValue(c, out var keyInfo))
                {
                    if (keyInfo.shift)
                        shifted.Add(keyInfo.vk);
                    else
                        unshifted.Add(keyInfo.vk);
                }
            }

            // 1. Press unshifted keys
            foreach (var vk in unshifted)
            {
                SendKeyEvent(vk, false);
            }

            if (shifted.Count > 0)
            {
                // 2. Press Shift
                SendKeyEvent(VK_LSHIFT, false);
                Thread.Sleep(2);

                // 3. Press shifted keys
                foreach (var vk in shifted)
                {
                    SendKeyEvent(vk, false);
                }
            }

            // 4. Hold the chord
            Thread.Sleep(holdTimeMs);

            // 5. Release shifted keys
            foreach (var vk in shifted)
            {
                SendKeyEvent(vk, true);
            }

            if (shifted.Count > 0)
            {
                // 6. Release Shift
                Thread.Sleep(2);
                SendKeyEvent(VK_LSHIFT, true);
            }

            // 7. Release unshifted keys
            foreach (var vk in unshifted)
            {
                SendKeyEvent(vk, true);
            }
        }

        public static void ReleaseAllKeys()
        {
            // Release Shift
            SendKeyEvent(VK_LSHIFT, true);

            // Release all registered keys in our map
            foreach (var keyInfo in CharToKeyMap.Values)
            {
                SendKeyEvent(keyInfo.vk, true);
            }
        }
    }
}
