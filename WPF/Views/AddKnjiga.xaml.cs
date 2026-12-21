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
using Core.DAO;
using Core.Models;
using Core.Observer;

namespace WPF.Views
{
    /// <summary>
    /// Interaction logic for AddKnjiga.xaml
    /// </summary>
    public partial class AddKnjiga : Window
    {
        private readonly KnjigaController _knjigaController;

        public AddKnjiga(KnjigaController controller)
        {
            InitializeComponent();
            _knjigaController = controller;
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
                System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.CurrentCulture,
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

            bool postojiISBN = _knjigaController
                .GetAllKnjige()
                .Any(k => k.ISBN.Equals(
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

            // Kreiranje knjige
            Knjiga knjiga = new Knjiga(
                0,
                isbn,
                txtNaziv.Text.Trim(),
                txtZanr.Text.Trim(),
                godina,
                cena,
                brStrana,
                0
            );

            // Poziv kontrolera
            _knjigaController.AddKnjiga(knjiga);

            MessageBox.Show(
                "Knjiga je uspešno dodata.",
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
