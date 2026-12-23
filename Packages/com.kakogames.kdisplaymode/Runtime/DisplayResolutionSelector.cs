using System;
using System.Collections.Generic;

namespace KDisplayMode
{
    /// <summary>Picks a resolution that suits a display from the resolutions a game offers.</summary>
    public static class DisplayResolutionSelector
    {
        /// <summary>
        /// Returns the candidate with the most pixels among those that fit in <paramref name="bounds"/>.
        /// If none fits, returns the candidate with the fewest pixels.
        /// </summary>
        /// <exception cref="ArgumentException"><paramref name="candidates"/> is empty.</exception>
        public static DisplayResolution SelectLargestFitting(
            IReadOnlyList<DisplayResolution> candidates, DisplayResolution bounds)
        {
            if (candidates.Count == 0) throw new ArgumentException("At least one candidate is required.", nameof(candidates));

            var smallest = candidates[0];
            DisplayResolution? best = null;
            for (var i = 0; i < candidates.Count; i++)
            {
                var candidate = candidates[i];
                if (PixelCount(candidate) < PixelCount(smallest)) smallest = candidate;
                if (candidate.Width > bounds.Width || candidate.Height > bounds.Height) continue;
                if (best == null || PixelCount(candidate) > PixelCount(best.Value)) best = candidate;
            }
            return best ?? smallest;
        }

        /// <summary>
        /// Same as <see cref="SelectLargestFitting(IReadOnlyList{DisplayResolution}, DisplayResolution)"/>,
        /// but considers only candidates that are also in <paramref name="supported"/>.
        /// If no candidate is supported, <paramref name="supported"/> is ignored.
        /// </summary>
        /// <exception cref="ArgumentException"><paramref name="candidates"/> is empty.</exception>
        public static DisplayResolution SelectLargestFitting(
            IReadOnlyList<DisplayResolution> candidates, IReadOnlyList<DisplayResolution> supported, DisplayResolution bounds)
        {
            var usable = new List<DisplayResolution>();
            for (var i = 0; i < candidates.Count; i++)
            {
                if (Contains(supported, candidates[i])) usable.Add(candidates[i]);
            }
            return SelectLargestFitting(usable.Count > 0 ? usable : candidates, bounds);
        }

        private static bool Contains(IReadOnlyList<DisplayResolution> resolutions, DisplayResolution target)
        {
            for (var i = 0; i < resolutions.Count; i++)
            {
                if (resolutions[i] == target) return true;
            }
            return false;
        }

        private static long PixelCount(DisplayResolution resolution) => (long)resolution.Width * resolution.Height;
    }
}
