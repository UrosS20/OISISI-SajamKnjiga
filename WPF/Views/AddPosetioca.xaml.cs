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
    /// Interaction logic for AddPosetioca.xaml
    /// </summary>
    public partial class AddPosetioca : Window
    {
        private readonly PosetilacController _posetilacController;

        public AddPosetioca(PosetilacController controller)
        {
            InitializeComponent();
            _posetilacController = controller;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            // Provera obaveznih polja
            if (string.IsNullOrWhiteSpace(txtBrojClanskeKarte.Text) ||
                string.IsNullOrWhiteSpace(txtIme.Text) ||
                string.IsNullOrWhiteSpace(txtPrezime.Text) ||
                string.IsNullOrWhiteSpace(txtKontaktTelefon.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtAdresa.Text) ||
                dpDatumRodjenja.SelectedDate == null ||
                cmbStatus.SelectedValue == null)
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

            // Provera jedinstvenog broja članske karte
            string brojKarte = txtBrojClanskeKarte.Text.Trim();

            bool postojiKarta = _posetilacController
                .GetAllPosetioci()
                .Any(p => p.BrojClanskeKarte.Equals(
                    brojKarte,
                    StringComparison.CurrentCultureIgnoreCase));

            if (postojiKarta)
            {
                MessageBox.Show(
                    "Posetilac sa ovim brojem članske karte već postoji.",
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


            // Konverzija statusa


            ComboBoxItem izabraniItem = cmbStatus.SelectedItem as ComboBoxItem;

            if (izabraniItem == null)
            {
                MessageBox.Show("Nije izabran status.");
                return;
            }

            string statusString = izabraniItem.Tag.ToString();

            StatusPosetioca status;

            if (!Enum.TryParse(statusString, out status))
            {
                MessageBox.Show($"Nepoznat status: {statusString}");
                return;
            }

            // Kreiranje posetioca
            Posetilac posetilac = new Posetilac(
                brojKarte,
                txtIme.Text.Trim(),
                txtPrezime.Text.Trim(),
                DateOnly.FromDateTime(datum),
                txtKontaktTelefon.Text.Trim(),
                txtEmail.Text.Trim(),
                0,
                status,
                0
            );

            posetilac.Adresa = adresa;

            // Poziv kontrolera
            _posetilacController.Add(posetilac);

            MessageBox.Show(
                "Posetilac je uspešno dodat.",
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
