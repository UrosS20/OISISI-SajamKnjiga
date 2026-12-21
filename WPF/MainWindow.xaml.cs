using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Core.Controllers;
using Core.DAO;
using Core.Models;
using Core.Observer;
using WPF.Views;

namespace WPF
{
    public partial class MainWindow : Window, IObserver
    {
        private DispatcherTimer _statusTimer;
        private readonly PosetilacDAO _posetilacDAO = new PosetilacDAO();
        private readonly AutorDAO _autorDAO = new AutorDAO();
        private readonly KnjigaDAO _knjigaDAO = new KnjigaDAO();
        private readonly KupovinaDAO _kupovinaDAO = new KupovinaDAO();
        private readonly ZeljeDAO _zeljeDAO = new ZeljeDAO();
        private readonly AutorKnjigaDAO _autorKnjigaDAO = new AutorKnjigaDAO();
        private readonly PosetilacController _posetilacController;
        private readonly AutorController _autorController;
        private readonly KnjigaController _knjigaController;

        public MainWindow()
        {
            InitializeComponent();
            _posetilacController = new PosetilacController(_posetilacDAO);
            _autorController = new AutorController(_autorDAO);
            _knjigaController = new KnjigaController(_knjigaDAO);
            _posetilacController.Subscribe(this);
            _autorController.Subscribe(this);
            _knjigaController.Subscribe(this);
            Closed += MainWindow_Closed;
            UcitajPodatke();
            PokreniStatusSat();
        }

        private void MainWindow_Closed(object? sender, EventArgs e)
        {
            _posetilacController.Unsubscribe(this);
            _autorController.Unsubscribe(this);
            _knjigaController.Unsubscribe(this);
            _statusTimer.Stop();
        }

        private void UcitajPodatke()
        {
            dgPosetioci.ItemsSource = _posetilacController.GetAllPosetioci();
            dgAutori.ItemsSource = _autorController.GetAllAutor();
            dgKnjige.ItemsSource = _knjigaController.GetAllKnjige();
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

        private void MenuDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == TabPosetioci)
                ObrisiPosetioca();
            else if (MainTabControl.SelectedItem == TabAutori)
                ObrisiAutora();
            else if (MainTabControl.SelectedItem == TabKnjige)
                ObrisiKnjigu();
        }

