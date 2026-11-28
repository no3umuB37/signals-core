using System;
using System.Collections.Generic;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class ThresholdAnalyzerTests
    {
        [Fact]
        public void Analyze_NoSubscribers_ReturnsExpectedMarkersAndKeepsSignal()
        {
            float[] data = { -1, 1, 2, -1, -2, 1 };
            float[] original = (float[])data.Clone();
            SingleChannelSignal signal = new SingleChannelSignal(data, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();

            SignalAnalysisResult result = analyzer.Analyze(signal, 0f);

            int[] indices = { 1, 3, 5 };
            CrossingDirection[] directions =
            {
                CrossingDirection.Up, CrossingDirection.Down, CrossingDirection.Up
            };
            Assert.Equal(indices.Length, result.Markers.Count);
            for (int i = 0; i < indices.Length; i++)
            {
                Assert.Equal(indices[i], result.Markers[i].SampleIndex);
                Assert.Equal(directions[i], result.Markers[i].Direction);
            }
            Assert.Same(signal, result.Signal);
            AssertSignal.Equal(original, signal.Data);
        }

        [Fact]
        public void Analyze_ThresholdPlateau_ReturnsTwoMarkers()
        {
            float[] data = { -1, 0, 0, -1 };
            SingleChannelSignal signal = new SingleChannelSignal(data, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();

            SignalAnalysisResult result = analyzer.Analyze(signal, 0f);

            Assert.Equal(2, result.Markers.Count);
            Assert.Equal(1, result.Markers[0].SampleIndex);
            Assert.Equal(CrossingDirection.Up, result.Markers[0].Direction);
            Assert.Equal(3, result.Markers[1].SampleIndex);
            Assert.Equal(CrossingDirection.Down, result.Markers[1].Direction);
        }

        [Theory]
        [MemberData(nameof(NoCrossingData))]
        public void Analyze_NoCrossings_ReturnsEmptyResultWithoutEvents(float[] data)
        {
            SingleChannelSignal signal = new SingleChannelSignal(data, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();
            int notifications = 0;
            analyzer.MarkerDetected += (sender, e) => notifications++;

            SignalAnalysisResult result = analyzer.Analyze(signal, 0f);

            Assert.Empty(result.Markers);
            Assert.Equal(0, notifications);
        }

        public static IEnumerable<object[]> NoCrossingData()
        {
            yield return new object[] { new float[0] };
            yield return new object[] { new float[] { 1 } };
            yield return new object[] { new float[] { 1, 2, 3 } };
        }

        [Fact]
        public void Analyze_TwoSubscribersWithUnsubscribe_SecondStopsReceiving()
        {
            float[] data = { -1, 1 };
            SingleChannelSignal signal = new SingleChannelSignal(data, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();

            int firstCount = 0;
            int secondCount = 0;
            object capturedSender = null;
            MarkerDetectedEventArgs capturedArgs = null;

            EventHandler<MarkerDetectedEventArgs> first = (sender, e) =>
            {
                firstCount++;
                capturedSender = sender;
                capturedArgs = e;
            };
            EventHandler<MarkerDetectedEventArgs> second = (sender, e) => secondCount++;

            analyzer.MarkerDetected += first;
            analyzer.MarkerDetected += second;

            SignalAnalysisResult firstResult = analyzer.Analyze(signal, 0f);

            analyzer.MarkerDetected -= second;

            SignalAnalysisResult secondResult = analyzer.Analyze(signal, 0f);

            Assert.Equal(2, firstCount);
            Assert.Equal(1, secondCount);
            Assert.Single(firstResult.Markers);
            Assert.Single(secondResult.Markers);
            Assert.Same(analyzer, capturedSender);
            Assert.Same(signal, capturedArgs.Signal);
            Assert.Same(secondResult.Markers[0], capturedArgs.Marker);
        }

        [Fact]
        public void Analyze_NullSignal_ThrowsArgumentNullException()
        {
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();

            Assert.Throws<ArgumentNullException>("signal",
                () => analyzer.Analyze(null, 0f));
        }

        [Theory]
        [MemberData(nameof(InvalidThresholds))]
        public void Analyze_InvalidThreshold_ThrowsArgumentOutOfRangeException(float threshold)
        {
            SingleChannelSignal signal = new SingleChannelSignal(new float[] { -1, 1 }, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();
            int notifications = 0;
            analyzer.MarkerDetected += (sender, e) => notifications++;

            Assert.Throws<ArgumentOutOfRangeException>("threshold",
                () => analyzer.Analyze(signal, threshold));
            Assert.Equal(0, notifications);
        }

        public static IEnumerable<object[]> InvalidThresholds()
        {
            yield return new object[] { float.NaN };
            yield return new object[] { float.PositiveInfinity };
            yield return new object[] { float.NegativeInfinity };
        }

        [Theory]
        [MemberData(nameof(InvalidSignalData))]
        public void Analyze_SignalWithNonFiniteValue_ThrowsArgumentException(float[] data)
        {
            SingleChannelSignal signal = new SingleChannelSignal(data, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();
            int notifications = 0;
            analyzer.MarkerDetected += (sender, e) => notifications++;

            ArgumentException exception = Assert.Throws<ArgumentException>(
                () => analyzer.Analyze(signal, 0f));
            Assert.Equal("signal", exception.ParamName);
            Assert.Equal(0, notifications);
        }

        public static IEnumerable<object[]> InvalidSignalData()
        {
            yield return new object[] { new float[] { -1, 1, float.NaN } };
            yield return new object[] { new float[] { 0, float.PositiveInfinity } };
            yield return new object[] { new float[] { 0, float.NegativeInfinity } };
        }
    }
}