using Core.Models;
using Core.Storage;
using Core.Observer;
using System.Collections.Generic;

namespace Core.DAO
{
    public class IzdavacDAO
    {
        private Storage<Izdavac> _storage;
        private List<Izdavac> _izdavaci;

        public Subject IzdavacSubject;

        public IzdavacDAO()
        {
            _storage = new Storage<Izdavac>("izdavaci.csv");
            _izdavaci = _storage.Load();
            IzdavacSubject = new Subject();
        }

        public List<Izdavac> GetAll() => _izdavaci;

        public Izdavac? GetById(int id) => _izdavaci.Find(i => i.Id == id);

        public void Add(Izdavac izdavac)
        {
            int noviId = _izdavaci.Count == 0 ? 1 : _izdavaci.Max(i => i.Id) + 1;
            izdavac.Id = noviId;
            _izdavaci.Add(izdavac);
            _storage.Save(_izdavaci);
            IzdavacSubject.NotifyObservers();

        }

        public void Update(Izdavac izdavac)
        {
            int index = _izdavaci.FindIndex(i => i.Id == izdavac.Id);
            if (index == -1) return;

            _izdavaci[index] = izdavac;
            _storage.Save(_izdavaci);
            IzdavacSubject.NotifyObservers();

        }

        public Izdavac? Delete(int id)
        {
            Izdavac? izdavac = GetById(id);
            if (izdavac == null) return null;

            _izdavaci.Remove(izdavac);
            _storage.Save(_izdavaci);
            IzdavacSubject.NotifyObservers();

            return izdavac;
        }
    }
}