        private void ObrisiPosetioca()
        {
            if (dgPosetioci.SelectedItem is not Posetilac posetilac)
            {
                MessageBox.Show("Označite posetioca koji želite da obrišete.", "Brisanje posetioca", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (_kupovinaDAO.GettAllKupovine().Any(k => k.PosetilacKupuje.BrojClanskeKarte == posetilac.BrojClanskeKarte))
            {
                MessageBox.Show("Posetilac ne može biti obrisan jer postoje evidentirane kupovine.", "Brisanje posetioca", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!PotvrdiBrisanje("posetioca", posetilac.Ime + " " + posetilac.Prezime))
                return;

            _zeljeDAO.RemoveZeljeZaPosetioca(posetilac.BrojClanskeKarte);
            _posetilacController.RemovePosetilac(posetilac.Id);
        }

        private void ObrisiAutora()
        {
            if (dgAutori.SelectedItem is not Autor autor)
            {
                MessageBox.Show("Označite autora koji želite da obrišete.", "Brisanje autora", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!PotvrdiBrisanje("autora", autor.Ime + " " + autor.Prezime))
                return;

            _autorKnjigaDAO.RemoveVezeZaAutora(autor.Id);
            _autorController.RemoveAutor(autor.Id);
        }

        private void ObrisiKnjigu()
        {
            if (dgKnjige.SelectedItem is not Knjiga knjiga)
            {
                MessageBox.Show("Označite knjigu koju želite da obrišete.", "Brisanje knjige", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (_kupovinaDAO.GettAllKupovine().Any(k => k.KupljenaKnjiga.Id == knjiga.Id))
            {
                MessageBox.Show("Knjiga ne može biti obrisana jer postoje evidentirane kupovine.", "Brisanje knjige", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!PotvrdiBrisanje("knjige", knjiga.Naziv))
                return;

            _autorKnjigaDAO.RemoveVezeZaKnjigu(knjiga.Id);
            _zeljeDAO.RemoveZeljeZaKnjigu(knjiga.Id);
            _knjigaController.RemoveKnjiga(knjiga.Id);
        }

        private bool PotvrdiBrisanje(string nazivEntiteta, string naziv)
        {
            MessageBoxResult rezultat = MessageBox.Show(
                $"Da li ste sigurni da želite da obrišete {nazivEntiteta} '{naziv}'?",
                "Potvrda brisanja",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            return rezultat == MessageBoxResult.Yes;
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

        public void Update()
        {
            PretraziAktivniTab();

            if (MainTabControl.SelectedItem == TabPosetioci)
            {
                dgPosetioci.Items.Refresh();
            }
            else if (MainTabControl.SelectedItem == TabAutori)
            {
                dgAutori.Items.Refresh();
            }
            else if(MainTabControl.SelectedItem == TabKnjige)
            {
                dgKnjige.Items.Refresh();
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

        private void MenuNew_Click(object sender, RoutedEventArgs e)
        {
            OtvoriFormuZaDodavanje();
        }

        private void BtnToolbarNew_Click(object sender, RoutedEventArgs e)
        {
            OtvoriFormuZaDodavanje();
        }

        private void OtvoriFormuZaDodavanje()
        {
            if (MainTabControl.SelectedItem == TabPosetioci)
            {
                AddPosetioca prozor = new AddPosetioca(_posetilacController);

                prozor.Owner = this;
                prozor.ShowDialog();
            }
            else if (MainTabControl.SelectedItem == TabKnjige)
            {
                AddKnjiga prozor = new AddKnjiga(_knjigaController);
                prozor.Owner = this;
                prozor.ShowDialog();
            }
            else if (MainTabControl.SelectedItem == TabAutori)
            {
                AddAutora prozor = new AddAutora(_autorController);
                prozor.Owner = this;
                prozor.ShowDialog();
            }
            else
            {
                MessageBox.Show(
                    "Forma za dodavanje ovog entiteta još nije implementirana.",
                    "Dodavanje",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void IzmeniPosetioca()
        {
            if (dgPosetioci.SelectedItem is not Posetilac posetilac)
            {
                MessageBox.Show(
                    "Označite posetioca kojeg želite da izmenite.",
                    "Izmena posetioca",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }
            EditPosetioca prozor = new EditPosetioca(_posetilacController, posetilac);
            prozor.Owner = this;
            prozor.ShowDialog();
        }

        private void IzmeniAutora()
        {
            if (dgAutori.SelectedItem is not Autor autor)
            {
                MessageBox.Show(
                    "Označite autora kojeg želite da izmenite.",
                    "Izmena autora",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }

            EditAutora prozor = new EditAutora(
                _autorController,
                autor
            );

            prozor.Owner = this;
            prozor.ShowDialog();
        }

        private void IzmeniKnjigu()
        {
            if (dgKnjige.SelectedItem is not Knjiga knjiga)
            {
                MessageBox.Show(
                    "Označite knjigu koju želite da izmenite.",
                    "Izmena knjige",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }

            EditKnjiga prozor = new EditKnjiga(
                _knjigaController,
                knjiga
            );

            prozor.Owner = this;
            prozor.ShowDialog();
        }

        private void BtnToolbarEdit_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == TabPosetioci)
            {
                IzmeniPosetioca();
            }
            else if(MainTabControl.SelectedItem == TabAutori)
            {
                IzmeniAutora();
            }
            else if (MainTabControl.SelectedItem == TabKnjige)
            {
                IzmeniKnjigu();
            }
            else
            {
                MessageBox.Show(
                    "Izmena ovog entiteta još nije implementirana.",
                    "Izmena",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
    }
}