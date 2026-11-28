using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalProcessing.Core
{
    public sealed class SignalMarker
    {
        public SignalMarker(int sampleIndex, CrossingDirection direction)
        {
            if (sampleIndex < 0)
                throw new ArgumentOutOfRangeException(nameof(sampleIndex), "Индекс отсчёта не может быть отрицательным.");
            if (!Enum.IsDefined(typeof(CrossingDirection), direction))
                throw new ArgumentOutOfRangeException(nameof(direction), "Недопустимое значение направления пересечения.");

            SampleIndex = sampleIndex;
            Direction = direction;
        }

        public int SampleIndex { get; }

        public CrossingDirection Direction { get; }
    }
}