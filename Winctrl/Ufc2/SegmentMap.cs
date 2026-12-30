// SPDX-FileCopyrightText: 2025 Laurent André
// SPDX-FileCopyrightText: 2026 Cory Bass
// SPDX-License-Identifier: BSD-3-Clause AND MIT
//
// The cell and glyph tables come from DCS Signal Converter, data/displays/ufc1.json
// (https://github.com/cbass2404/dcs-signal-converter), under this licence:
//
// MIT License
//
// Copyright (c) 2026 Cory Bass
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

using System.Collections.Generic;

namespace WwDevicesDotNet.Winctrl.Ufc2
{
    /// <summary>
    /// Draws a <see cref="Ufc2State"/> into the 96-byte segment buffer of the UFC's display.
    /// The buffer holds segments, not characters: each character position ("cell") owns a set
    /// of bits, and a glyph is the subset of them to light.
    /// </summary>
    static class SegmentMap
    {
        public const int BufferLength = 96;

        const int ScratchpadString1Bit = 0;
        const int ScratchpadString2Bit = 16;
        const int ScratchpadNumberBit = 32;
        const int ScratchpadNumberCells = 7;
        const int FirstOptionBit = 131;
        const int OptionStride = 128;
        const int OptionCells = 4;
        const int Comm1Bit = 708;
        const int Comm2Bit = 724;

        // The bit of each segment, from the first bit of its cell. Glyph bit n is entry n.
        static readonly int[] _Alphanumeric = { 4, 8, 12, 15, 11, 3, 2, 0, 5, 9, 13, 14, 10, 6, 7, 1 };
        static readonly int[] _Comm = { 12, 15, 11, 3, 2, 0, 4, 8, 13, 14, 10, 6, 7, 1, 5, 9 };
        static readonly int[] _Digit = { 4, 5, 6, 7, 2, 0, 1 };

        // 16-segment cells. A digit has a form that fills half of the cell ("3") and one that
        // sits in the other half (" 3"); '`' and '~' are a leading 1 and 2, as in "`2" for 12.
        static readonly Dictionary<string, ushort> _AlphanumericGlyphs = new Dictionary<string, ushort> {
            { "A", 0x88CF }, { "B", 0x2A3F }, { "C", 0x00F3 }, { "D", 0x223F }, { "E", 0x80F3 }, { "F", 0x80C3 },
            { "G", 0x08FB }, { "H", 0x88CC }, { "I", 0x2233 }, { "J", 0x2263 }, { "K", 0x94C0 }, { "L", 0x00F0 },
            { "M", 0x05CC }, { "N", 0x11CC }, { "O", 0x00FF }, { "P", 0x88C7 }, { "Q", 0x10FF }, { "R", 0x98C7 },
            { "S", 0x88BB }, { "T", 0x2203 }, { "U", 0x00FC }, { "V", 0x44C0 }, { "W", 0x50CC }, { "X", 0x5500 },
            { "Y", 0x2500 }, { "Z", 0x4433 }, { "/", 0x4400 }, { "-", 0x8000 }, { "*", 0xFF00 }, { "@", 0x8281 },
            { " 1", 0x000C }, { "a", 0x00E1 }, { "b", 0x20E1 }, { "c", 0x02E1 }, { "e", 0x8021 }, { "f", 0xA021 },
            { "g", 0x8221 }, { "h", 0x8080 }, { "i", 0xA080 }, { "j", 0x8280 }, { "k", 0x80A1 }, { "l", 0x80E0 },
            { "m", 0x0001 }, { "n", 0x2001 }, { "o", 0x0201 }, { "p", 0x80E1 }, { "q", 0xA0E1 }, { "s", 0x82E1 },
            { "t", 0x8081 }, { "v", 0xA081 }, { "x", 0xA2C1 }, { " 2", 0x2816 }, { " 3", 0x081E }, { " 4", 0x0A0C },
            { " 5", 0x0A1A }, { " 6", 0x2A18 }, { " 7", 0x000E }, { " 8", 0x2A1E }, { " 9", 0x0A0E }, { "`0", 0x22DE },
            { "`1", 0x00CC }, { "`2", 0x28D6 }, { "`3", 0x08DE }, { "`4", 0x0ACC }, { "`5", 0x0ADA }, { "`6", 0x2AD8 },
            { "`7", 0x00CE }, { "`8", 0x2ADE }, { "`9", 0x0ACE }, { "~0", 0xA27F }, { "0", 0x22E1 }, { "1", 0x2200 },
            { "2", 0x8261 }, { "3", 0xA221 }, { "4", 0xA280 }, { "5", 0xA0A1 }, { "6", 0xA0E0 }, { "7", 0x2201 },
            { "8", 0xA2E1 }, { "9", 0xA281 }, { "_", 0x8800 }, { " 0", 0x221E }, { "~", 0x8061 }, { "d", 0x0503 },
        };

