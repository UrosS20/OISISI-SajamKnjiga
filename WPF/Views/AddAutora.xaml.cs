using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Core.Controllers;
using Core.Models;

namespace WPF.Views
{
    /// <summary>
    /// Interaction logic for AddAutora.xaml
    /// </summary>
    public partial class AddAutora : Window
    {
        private readonly AutorController _autorController;

        public AddAutora(AutorController controller)
        {
            InitializeComponent();
            _autorController = controller;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            // Provera obaveznih polja
            if (string.IsNullOrWhiteSpace(txtIme.Text) ||
                string.IsNullOrWhiteSpace(txtPrezime.Text) ||
                string.IsNullOrWhiteSpace(txtAdresa.Text) ||
                string.IsNullOrWhiteSpace(txtTelefon.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtBrojLicneKarte.Text) ||
                string.IsNullOrWhiteSpace(txtGodineIskustva.Text) ||
                dpDatumRodjenja.SelectedDate == null)
            {
                MessageBox.Show(
                    "Popunite sva obavezna polja.",
                    "Neispravan unos",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Provera datuma rođenja
            DateTime datum = dpDatumRodjenja.SelectedDate.Value;

            if (datum.Date > DateTime.Today)
            {
                MessageBox.Show(
                    "Datum rođenja ne može biti u budućnosti.",
                    "Neispravan datum",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Provera godina iskustva
            if (!int.TryParse(txtGodineIskustva.Text.Trim(),
                              out int godineIskustva) ||
                godineIskustva < 0)
            {
                MessageBox.Show(
                    "Godine iskustva moraju biti pozitivan ceo broj ili nula.",
                    "Neispravan unos",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Provera jedinstvenog broja lične karte
            string brojLicneKarte = txtBrojLicneKarte.Text.Trim();

            bool postojiLicnaKarta = _autorController
                .GetAllAutor()
                .Any(a => a.BrojLicneKarte.Equals(
                    brojLicneKarte,
                    StringComparison.CurrentCultureIgnoreCase));

            if (postojiLicnaKarta)
            {
                MessageBox.Show(
                    "Autor sa ovim brojem lične karte već postoji.",
                    "Duplikat",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Obrada adrese
            string[] deloviAdrese = txtAdresa.Text.Split(',');

            if (deloviAdrese.Length != 4 ||
                deloviAdrese.Any(d => string.IsNullOrWhiteSpace(d)))
            {
                MessageBox.Show(
                    "Adresu unesite u formatu: ulica, broj, grad, država.",
                    "Neispravna adresa",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            Adresa adresa = new Adresa(
                0,
                deloviAdrese[0].Trim(),
                deloviAdrese[1].Trim(),
                deloviAdrese[2].Trim(),
                deloviAdrese[3].Trim()
            );

            // Kreiranje autora
            Autor autor = new Autor(
                0,
                txtIme.Text.Trim(),
                txtPrezime.Text.Trim(),
                DateOnly.FromDateTime(datum),
                adresa,
                txtTelefon.Text.Trim(),
                txtEmail.Text.Trim(),
                brojLicneKarte,
                godineIskustva,
                new System.Collections.Generic.List<Knjiga>()
            );

            // Poziv kontrolera
            _autorController.Add(autor);

            MessageBox.Show(
                "Autor je uspešno dodat.",
                "Uspešno dodavanje",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
