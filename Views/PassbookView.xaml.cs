using System.Windows;
using System.Windows.Controls;

namespace PatpediApp.Views
{
    public partial class PassbookView : UserControl
    {
        public PassbookView()
        {
            InitializeComponent();
        }

        private void Print_Click(object sender, RoutedEventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            {
                // Hides the outer border temporarily so it looks like a clean white page when printed
                PrintArea.BorderThickness = new Thickness(0);
                
                // Triggers the Windows Print Screen for that specific area
                printDialog.PrintVisual(PrintArea, "Member Passbook");
                
                // Puts the border back on the screen after printing
                PrintArea.BorderThickness = new Thickness(1);
            }
        }
    }
}