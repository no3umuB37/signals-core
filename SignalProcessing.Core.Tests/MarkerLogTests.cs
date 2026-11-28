using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class MarkerLogTests
    {
        [Fact]
        public void OnMarkerDetected_SignalWithKnownCrossings_AccumulatesOneLinePerMarker()
        {
            // {-1, 1, 2, -1, -2, 1}, порог 0 -> три маркера: Up, Down, Up
            SingleChannelSignal signal = new SingleChannelSignal(new float[] { -1, 1, 2, -1, -2, 1 }, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();
            MarkerLog log = new MarkerLog();
            analyzer.MarkerDetected += log.OnMarkerDetected;

            analyzer.Analyze(signal, 0f);

            Assert.Equal(3, log.Lines.Count);
            Assert.Contains("вверх", log.Lines[0]);
            Assert.Contains("вниз", log.Lines[1]);
            Assert.Contains("вверх", log.Lines[2]);
        }

        [Fact]
        public void Reset_AfterLogging_ClearsLines()
        {
            SingleChannelSignal signal = new SingleChannelSignal(new float[] { -1, 1 }, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();
            MarkerLog log = new MarkerLog();
            analyzer.MarkerDetected += log.OnMarkerDetected;
            analyzer.Analyze(signal, 0f);

            log.Reset();

            Assert.Empty(log.Lines);
        }
    }
}