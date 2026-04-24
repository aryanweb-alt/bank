using System.Globalization;
using System.Windows.Data;

namespace PatpediApp.Helpers
{
    // Converts a percentage (0-100) + parent width → pixel width for progress bars
    public class PctWidthConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type t, object p, CultureInfo c)
        {
            if (values.Length < 2) return 0.0;
            double pct = values[0] is double d ? d : 0.0;
            double parentWidth = values[1] is double pw ? pw : 100.0;
            return Math.Max(0, parentWidth * pct / 100.0);
        }
        public object[] ConvertBack(object v, Type[] t, object p, CultureInfo c) => Array.Empty<object>();
    }
}
