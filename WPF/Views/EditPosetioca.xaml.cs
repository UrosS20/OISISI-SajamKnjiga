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
    /// Interaction logic for EditPosetioca.xaml
    /// </summary>
    public partial class EditPosetioca : Window
    {
        private readonly PosetilacController _posetilacController;
        private readonly Posetilac _posetilac;

        public EditPosetioca(
            PosetilacController controller,
            Posetilac posetilac)
        {
            InitializeComponent();

            _posetilacController = controller;
            _posetilac = posetilac;

            PopuniPodatke();
        }

        private void PopuniPodatke()
        {
            txtBrojClanskeKarte.Text = _posetilac.BrojClanskeKarte;
            txtIme.Text = _posetilac.Ime;
            txtPrezime.Text = _posetilac.Prezime;

            dpDatumRodjenja.SelectedDate =
                _posetilac.DatumRodjenja.ToDateTime(TimeOnly.MinValue);

            txtKontaktTelefon.Text = _posetilac.KontaktTelefon;
            txtEmail.Text = _posetilac.Email;

            txtAdresa.Text =
                $"{_posetilac.Adresa.Ulica}, " +
                $"{_posetilac.Adresa.Broj}, " +
                $"{_posetilac.Adresa.Grad}, " +
                $"{_posetilac.Adresa.Drzava}";

            // Postavljanje postojećeg statusa
            foreach (ComboBoxItem item in cmbStatus.Items)
            {
                if (item.Tag.ToString() == _posetilac.Status.ToString())
                {
                    cmbStatus.SelectedItem = item;
                    break;
                }
            }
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
                cmbStatus.SelectedItem == null)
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
                .Any(p =>
                    p.Id != _posetilac.Id &&
                    p.BrojClanskeKarte.Equals(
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
                _posetilac.Adresa.Id,
                deloviAdrese[0].Trim(),
                deloviAdrese[1].Trim(),
                deloviAdrese[2].Trim(),
                deloviAdrese[3].Trim()
            );

            // Konverzija statusa
            ComboBoxItem izabraniItem =
                cmbStatus.SelectedItem as ComboBoxItem;

            string statusString = izabraniItem.Tag.ToString();

            if (!Enum.TryParse(statusString, out StatusPosetioca status))
            {
                MessageBox.Show(
                    "Izabrani status nije ispravan.",
                    "Neispravan status",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Kreiranje objekta sa izmenjenim podacima
            Posetilac izmenjeniPosetilac = new Posetilac(
                brojKarte,
                txtIme.Text.Trim(),
                txtPrezime.Text.Trim(),
                DateOnly.FromDateTime(datum),
                txtKontaktTelefon.Text.Trim(),
                txtEmail.Text.Trim(),
                _posetilac.TrenutnaGodinaClanstva,
                status,
                _posetilac.ProsecnaOcenaRecenzije
            );

            // Zadržavamo postojeći ID i adresu
            izmenjeniPosetilac.Id = _posetilac.Id;
            izmenjeniPosetilac.Adresa = adresa;

            // Čuvanje izmena
            _posetilacController.Update(izmenjeniPosetilac);

            MessageBox.Show(
                "Podaci o posetiocu su uspešno izmenjeni.",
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
