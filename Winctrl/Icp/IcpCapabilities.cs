// SPDX-FileCopyrightText: 2025 Laurent André
// SPDX-License-Identifier: BSD-3-Clause

namespace WwDevicesDotNet.Winctrl.Icp
{
    /// <summary>
    /// Capabilities of the Winctrl ViperAce ICP: the F-16C DED, driven through
    /// <see cref="IcpState"/>, and no autopilot-style displays.
    /// </summary>
    public class IcpCapabilities : IFrontpanelCapabilities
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
