using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace WPF
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _statusTimer;

        public MainWindow()
        {
            InitializeComponent();
            PokreniStatusSat();
        }

        private void PokreniStatusSat()
        {
            lblStatusDateTime.Text = DateTime.Now.ToString("HH:mm dd.MM.yyyy.");

            _statusTimer = new DispatcherTimer();
            _statusTimer.Interval = TimeSpan.FromSeconds(1);
            _statusTimer.Tick += (s, e) =>
            {
                lblStatusDateTime.Text = DateTime.Now.ToString("HH:mm dd.MM.yyyy.");
            };
            _statusTimer.Start();
        }

        private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MainTabControl.SelectedItem is TabItem aktivniTab && lblStatusAppTab != null)
            {
                lblStatusAppTab.Text = $"Sajam knjiga - {aktivniTab.Header}";
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            this.Width = SystemParameters.PrimaryScreenWidth * 0.75;
            this.Height = SystemParameters.PrimaryScreenHeight * 0.75;
            this.Left = (SystemParameters.PrimaryScreenWidth - this.Width) / 2;
            this.Top = (SystemParameters.PrimaryScreenHeight - this.Height) / 2;
        }

        private void OpenPosetioci_Click(object sender, RoutedEventArgs e) => MainTabControl.SelectedItem = TabPosetioci;
        private void OpenKnjige_Click(object sender, RoutedEventArgs e) => MainTabControl.SelectedItem = TabKnjige;
        private void OpenAutori_Click(object sender, RoutedEventArgs e) => MainTabControl.SelectedItem = TabAutori;

        private void MenuClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void MenuAbout_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Sajam knjiga — Verzija 1.0");
            sb.AppendLine("Informacioni sistem uprave sajma knjiga za evidenciju posetilaca, autora, knjiga, izdavača i kupovina.");
            sb.AppendLine();
            sb.AppendLine("Autori aplikacije:");
            sb.AppendLine("• Uros Savkovic");
            sb.AppendLine("• Luka Stojakovic");

            MessageBox.Show(sb.ToString(), "About - Sajam knjiga", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.C)
            {
                // Ako korisnik kopira tekst u polju za pretragu, nemoj zatvoriti prozor
                if (Keyboard.FocusedElement is TextBox)
                    return;

                MenuClose_Click(sender, e);
                e.Handled = true;
            }
        }
    }
}