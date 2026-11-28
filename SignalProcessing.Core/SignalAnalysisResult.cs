using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalProcessing.Core
{
    public sealed class SignalAnalysisResult
    {
        public SignalAnalysisResult(SingleChannelSignal signal, IEnumerable<SignalMarker> markers)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));
            if (markers == null)
                throw new ArgumentNullException(nameof(markers));

            List<SignalMarker> copy = new List<SignalMarker>();
            foreach (SignalMarker marker in markers)
            {
                if (marker == null)
                    throw new ArgumentNullException(nameof(markers), "Коллекция маркеров содержит null.");
                if (marker.SampleIndex >= signal.Data.Length)
                    throw new ArgumentOutOfRangeException(nameof(markers), "Индекс маркера выходит за пределы данных сигнала.");
                copy.Add(marker);
            }

            Signal = signal;
            Markers = copy.AsReadOnly();
        }

        public SingleChannelSignal Signal { get; }

        public IReadOnlyList<SignalMarker> Markers { get; }
    }
}
