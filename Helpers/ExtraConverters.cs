using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace PatpediApp.Helpers
{
    public class MonthIndexConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c) => v is int m ? m - 1 : 0;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => v is int i ? i + 1 : 1;
    }

    public class IndentPaddingConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is bool isSub && isSub ? new Thickness(28, 9, 12, 9) : new Thickness(12, 10, 12, 10);
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class BoldIfTotalConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is bool b && b ? FontWeights.Bold : FontWeights.Normal;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class FYEndYearConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            if (v is string fy && fy.Contains('-')) return fy.Split('-')[1];
            return v?.ToString() ?? "";
        }
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class InverseBoolConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c) => v is bool b && !b;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => v is bool b && !b;
    }

    public class OutstandingColorConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            decimal amt = v is decimal d ? d : 0m;
            return amt > 0 ? new SolidColorBrush(Color.FromRgb(180, 83, 9)) : new SolidColorBrush(Color.FromRgb(148, 163, 184));
        }
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class SurplusColorConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            decimal s = v is decimal d ? d : 0m;
            return new SolidColorBrush(s >= 0 ? Color.FromRgb(22, 101, 52) : Color.FromRgb(153, 27, 27));
        }
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class ZeroToVisConv : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is int i && i == 0 ? Visibility.Visible : Visibility.Collapsed;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class InvBoolToVisConv : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is bool b && b ? Visibility.Collapsed : Visibility.Visible;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    // THIS FIXES THE CRASH IN LOANSVIEW
    public class ActiveStringVisibilityConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is string s && s == "active" ? Visibility.Visible : Visibility.Collapsed;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }
}