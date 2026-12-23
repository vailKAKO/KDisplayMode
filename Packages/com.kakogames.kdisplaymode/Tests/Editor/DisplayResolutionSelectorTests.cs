using System;
using NUnit.Framework;

namespace KDisplayMode.Tests
{
    public class DisplayResolutionSelectorTests
    {
        private static readonly DisplayResolution[] Candidates =
        {
            new(2560, 1440), new(1920, 1080), new(1600, 900), new(1280, 720), new(3840, 2160),
        };

        [TestCase(1366, 768, 1280, 720)]
        [TestCase(1280, 800, 1280, 720)]
        [TestCase(1920, 1080, 1920, 1080)]
        [TestCase(1920, 1200, 1920, 1080)]
        [TestCase(2560, 1440, 2560, 1440)]
        [TestCase(3440, 1440, 2560, 1440)]
        [TestCase(3840, 2160, 3840, 2160)]
        [TestCase(5120, 2880, 3840, 2160)]
        [TestCase(1080, 1920, 1280, 720)]
        public void PicksLargestCandidateThatFits(int displayWidth, int displayHeight, int width, int height)
        {
            var selected = DisplayResolutionSelector.SelectLargestFitting(
                Candidates, new DisplayResolution(displayWidth, displayHeight));

            Assert.That(selected, Is.EqualTo(new DisplayResolution(width, height)));
        }

        [Test]
        public void PicksSmallestCandidate_WhenNoneFits()
        {
            var selected = DisplayResolutionSelector.SelectLargestFitting(Candidates, new DisplayResolution(800, 600));

            Assert.That(selected, Is.EqualTo(new DisplayResolution(1280, 720)));
        }

        [Test]
        public void SkipsCandidatesTheDisplayDoesNotSupport()
        {
            var supported = new DisplayResolution[] { new(3440, 1440), new(1920, 1080), new(1280, 720) };

            var selected = DisplayResolutionSelector.SelectLargestFitting(
                Candidates, supported, new DisplayResolution(3440, 1440));

            Assert.That(selected, Is.EqualTo(new DisplayResolution(1920, 1080)));
        }

        [Test]
        public void IgnoresSupportedList_WhenItContainsNoCandidate()
        {
            var supported = new DisplayResolution[] { new(1024, 768) };

            var selected = DisplayResolutionSelector.SelectLargestFitting(
                Candidates, supported, new DisplayResolution(1920, 1080));

            Assert.That(selected, Is.EqualTo(new DisplayResolution(1920, 1080)));
        }

        [Test]
        public void ThrowsWhenThereAreNoCandidates()
        {
            Assert.Throws<ArgumentException>(() => DisplayResolutionSelector.SelectLargestFitting(
                Array.Empty<DisplayResolution>(), new DisplayResolution(1920, 1080)));
        }
    }
}