        // 7-segment cells. The Hornet writes ERROR as "pww0w".
        static readonly Dictionary<string, ushort> _DigitGlyphs = new Dictionary<string, ushort> {
            { "0", 0x3F }, { "1", 0x06 }, { "2", 0x5B }, { "3", 0x4F }, { "4", 0x66 }, { "5", 0x6D },
            { "6", 0x7C }, { "7", 0x07 }, { "8", 0x7F }, { "9", 0x67 }, { ".", 0x5C }, { "p", 0x79 },
            { "w", 0x77 }, { "-", 0x40 }, { "@", 0x63 }, { "'", 0x02 },
        };

        public static byte[] Render(Ufc2State state)
        {
            var buffer = new byte[BufferLength];

            Light(buffer, ScratchpadString1Bit, _Alphanumeric, AlphanumericGlyph(state.ScratchpadString1));
            Light(buffer, ScratchpadString2Bit, _Alphanumeric, AlphanumericGlyph(state.ScratchpadString2));
            RenderScratchpadNumber(buffer, state.ScratchpadNumber);
            RenderOption(buffer, 0, state.Option1, state.Option1Cued);
            RenderOption(buffer, 1, state.Option2, state.Option2Cued);
            RenderOption(buffer, 2, state.Option3, state.Option3Cued);
            RenderOption(buffer, 3, state.Option4, state.Option4Cued);
            RenderOption(buffer, 4, state.Option5, state.Option5Cued);
            Light(buffer, Comm1Bit, _Comm, AlphanumericGlyph(state.Comm1));
            Light(buffer, Comm2Bit, _Comm, AlphanumericGlyph(state.Comm2));

            return buffer;
        }

        static void RenderScratchpadNumber(byte[] buffer, string text)
        {
            // DCS sends eight characters for the seven cells: the last ones count.
            text = text ?? "";
            for(var i = 0; i < ScratchpadNumberCells && i < text.Length; ++i) {
                Light(
                    buffer,
                    ScratchpadNumberBit + (ScratchpadNumberCells - 1 - i) * 8,
                    _Digit,
                    Lookup(_DigitGlyphs, text[text.Length - 1 - i].ToString())
                );
            }
        }

        static void RenderOption(byte[] buffer, int option, string text, bool cued)
        {
            var cueBit = FirstOptionBit + option * OptionStride;
            if(cued) {
                SetBit(buffer, cueBit);
            }

            text = text ?? "";
            for(var i = 0; i < OptionCells && i < text.Length; ++i) {
                Light(buffer, cueBit + 1 + i * 16, _Alphanumeric, Lookup(_AlphanumericGlyphs, text[i].ToString()));
            }
        }

        /// <summary>
        /// Finds the glyph for everything a scratchpad string or a COMM channel has to show in its
        /// single cell, which can be two characters. A lone digit sits in the right half there, and
        /// in the left half in an option window.
        /// </summary>
        static ushort AlphanumericGlyph(string text)
        {
            text = (text ?? "").Trim();
            if(text.Length == 0) {
                return 0;
            }

            // DCS-BIOS sends the scratchpad's long dash as two dashes. Its glyph is named "_".
            if(text == "--") {
                text = "_";
            } else if(text == "<>") {
                text = "d";     // and a triangle as this
            } else if(int.TryParse(text, out var number) && number >= 10 && number <= 20) {
                text = (number == 20 ? "~" : "`") + text[text.Length - 1];
            }

            var spaced = Lookup(_AlphanumericGlyphs, " " + text);
            return spaced != 0 ? spaced : Lookup(_AlphanumericGlyphs, text);
        }

        static ushort Lookup(Dictionary<string, ushort> glyphs, string key)
        {
            // The Hornet's lower case letters are codes for symbols, not small letters.
            return glyphs.TryGetValue(key, out var glyph) || glyphs.TryGetValue(key.ToUpperInvariant(), out glyph)
                ? glyph
                : (ushort)0;
        }

        static void Light(byte[] buffer, int firstBit, int[] segments, ushort glyph)
        {
            for(var i = 0; i < segments.Length; ++i) {
                if((glyph & (1 << i)) != 0) {
                    SetBit(buffer, firstBit + segments[i]);
                }
            }
        }

        static void SetBit(byte[] buffer, int bit) => buffer[bit / 8] |= (byte)(1 << (bit % 8));
    }
}
