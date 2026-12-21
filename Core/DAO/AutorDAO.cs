using System.Collections.Generic;
using Core.Models;
using Core.Storage;
using Core.Observer;
using System.Collections.ObjectModel;
using System.Linq;

namespace Core.DAO
{
    public class AutorDAO
    {
        private ObservableCollection<Autor> _autori;
        private Storage<Autor> _storage;

        public Subject AutorSubject;


        public AutorDAO()
        {
            _storage = new Storage<Autor>("autor.csv");
            _autori = new ObservableCollection<Autor>(_storage.Load());
            AutorSubject = new Subject();

        }

        public int GenerateID()
        {
            if (_autori.Count == 0) return 0;
            return _autori.Max(a => a.Id) + 1;
        }

        public Autor AddAutor(Autor autor)
        {
            autor.Id = GenerateID();
            _autori.Add(autor);
            _storage.Save(_autori.ToList());
            AutorSubject.NotifyObservers();
            return autor;
        }

        public Autor? UpdateAutor(Autor autor)
        {
            Autor? oldAutor = GetAutorByID(autor.Id);
            if (oldAutor == null) return null;

            oldAutor.Ime = autor.Ime;
            oldAutor.Prezime = autor.Prezime;
            oldAutor.DatumRodjenja = autor.DatumRodjenja;
            oldAutor.Adresa = autor.Adresa;
            oldAutor.Telefon = autor.Telefon;
            oldAutor.Email = autor.Email;
            oldAutor.BrojLicneKarte = autor.BrojLicneKarte;
            oldAutor.GodineIskustva = autor.GodineIskustva;

            _storage.Save(_autori.ToList());
            AutorSubject.NotifyObservers();
            return oldAutor;
        }

        public Autor? RemoveAutor(int id)
        {
            Autor? autor = GetAutorByID(id);
            if (autor == null) return null;

            _autori.Remove(autor);
            _storage.Save(_autori.ToList());
            AutorSubject.NotifyObservers();
            return autor;
        }

        public ObservableCollection<Autor> GetAllAutor()
        {
            return _autori;
        }

        public Autor? GetAutorByID(int id)
        {
            return _autori.FirstOrDefault(a => a.Id == id);
        }

        public List<Autor> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return new List<Autor>();

            return _autori.Where(a =>
                a.Ime.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                a.Prezime.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                a.Telefon.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                a.Email.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                a.BrojLicneKarte.Contains(query, StringComparison.CurrentCultureIgnoreCase))
                .ToList();
        }

        public void Reload()
        {
            _autori.Clear();

            foreach (Autor autor in _storage.Load())
            {
                _autori.Add(autor);
            }
        }

        public List<Autor> GetAllAutor(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
        {
            IEnumerable<Autor> autors = _autori;

            // sortiraj vehicles ukoliko je sortCriteria naveden
            switch (sortCriteria)
            {
                case "Id":
                    autors = _autori.OrderBy(a => a.Id);
                    break;
                case "Ime":
                    autors = _autori.OrderBy(a => a.Ime);
                    break;
                case "Prezime":
                    autors = _autori.OrderBy(a => a.Prezime);
                    break;
                case "DatumRodjenja":
                    autors = _autori.OrderBy(a => a.DatumRodjenja);
                    break;
                case "Telefon":
                    autors = _autori.OrderBy(a => a.Telefon);
                    break;
                case "Email":
                    autors = _autori.OrderBy(a => a.Email);
                    break;
                case "BrojLicneKarte":
                    autors = _autori.OrderBy(a => a.BrojLicneKarte);
                    break;
                case "GodineIskustva":
                    autors = _autori.OrderBy(a => a.GodineIskustva);
                    break;
            }

            // promeni redosled ukoliko ima potrebe za tim
            if (sortDirection == SortDirection.Descending)
                autors = autors.Reverse();

            // paginacija
            autors = autors.Skip((page - 1) * pageSize).Take(pageSize);

            return autors.ToList();
        }
    }
}
