using System.Collections.Generic;
using Core.Models;
using Core.Storage;
using Core.Observer;

namespace Core.DAO
{
    public class AutorKnjigaDAO
    {
        private readonly List<AutorKnjiga> _veze;
        private readonly Storage<AutorKnjiga> _storage;

        public Subject AutorKnjigaSubject;
        public AutorKnjigaDAO()
        {
            _storage = new Storage<AutorKnjiga>("autor_knjiga.csv");
            _veze = _storage.Load();
            AutorKnjigaSubject = new Subject();
        }

        public void AddVeza(int autorId, int knjigaId)
        {
            AutorKnjiga veza = new AutorKnjiga(autorId, knjigaId);
            _veze.Add(veza);
            _storage.Save(_veze);
            AutorKnjigaSubject.NotifyObservers();
        }

        public void RemoveVeza(int autorId, int knjigaId)
        {
            AutorKnjiga? veza = _veze.Find(v => v.AutorId == autorId && v.KnjigaId == knjigaId);
            if (veza != null)
            {
                _veze.Remove(veza);
                _storage.Save(_veze);
            }
            AutorKnjigaSubject.NotifyObservers();

        }

        public void RemoveVezeZaAutora(int autorId)
        {
            if (_veze.RemoveAll(v => v.AutorId == autorId) > 0)
                _storage.Save(_veze);
            AutorKnjigaSubject.NotifyObservers();

        }

        public void RemoveVezeZaKnjigu(int knjigaId)
        {
            if (_veze.RemoveAll(v => v.KnjigaId == knjigaId) > 0)
                _storage.Save(_veze);
            AutorKnjigaSubject.NotifyObservers();

        }

        public List<AutorKnjiga> GetAllAutoKnjigaVeze()
        {
            return _veze;
        }
    }
}
