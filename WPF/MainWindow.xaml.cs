using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Core.DAO;
using Core.Models;

namespace WPF
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _statusTimer;
        private readonly PosetilacDAO _posetilacDAO = new PosetilacDAO();
        private readonly AutorDAO _autorDAO = new AutorDAO();
        private readonly KnjigaDAO _knjigaDAO = new KnjigaDAO();

        public MainWindow()
        {
            InitializeComponent();
            UcitajPodatke();
            PokreniStatusSat();
        }

        private void UcitajPodatke()
        {
            dgPosetioci.ItemsSource = _posetilacDAO.GetAllPosetioci();
            dgAutori.ItemsSource = _autorDAO.GetAllAutor();
            dgKnjige.ItemsSource = _knjigaDAO.GetAllKnjige();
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
                if (txtPretraga != null && string.IsNullOrWhiteSpace(txtPretraga.Text))
                    UcitajPodatke();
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

        private void BtnToolbarSearch_Click(object sender, RoutedEventArgs e)
        {
            PretraziAktivniTab();
        }

        private void txtPretraga_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                PretraziAktivniTab();
                e.Handled = true;
            }
        }

        private void PretraziAktivniTab()
        {
            string kriterijum = txtPretraga.Text.Trim();

            if (MainTabControl.SelectedItem == TabPosetioci)
                dgPosetioci.ItemsSource = string.IsNullOrWhiteSpace(kriterijum)
                    ? _posetilacDAO.GetAllPosetioci()
                    : _posetilacDAO.Search(kriterijum);
            else if (MainTabControl.SelectedItem == TabAutori)
                dgAutori.ItemsSource = string.IsNullOrWhiteSpace(kriterijum)
                    ? _autorDAO.GetAllAutor()
                    : _autorDAO.Search(kriterijum);
            else if (MainTabControl.SelectedItem == TabKnjige)
                dgKnjige.ItemsSource = string.IsNullOrWhiteSpace(kriterijum)
                    ? _knjigaDAO.GetAllKnjige()
                    : _knjigaDAO.Search(kriterijum);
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
    }
}