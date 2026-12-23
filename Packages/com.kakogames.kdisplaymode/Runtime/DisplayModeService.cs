using System.Collections.Generic;
using UnityEngine;

namespace KDisplayMode
{
    /// <summary>
    /// <see cref="IDisplayModeService"/> backed by <see cref="Screen"/>.
    /// Holds no state, so creating several instances is fine; register one as a singleton if you use a DI container.
    /// </summary>
    public sealed class DisplayModeService : IDisplayModeService
    {
        // Room for the title bar. A share of the height rather than pixels, because the bar grows with the OS display scale.
        private const float WindowFrameShare = 0.05f;

        private readonly RuntimePlatform platform;

        public DisplayModeService() : this(Application.platform)
        {
        }

        /// <param name="platform">The platform whose FullScreenMode mapping is used.</param>
        public DisplayModeService(RuntimePlatform platform)
        {
            this.platform = platform;
        }

        public DisplaySettings Current => new(
            Screen.width,
            Screen.height,
            FullScreenModeMapper.ToWindowMode(Screen.fullScreenMode, platform));

        public void GetAvailableResolutions(List<DisplayResolution> results) =>
            DisplayResolutionList.Collect(Screen.resolutions, results);

        public DisplayResolution SelectResolution(IReadOnlyList<DisplayResolution> candidates, WindowMode windowMode)
        {
            var display = Screen.mainWindowDisplayInfo;
            if (windowMode == WindowMode.Windowed)
            {
                var workArea = display.workArea;
                var usableHeight = Mathf.FloorToInt(workArea.height * (1f - WindowFrameShare));
                return DisplayResolutionSelector.SelectLargestFitting(candidates, new DisplayResolution(workArea.width, usableHeight));
            }

            var bounds = new DisplayResolution(display.width, display.height);
            if (FullScreenModeMapper.ToFullScreenMode(windowMode, platform) != FullScreenMode.ExclusiveFullScreen)
                return DisplayResolutionSelector.SelectLargestFitting(candidates, bounds);

            var supported = new List<DisplayResolution>();
            GetAvailableResolutions(supported);
            // Exclusive full screen changes the display's own resolution, so while it is on, DisplayInfo can report
            // the size chosen last time and the selection could never grow again. The supported list does not shrink.
            if (Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen && supported.Count > 0) bounds = supported[0];
            return DisplayResolutionSelector.SelectLargestFitting(candidates, supported, bounds);
        }

        public void Apply(DisplaySettings settings) =>
            Screen.SetResolution(
                settings.Width,
                settings.Height,
                FullScreenModeMapper.ToFullScreenMode(settings.WindowMode, platform));
    }
}
