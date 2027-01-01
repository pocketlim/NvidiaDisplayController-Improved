using System;
using NLog;
using NvidiaDisplayController.Objects;
using NvidiaDisplayController.Objects.Entities;
using WindowsDisplayAPI;

namespace NvidiaDisplayController.Global.Controllers;

public class DisplayController
{
    private readonly ILogger _logger;
    private readonly NvidiaDisplayWindowManager _windowManager;

    public DisplayController(ILogger logger, NvidiaDisplayWindowManager windowManager)
    {
        _logger = logger;
        _windowManager = windowManager;
    }

    public void UpdateColorSettings(Display display, ProfileSetting profileSetting,
        NvAPIWrapper.Display.Display? nvidiaMonitor)
    {
        try
        {
            display.GammaRamp =
                new DisplayGammaRamp(profileSetting.Brightness, profileSetting.Contrast, profileSetting.Gamma);
            if (nvidiaMonitor is not null)
                // NormalizedLevel runs from -1 to 1 with 0 as NVIDIA's default, so 50% must map to 0.
                nvidiaMonitor.DigitalVibranceControl.NormalizedLevel = (profileSetting.DigitalVibrance - .5) * 2;
        }
        catch (Exception e)
        {
            var message = "Failed to update color settings.";

            _logger.Error(message);
            _logger.Error(e);

            _windowManager.ShowMessageBox(message);
        }
    }
}