// SPDX-FileCopyrightText: 2025 Laurent André
// SPDX-License-Identifier: BSD-3-Clause

namespace WwDevicesDotNet.Winctrl.Icp
{
    /// <summary>
    /// Display state for the ICP: the F-16C's DED, five lines of 24 characters.
    /// </summary>
    public class IcpState : IFrontpanelState
    {
        /// <summary>The number of lines on the DED.</summary>
        public const int LineCount = 5;

        /// <summary>The number of characters on a line.</summary>
        public const int ColumnCount = 24;

        /// <summary>
        /// The text of each line, as DCS-BIOS sends it in DED_L1 to DED_L5. Null blanks the
        /// line, and what does not fit is cut. The letters 'a', 'o', 'u' and 'd' are symbols:
        /// up-and-down arrow, degree sign, up arrow and down arrow.
        /// </summary>
        public string[] Lines { get; } = new string[LineCount];

        /// <summary>
        /// The format of each line, as DCS-BIOS sends it in DED_L1_FORMAT to DED_L5_FORMAT: an
        /// 'i' draws the character at the same position in inverse. Null for a plain line.
        /// </summary>
        public string[] Formats { get; } = new string[LineCount];

        // Not applicable to the ICP, required by IFrontpanelState.
        public int? Speed { get; set; }
        public int? Heading { get; set; }
        public int? Altitude { get; set; }
        public int? VerticalSpeed { get; set; }
    }
}
