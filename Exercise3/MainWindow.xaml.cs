using System.Windows;

namespace Exercise_3
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ChkEngine_Checked(object sender, RoutedEventArgs e)
        {
            chkEngine.Content = "Engine On";

            chkAudio.IsEnabled = true;
            chkWipers.IsEnabled = true;
            chkAC.IsEnabled = true;

            chkAudio.IsChecked = true;
            chkWipers.IsChecked = true;
            chkAC.IsChecked = true;
        }

        private void ChkEngine_Unchecked(object sender, RoutedEventArgs e)
        {
            chkEngine.Content = "Engine Off";

            chkAudio.IsEnabled = false;
            chkWipers.IsEnabled = false;
            chkAC.IsEnabled = false;

            chkAudio.IsChecked = false;
            chkWipers.IsChecked = false;
            chkAC.IsChecked = false;
        }

        private void ChkEngine_Indeterminate(object sender, RoutedEventArgs e)
        {
            chkEngine.Content = "Ignition";

            chkAudio.IsEnabled = true;
            chkAudio.IsChecked = true;

            chkWipers.IsEnabled = true;
            chkWipers.IsChecked = true;

            chkAC.IsEnabled = false;
            chkAC.IsChecked = false;
        }
    }
}