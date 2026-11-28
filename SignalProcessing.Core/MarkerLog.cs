using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace SignalProcessing.Core
{
    public sealed class MarkerLog
    {
        private readonly List<string> _lines = new List<string>();

        public IReadOnlyList<string> Lines
        {
            get { return _lines.AsReadOnly(); }
        }

        public void OnMarkerDetected(object sender, MarkerDetectedEventArgs e)
        {
            if (e == null)
                throw new ArgumentNullException(nameof(e));

            string direction;
            if (e.Marker.Direction == CrossingDirection.Up)
                direction = "вверх";
            else
                direction = "вниз";

            string line = e.Time.ToString("F3", CultureInfo.CurrentCulture)
                + " с; " + e.Value.ToString(CultureInfo.CurrentCulture)
                + "; " + direction;
            _lines.Add(line);
        }

        public void Reset()
        {
            _lines.Clear();
        }
        public void Save(string filePath)
        {
            if (filePath == null)
                throw new ArgumentNullException(nameof(filePath));

            File.WriteAllLines(filePath, _lines);
        }
    }
}