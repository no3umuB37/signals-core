using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class MarkerDetectedEventArgsTests
    {
        [Fact]
        public void Constructor_SignalAndMarker_ComputesTimeAndValue()
        {
            SingleChannelSignal signal = new SingleChannelSignal(new float[] { 0, 2, -3 }, 10f);
            SignalMarker marker = new SignalMarker(2, CrossingDirection.Down);

            MarkerDetectedEventArgs args = new MarkerDetectedEventArgs(signal, marker);

            Assert.Same(signal, args.Signal);
            Assert.Same(marker, args.Marker);
            Assert.Equal(0.2f, args.Time, 1e-6f);
            Assert.Equal(-3f, args.Value, 1e-6f);
        }
    }
}