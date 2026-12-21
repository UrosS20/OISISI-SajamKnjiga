using System;
using System.Collections.Generic;
using System.Globalization;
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
    /// Interaction logic for EditKnjiga.xaml
    /// </summary>
    public partial class EditKnjiga : Window
    {
        private readonly KnjigaController _knjigaController;
        private readonly Knjiga _knjiga;

        public EditKnjiga(KnjigaController controller, Knjiga knjiga)
        {
            InitializeComponent();

            _knjigaController = controller;
            _knjiga = knjiga;

            PopuniPodatke();
        }

        private void PopuniPodatke()
        {
            txtISBN.Text = _knjiga.ISBN;
            txtNaziv.Text = _knjiga.Naziv;
            txtZanr.Text = _knjiga.ZanrKnjige;
            txtGodinaIzdanja.Text = _knjiga.GodinaIzdanja.ToString();
            txtCena.Text = _knjiga.Cena.ToString(CultureInfo.CurrentCulture);
            txtBrStrana.Text = _knjiga.BrStrana.ToString();
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            // Provera obaveznih polja
            if (string.IsNullOrWhiteSpace(txtISBN.Text) ||
                string.IsNullOrWhiteSpace(txtNaziv.Text) ||
                string.IsNullOrWhiteSpace(txtZanr.Text) ||
                string.IsNullOrWhiteSpace(txtGodinaIzdanja.Text) ||
                string.IsNullOrWhiteSpace(txtCena.Text) ||
                string.IsNullOrWhiteSpace(txtBrStrana.Text))
            {
                MessageBox.Show(
                    "Popunite sva obavezna polja.",
                    "Neispravan unos",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Provera godine izdanja
            if (!int.TryParse(txtGodinaIzdanja.Text.Trim(), out int godina))
            {
                MessageBox.Show(
                    "Godina izdanja mora biti ceo broj.",
                    "Neispravna godina",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (godina <= 0 || godina > DateTime.Today.Year)
            {
                MessageBox.Show(
                    "Unesite validnu godinu izdanja.",
                    "Neispravna godina",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Provera cene
            if (!double.TryParse(
                txtCena.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out double cena) || cena <= 0)
            {
                MessageBox.Show(
                    "Cena mora biti pozitivan broj.",
                    "Neispravna cena",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Provera broja strana
            if (!int.TryParse(txtBrStrana.Text.Trim(), out int brStrana) ||
                brStrana <= 0)
            {
                MessageBox.Show(
                    "Broj strana mora biti pozitivan ceo broj.",
                    "Neispravan broj strana",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Provera jedinstvenog ISBN-a
            string isbn = txtISBN.Text.Trim();

            bool postojiISBN = _knjigaController.GetAllKnjige()
                .Any(k =>
                    k.Id != _knjiga.Id &&
                    k.ISBN.Equals(
                        isbn,
                        StringComparison.CurrentCultureIgnoreCase));

            if (postojiISBN)
            {
                MessageBox.Show(
                    "Knjiga sa ovim ISBN brojem već postoji.",
                    "Duplikat",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Kreiranje izmenjene knjige
            Knjiga izmenjenaKnjiga = new Knjiga(
                _knjiga.Id,
                isbn,
                txtNaziv.Text.Trim(),
                txtZanr.Text.Trim(),
                godina,
                cena,
                brStrana,
                _knjiga.IzdavacId
            );

            // Čuvanje postojećih veza
            izmenjenaKnjiga.Autori = _knjiga.Autori;
            izmenjenaKnjiga.Kupci = _knjiga.Kupci;
            izmenjenaKnjiga.PosetiociNaListiZelja =
                _knjiga.PosetiociNaListiZelja;

            izmenjenaKnjiga.Izdavac = _knjiga.Izdavac;

            // Poziv kontrolera
            _knjigaController.Update(izmenjenaKnjiga);

            MessageBox.Show(
                "Podaci o knjizi su uspešno izmenjeni.",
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
