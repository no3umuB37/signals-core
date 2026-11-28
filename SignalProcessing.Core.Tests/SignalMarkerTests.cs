using System;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SignalMarkerTests
    {
        [Fact]
        public void Constructor_IndexAndDirection_StoresValues()
        {
            SignalMarker marker = new SignalMarker(3, CrossingDirection.Up);

            Assert.Equal(3, marker.SampleIndex);
            Assert.Equal(CrossingDirection.Up, marker.Direction);
        }

        [Fact]
        public void Constructor_NegativeIndex_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>("sampleIndex",
                () => new SignalMarker(-1, CrossingDirection.Up));
        }

        [Fact]
        public void Constructor_UndefinedDirection_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>("direction",
                () => new SignalMarker(0, (CrossingDirection)42));
        }
    }
}