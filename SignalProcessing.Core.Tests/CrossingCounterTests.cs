using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class CrossingCounterTests
    {
        [Fact]
        public void OnMarkerDetected_SignalWithKnownCrossings_CountsUpAndDown()
        {
            // {-1, 1, 2, -1, -2, 1}, порог 0 -> Up(1), Down(3), Up(5)
            SingleChannelSignal signal = new SingleChannelSignal(new float[] { -1, 1, 2, -1, -2, 1 }, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();
            CrossingCounter counter = new CrossingCounter();
            analyzer.MarkerDetected += counter.OnMarkerDetected;

            analyzer.Analyze(signal, 0f);

            Assert.Equal(2, counter.UpCount);
            Assert.Equal(1, counter.DownCount);
        }

        [Fact]
        public void Reset_AfterCounting_SetsCountsToZero()
        {
            SingleChannelSignal signal = new SingleChannelSignal(new float[] { -1, 1, -1 }, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();
            CrossingCounter counter = new CrossingCounter();
            analyzer.MarkerDetected += counter.OnMarkerDetected;
            analyzer.Analyze(signal, 0f);

            counter.Reset();

            Assert.Equal(0, counter.UpCount);
            Assert.Equal(0, counter.DownCount);
        }
    }
}