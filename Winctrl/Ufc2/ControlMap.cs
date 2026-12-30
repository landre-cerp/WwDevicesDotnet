// SPDX-FileCopyrightText: 2025 Laurent André
// SPDX-License-Identifier: BSD-3-Clause

namespace WwDevicesDotNet.Winctrl.Ufc2
{
    /// <summary>
    /// Maps UFC 2 controls to input report byte offsets and bit flags. With the HUD
    /// panel the report is 33 bytes: ID 0x01, 128 buttons in bytes 1-16, then the axes. Without
    /// it, 17 bytes: 48 buttons in bytes 1-6, then the axes.
    /// </summary>
    static class ControlMap
    {
        public static (int Flag, int Offset) InputReport01FlagAndOffset(Control control)
        {
            var bit = (int)control;
            return (1 << (bit % 8), 1 + bit / 8);
        }
    }
}
