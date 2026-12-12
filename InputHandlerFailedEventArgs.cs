// SPDX-FileCopyrightText: 2025 Laurent André
// SPDX-License-Identifier: BSD-3-Clause

using System;

namespace WwDevicesDotNet
{
    /// <summary>
    /// Carries an exception thrown by an application handler of a device input event (a key,
    /// a control, an ambient light change). The device's input loop catches it so that one
    /// faulty handler cannot stop the panel from reporting input, and raises this instead so
    /// the application can log it.
    /// </summary>
    public class InputHandlerFailedEventArgs : EventArgs
    {
        /// <summary>
        /// The exception the handler threw.
        /// </summary>
        public Exception Exception { get; }

        public InputHandlerFailedEventArgs(Exception exception)
        {
            Exception = exception;
        }
    }
}
