// SPDX-FileCopyrightText: 2025 Laurent André
// SPDX-License-Identifier: BSD-3-Clause

namespace WwDevicesDotNet.Winctrl.Icp
{
    /// <summary>
    /// Draws an <see cref="IcpState"/> into the DED's framebuffer: 200 x 65 pixels, one bit
    /// each, rows from top to bottom, least significant bit leftmost.
    /// </summary>
    static class DedRenderer
    {
        public const int PixelsPerRow = 200;
        public const int BytesPerRow = PixelsPerRow / 8;
        public const int RowCount = IcpState.LineCount * CellHeight;
        public const int FramebufferLength = BytesPerRow * RowCount;

        // A character cell is 8 pixels wide, so one byte per row, and 13 rows high.
        const int CellHeight = 13;
        const int GlyphTop = 2;
        const int InverseTop = 1;
        const int InverseBottom = 11;

        public static byte[] Render(IcpState state)
        {
            var framebuffer = new byte[FramebufferLength];

            for(var line = 0; line < IcpState.LineCount; ++line) {
                var text = state.Lines[line] ?? "";
                var format = state.Formats[line] ?? "";
                for(var column = 0; column < IcpState.ColumnCount; ++column) {
                    var ch = column < text.Length ? text[column] : ' ';
                    var inverse = column < format.Length && format[column] == 'i';
                    DrawCell(framebuffer, line * CellHeight * BytesPerRow + column, ch, inverse);
                }
            }

            return framebuffer;
        }

        static void DrawCell(byte[] framebuffer, int offset, char ch, bool inverse)
        {
            var glyph = DedFont.Glyph(ch);
            for(var row = 0; row < DedFont.GlyphHeight; ++row) {
                framebuffer[offset + (GlyphTop + row) * BytesPerRow] = glyph[row];
            }

            if(inverse) {
                for(var row = InverseTop; row <= InverseBottom; ++row) {
                    framebuffer[offset + row * BytesPerRow] ^= 0xFF;
                }
            }
        }
    }
}
