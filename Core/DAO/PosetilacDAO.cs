using Core.Models;
using Core.Storage;
using Core.Observer;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Collections.ObjectModel;

namespace Core.DAO
{
    public class PosetilacDAO
    {
        private ObservableCollection<Posetilac> _posetioci;
        private Storage<Posetilac> _storage;

        public Subject PosetilacSubject;
        public PosetilacDAO()
        {
            _storage = new Storage<Posetilac>("posetilac.csv");
            _posetioci = new ObservableCollection<Posetilac>(_storage.Load());
            PosetilacSubject = new Subject();
        }

        public int GenerateID()
        {
            if (_posetioci.Count == 0) return 0;
            return _posetioci.Max(p => p.Id) + 1;
        }

        public Posetilac AddPosetilac(Posetilac posetilac)
        {
            posetilac.Id = GenerateID();
            _posetioci.Add(posetilac);
            _storage.Save(_posetioci.ToList());
            PosetilacSubject.NotifyObservers();
            return posetilac;
        }

        public Posetilac? UpdatePosetilac(Posetilac posetilac)
        {
            Posetilac? oldPosetialac = GetPosetilacByID(posetilac.Id);
            if (oldPosetialac == null) return null;

            oldPosetialac.Ime = posetilac.Ime;
            oldPosetialac.Prezime = posetilac.Prezime;
            oldPosetialac.DatumRodjenja = posetilac.DatumRodjenja;
            oldPosetialac.Adresa = posetilac.Adresa;
            oldPosetialac.KontaktTelefon = posetilac.KontaktTelefon;
            oldPosetialac.Email = posetilac.Email;
            oldPosetialac.BrojClanskeKarte = posetilac.BrojClanskeKarte;
            oldPosetialac.TrenutnaGodinaClanstva = posetilac.TrenutnaGodinaClanstva;
            oldPosetialac.Status = posetilac.Status;
            oldPosetialac.ProsecnaOcenaRecenzije = posetilac.ProsecnaOcenaRecenzije;

            _storage.Save(_posetioci.ToList());
            PosetilacSubject.NotifyObservers();
            return oldPosetialac;
        }

        public Posetilac? RemovePosetilac(int id)
        {
            Posetilac? posetilac = GetPosetilacByID(id);
            if (posetilac == null) return null;
            _posetioci.Remove(posetilac);
            _storage.Save(_posetioci.ToList());
            PosetilacSubject.NotifyObservers();
            return posetilac;
        }

        public ObservableCollection<Posetilac> GetAllPosetioci()
        {
            return _posetioci;
        }

        public Posetilac? GetPosetilacByID(int id)
        {
            return _posetioci.FirstOrDefault(p => p.Id == id);
        }

        public List<Posetilac> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new List<Posetilac>();

            return _posetioci.Where(p =>
                p.BrojClanskeKarte.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                p.Ime.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                p.Prezime.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                p.Adresa.ToString().Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                p.KontaktTelefon.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                p.Email.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                p.Status.ToString().Contains(query, StringComparison.CurrentCultureIgnoreCase))
                .ToList();
        }

        public void Reload()
        {
            _posetioci.Clear();

            foreach (Posetilac posetilac in _storage.Load())
            {
                _posetioci.Add(posetilac);
            }
        }
    }
}
