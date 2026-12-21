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
    /// Interaction logic for EditAutora.xaml
    /// </summary>
    public partial class EditAutora : Window
    {
        private readonly AutorController _autorController;
        private readonly Autor _autor;

        public EditAutora(AutorController controller, Autor autor)
        {
            InitializeComponent();

            _autorController = controller;
            _autor = autor;

            PopuniPodatke();
        }

        private void PopuniPodatke()
        {
            txtIme.Text = _autor.Ime;
            txtPrezime.Text = _autor.Prezime;

            dpDatumRodjenja.SelectedDate =
                _autor.DatumRodjenja.ToDateTime(TimeOnly.MinValue);

            txtAdresa.Text =
                $"{_autor.Adresa.Ulica}, " +
                $"{_autor.Adresa.Broj}, " +
                $"{_autor.Adresa.Grad}, " +
                $"{_autor.Adresa.Drzava}";

            txtTelefon.Text = _autor.Telefon;
            txtEmail.Text = _autor.Email;
            txtBrojLicneKarte.Text = _autor.BrojLicneKarte;
            txtGodineIskustva.Text = _autor.GodineIskustva.ToString();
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
            if (!int.TryParse(txtGodineIskustva.Text.Trim(), out int godineIskustva) ||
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

            bool postojiLicnaKarta = _autorController.GetAllAutor()
                .Any(a =>
                    a.Id != _autor.Id &&
                    a.BrojLicneKarte.Equals(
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
                _autor.Adresa.Id,
                deloviAdrese[0].Trim(),
                deloviAdrese[1].Trim(),
                deloviAdrese[2].Trim(),
                deloviAdrese[3].Trim()
            );

            // Kreiranje izmenjenog autora
            Autor izmenjeniAutor = new Autor(
                _autor.Id,
                txtIme.Text.Trim(),
                txtPrezime.Text.Trim(),
                DateOnly.FromDateTime(datum),
                adresa,
                txtTelefon.Text.Trim(),
                txtEmail.Text.Trim(),
                brojLicneKarte,
                godineIskustva,
                _autor.Knjige
            );

            // Čuvanje izmena
            _autorController.Update(izmenjeniAutor);

            MessageBox.Show(
                "Podaci o autoru su uspešno izmenjeni.",
                "Uspešna izmena",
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
