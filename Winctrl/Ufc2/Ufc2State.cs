// SPDX-FileCopyrightText: 2025 Laurent André
// SPDX-License-Identifier: BSD-3-Clause

namespace WwDevicesDotNet.Winctrl.Ufc2
{
    /// <summary>
    /// Display state for the UFC 2, laid out like the F/A-18C's UFC. Null or empty blanks a
    /// field, and a character the display cannot draw is blank.
    /// Write letters as capitals: the F/A-18C uses most lower case ones as codes for symbols.
    /// </summary>
    public class Ufc2State : IFrontpanelState
    {
        /// <summary>First mark left of the scratchpad number, one cell.</summary>
        public string ScratchpadString1 { get; set; }

        /// <summary>Second mark left of the scratchpad number, one cell. "--" draws a dash across the whole cell.</summary>
        public string ScratchpadString2 { get; set; }

        /// <summary>
        /// Scratchpad number, seven 7-segment cells, right-aligned. A '.' takes a cell of its
        /// own. Only the last seven characters of a longer text are shown.
        /// </summary>
        public string ScratchpadNumber { get; set; }

        /// <summary>Option window 1 (top), four characters, left-aligned.</summary>
        public string Option1 { get; set; }

        /// <summary>Option window 2, four characters, left-aligned.</summary>
        public string Option2 { get; set; }

        /// <summary>Option window 3, four characters, left-aligned.</summary>
        public string Option3 { get; set; }

        /// <summary>Option window 4, four characters, left-aligned.</summary>
        public string Option4 { get; set; }

        /// <summary>Option window 5 (bottom), four characters, left-aligned.</summary>
        public string Option5 { get; set; }

        /// <summary>Whether the ':' in front of option 1 is lit.</summary>
        public bool Option1Cued { get; set; }

        /// <summary>Whether the ':' in front of option 2 is lit.</summary>
        public bool Option2Cued { get; set; }

        /// <summary>Whether the ':' in front of option 3 is lit.</summary>
        public bool Option3Cued { get; set; }

        /// <summary>Whether the ':' in front of option 4 is lit.</summary>
        public bool Option4Cued { get; set; }

        /// <summary>Whether the ':' in front of option 5 is lit.</summary>
        public bool Option5Cued { get; set; }

        /// <summary>COMM 1 channel: "1" to "20", or a single letter such as "G".</summary>
        public string Comm1 { get; set; }

        /// <summary>COMM 2 channel: "1" to "20", or a single letter such as "G".</summary>
        public string Comm2 { get; set; }

        // Not applicable to the UFC 2, required by IFrontpanelState.
        public int? Speed { get; set; }
        public int? Heading { get; set; }
        public int? Altitude { get; set; }
        public int? VerticalSpeed { get; set; }
    }
}
