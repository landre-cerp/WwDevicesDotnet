// SPDX-FileCopyrightText: 2025 Laurent André
// SPDX-License-Identifier: BSD-3-Clause

namespace WwDevicesDotNet.Winctrl.Ufc2
{
    /// <summary>
    /// Capabilities of the Winctrl CarrierAce UFC 2: a scratchpad, five option windows and
    /// two COMM channels, driven through <see cref="Ufc2State"/>, and no autopilot-style displays.
    /// </summary>
    public class Ufc2Capabilities : IFrontpanelCapabilities
    {
        public bool HasSpeedDisplay => false;
        public bool HasHeadingDisplay => false;
        public bool HasAltitudeDisplay => false;
        public bool HasVerticalSpeedDisplay => false;
        public bool CanDisplayBarometricPressure => false;
        public bool CanDisplayQnhQfe => false;
        public bool HasPilotCourseDisplay => false;
        public bool HasCopilotCourseDisplay => false;
        public bool SupportsAlphanumericDisplay => true;
        public bool HasFlightLevelMode => false;
        public bool HasMachSpeedMode => false;
        public bool HasClockDisplay => false;
        public bool HasChronometerDisplay => false;
        public bool HasElapsedTimeDisplay => false;
    }
}
