using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PatpediApp.Data;
using PatpediApp.ViewModels;
using PatpediApp.Views;

namespace PatpediApp
{
    public partial class MainWindow : Window
    {
        private Database _db = null!;
        
        // ViewModels
        private DashboardViewModel  _dashVM       = null!;
        private MembersViewModel    _membersVM    = null!;
        private SchoolsViewModel    _schoolsVM    = null!;
        private LoansViewModel      _loansVM      = null!;
        private MonthlyViewModel    _monthlyVM    = null!;
        private ExpensesViewModel   _expVM        = null!;
        private ReportsViewModel    _reportsVM    = null!;
        private MonthEndViewModel   _monthEndVM   = null!;
        private PassbookViewModel   _passbookVM   = null!;
        private DefaultersViewModel _defaultersVM = null!;
        private BackupViewModel     _backupVM     = null!;

        // Views
        private DashboardView  _dashView       = null!;
        private MembersView    _membersView    = null!;
        private SchoolsView    _schoolsView    = null!;
        private LoansView      _loansView      = null!;
        private MonthlyView    _monthlyView    = null!;
        private ExpensesView   _expView        = null!;
        private ReportsView    _reportsView    = null!;
        private MonthEndView   _monthEndView   = null!;
        private PassbookView   _passbookView   = null!;
        private DefaultersView _defaultersView = null!;
        private BackupView     _backupView     = null!;

        private bool _isCollapsed = false;

        public MainWindow()
        {
            InitializeComponent();
            InitApp();
        }

        private void InitApp()
        {
            string appData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PatpediApp");
            Directory.CreateDirectory(appData);
            string dbPath = Path.Combine(appData, "patpedi.db");

            _db = new Database(dbPath);

            // Initialize ViewModels and Views
            _dashVM = new DashboardViewModel(_db);
            _membersVM = new MembersViewModel(_db);
            _schoolsVM = new SchoolsViewModel(_db);
            _loansVM = new LoansViewModel(_db);
            _monthlyVM = new MonthlyViewModel(_db);
            _expVM = new ExpensesViewModel(_db);
            _reportsVM = new ReportsViewModel(_db);
            _monthEndVM = new MonthEndViewModel(_db);
            _passbookVM = new PassbookViewModel(_db);
            _defaultersVM = new DefaultersViewModel(_db);
            _backupVM = new BackupViewModel(_db);

            _dashView = new DashboardView { DataContext = _dashVM };
            _membersView = new MembersView { DataContext = _membersVM };
            _schoolsView = new SchoolsView { DataContext = _schoolsVM };
            _loansView = new LoansView { DataContext = _loansVM };
            _monthlyView = new MonthlyView { DataContext = _monthlyVM };
            _expView = new ExpensesView { DataContext = _expVM };
            _reportsView = new ReportsView { DataContext = _reportsVM };
            _monthEndView = new MonthEndView { DataContext = _monthEndVM };
            _passbookView = new PassbookView { DataContext = _passbookVM };
            _defaultersView = new DefaultersView { DataContext = _defaultersVM };
            _backupView = new BackupView { DataContext = _backupVM };

            SwitchTab("Dashboard");
        }

        private void Nav_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null) SwitchTab(btn.Tag.ToString()!);
        }

        private void SwitchTab(string tag)
        {
            // Reset styles using the StackPanel names
            var allBtns = NavExpanded.Children.OfType<Button>().ToList();
            var allIcons = NavCollapsed.Children.OfType<Button>().ToList();

            foreach (var b in allBtns) b.Style = (Style)FindResource("NavBtn");
            foreach (var b in allIcons) b.Style = (Style)FindResource("NavBtnIcon");

            // Set active style
            var activeBtn = allBtns.FirstOrDefault(b => b.Tag?.ToString() == tag);
            if (activeBtn != null) activeBtn.Style = (Style)FindResource("NavBtnActive");

            var activeIcon = allIcons.FirstOrDefault(b => b.Tag?.ToString() == tag);
            if (activeIcon != null) activeIcon.Style = (Style)FindResource("NavBtnIconActive");

            switch (tag)
            {
                case "Dashboard":  ContentArea.Content = _dashView;       break;
                case "Members":    ContentArea.Content = _membersView;    break;
                case "Schools":    ContentArea.Content = _schoolsView;    break;
                case "Loans":      ContentArea.Content = _loansView;      break;
                case "Monthly":    ContentArea.Content = _monthlyView;    break;
                case "MonthEnd":   ContentArea.Content = _monthEndView;   break;
                case "Passbook":   ContentArea.Content = _passbookView;   break;
                case "Defaulters": ContentArea.Content = _defaultersView; break;
                case "Expenses":   ContentArea.Content = _expView;        break;
                case "Reports":    ContentArea.Content = _reportsView;    break;
                case "Backup":     ContentArea.Content = _backupView;     break;
            }
        }

        private void ToggleSidebar_Click(object sender, RoutedEventArgs e)
        {
            _isCollapsed = !_isCollapsed;
            SidebarCol.Width = _isCollapsed ? new GridLength(70) : new GridLength(260);

            HeaderExpanded.Visibility = _isCollapsed ? Visibility.Collapsed : Visibility.Visible;
            HeaderCollapsed.Visibility = _isCollapsed ? Visibility.Visible : Visibility.Collapsed;
            
            // Toggle the ScrollViewers
            NavExpanded.Parent.GetType().GetProperty("Visibility")?.SetValue(NavExpanded.Parent, _isCollapsed ? Visibility.Collapsed : Visibility.Visible);
            ((UIElement)NavCollapsed.Parent).Visibility = _isCollapsed ? Visibility.Visible : Visibility.Collapsed;

            FooterExpanded.Visibility = _isCollapsed ? Visibility.Collapsed : Visibility.Visible;
            FooterCollapsed.Visibility = _isCollapsed ? Visibility.Visible : Visibility.Collapsed;
            BtnToggle.Content = _isCollapsed ? "▶" : "◀";
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshAllData();
            MessageBox.Show("All data refreshed successfully.", "Refresh", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void RefreshAllData()
        {
            _dashVM.Load(); _membersVM.Load(); _schoolsVM.Load(); _loansVM.Load();
            _monthlyVM.Load(); _expVM.Load(); _reportsVM.Refresh();
        }
    }
}