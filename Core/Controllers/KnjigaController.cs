using System.Collections.ObjectModel;
using Core.DAO;
using Core.Models;
using Core.Observer;

namespace Core.Controllers
{
    public class KnjigaController
    {
        private readonly KnjigaDAO _knjigaDAO;

        public KnjigaController() : this(new KnjigaDAO())
        {
        }

        public KnjigaController(KnjigaDAO knjigaDAO)
        {
            _knjigaDAO = knjigaDAO;
        }

        public Knjiga AddKnjiga(Knjiga knjiga)
        {
            return _knjigaDAO.AddKnjiga(knjiga);
        }

        public ObservableCollection<Knjiga> GetAllKnjige()
        {
            return _knjigaDAO.GetAllKnjige();
        }

        public Knjiga? RemoveKnjiga(int id)
        {
            return _knjigaDAO.RemoveKnjiga(id);
        }

        public Knjiga? Update(Knjiga knjiga)
        {
            return _knjigaDAO.UpdateKnjiga(knjiga);
        }

        public void Subscribe(IObserver observer)
        {
            _knjigaDAO.KnjigaSubject.Subscribe(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            _knjigaDAO.KnjigaSubject.Unsubscribe(observer);
        }
    }
}
