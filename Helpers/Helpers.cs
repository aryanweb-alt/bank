using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace PatpediApp.Helpers
{
    // ── RelayCommand ────────────────────────────────────────────────
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        { _execute = execute; _canExecute = canExecute; }

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
            : this(_ => execute(), canExecute == null ? null : _ => canExecute()) { }

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
        public bool CanExecute(object? p) => _canExecute?.Invoke(p) ?? true;
        public void Execute(object? p) => _execute(p);
    }

    // ── BaseViewModel ───────────────────────────────────────────────
    public class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        protected bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(name);
            return true;
        }
    }

    // ── Converters ─────────────────────────────────────────────────
    public class BoolToActiveConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is bool b ? (b ? "Active" : "Inactive") : "—";
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class BoolToActiveBrushConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is bool b && b
                ? new SolidColorBrush(Color.FromRgb(22, 101, 52))
                : new SolidColorBrush(Color.FromRgb(100, 116, 139));
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class ActiveBgConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is bool b && b
                ? new SolidColorBrush(Color.FromRgb(220, 252, 231))
                : new SolidColorBrush(Color.FromRgb(241, 245, 249));
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class StatusBrushConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            return v?.ToString() switch
            {
                "active" => new SolidColorBrush(Color.FromRgb(22, 101, 52)),
                "closed" => new SolidColorBrush(Color.FromRgb(100, 116, 139)),
                _ => new SolidColorBrush(Color.FromRgb(100, 116, 139)),
            };
        }
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class StatusBgConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            return v?.ToString() switch
            {
                "active" => new SolidColorBrush(Color.FromRgb(220, 252, 231)),
                "closed" => new SolidColorBrush(Color.FromRgb(241, 245, 249)),
                _ => new SolidColorBrush(Color.FromRgb(241, 245, 249)),
            };
        }
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class CurrencyConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            decimal amt = v is decimal d ? d : (v is double dd ? (decimal)dd : 0m);
            return "₹" + amt.ToString("N0");
        }
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class CatBgConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            return v?.ToString() switch
            {
                "Salary"      => new SolidColorBrush(Color.FromRgb(219, 234, 254)),
                "Office"      => new SolidColorBrush(Color.FromRgb(254, 249, 195)),
                "Audit"       => new SolidColorBrush(Color.FromRgb(237, 233, 254)),
                "Maintenance" => new SolidColorBrush(Color.FromRgb(252, 231, 243)),
                _             => new SolidColorBrush(Color.FromRgb(241, 245, 249)),
            };
        }
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class CatFgConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            return v?.ToString() switch
            {
                "Salary"      => new SolidColorBrush(Color.FromRgb(30, 64, 175)),
                "Office"      => new SolidColorBrush(Color.FromRgb(146, 64, 14)),
                "Audit"       => new SolidColorBrush(Color.FromRgb(109, 40, 217)),
                "Maintenance" => new SolidColorBrush(Color.FromRgb(157, 23, 77)),
                _             => new SolidColorBrush(Color.FromRgb(71, 85, 105)),
            };
        }
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class PaidRowBgConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is bool b && b
                ? new SolidColorBrush(Color.FromRgb(240, 253, 244))
                : new SolidColorBrush(Colors.White);
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class AmountFgConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            decimal amt = v is decimal d ? d : 0m;
            return amt > 0
                ? new SolidColorBrush(Color.FromRgb(180, 83, 9))
                : new SolidColorBrush(Color.FromRgb(148, 163, 184));
        }
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    // Inverse bool → Visibility (true=Collapsed, false=Visible)
    public class InverseBoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is bool b && b ? Visibility.Collapsed : Visibility.Visible;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class NullToVisibilityConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v == null ? Visibility.Collapsed : Visibility.Visible;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }
}
