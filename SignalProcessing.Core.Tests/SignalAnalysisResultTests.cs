using System;
using System.Collections.Generic;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SignalAnalysisResultTests
    {
        [Fact]
        public void Constructor_NullSignal_ThrowsArgumentNullException()
        {
            List<SignalMarker> markers = new List<SignalMarker>();

            Assert.Throws<ArgumentNullException>("signal",
                () => new SignalAnalysisResult(null, markers));
        }

        [Fact]
        public void Constructor_NullMarkers_ThrowsArgumentNullException()
        {
            SingleChannelSignal signal = new SingleChannelSignal(new float[] { 0, 1 }, 10f);

            Assert.Throws<ArgumentNullException>("markers",
                () => new SignalAnalysisResult(signal, null));
        }

        [Fact]
        public void Constructor_MarkerIndexOutOfData_ThrowsArgumentOutOfRangeException()
        {
            SingleChannelSignal signal = new SingleChannelSignal(new float[] { 0, 1 }, 10f);
            List<SignalMarker> markers = new List<SignalMarker> { new SignalMarker(2, CrossingDirection.Up) };

            Assert.Throws<ArgumentOutOfRangeException>("markers",
                () => new SignalAnalysisResult(signal, markers));
        }

        [Fact]
        public void Markers_SourceListChangedAfterCreation_ResultIsNotAffected()
        {
            SingleChannelSignal signal = new SingleChannelSignal(new float[] { 0, 1, 2 }, 10f);
            List<SignalMarker> source = new List<SignalMarker> { new SignalMarker(1, CrossingDirection.Up) };

            SignalAnalysisResult result = new SignalAnalysisResult(signal, source);
            source.Add(new SignalMarker(2, CrossingDirection.Down));

            Assert.Single(result.Markers);
            Assert.IsNotType<List<SignalMarker>>(result.Markers);
        }
    }
}