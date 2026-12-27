using System;
using System.Collections.Generic;

namespace F1DriverSystem.Shared
{
    public interface IResultEditView : IDialogView
    {
        event EventHandler SaveRequested;

        string PositionText { get; set; }
        DriverDto SelectedDriver { get; }

        void SetDrivers(IReadOnlyList<DriverDto> drivers, bool canChoose);
    }
}
