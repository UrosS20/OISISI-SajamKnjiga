using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;
using Core.DAO;
using Core.Observer;


namespace Core.Controllers
{
    public class KupovinaController
    {
        private readonly KupovinaDAO _kupovinaDAO;

        public KupovinaController()
        {
            _kupovinaDAO = new KupovinaDAO();
        }

        public List<Kupovina> GetAllKupovine()
        {
            return _kupovinaDAO.GettAllKupovine();
        }

        public void Add(Kupovina kupovina)
        {
            _kupovinaDAO.AddKupovina(kupovina);
        }

        public void RemoveKupovina(int id)
        {
            _kupovinaDAO.RemoveKupovina(id);
        }

        public void Subscribe(IObserver observer)
        {
            _kupovinaDAO.KupovinaSubject.Subscribe(observer);
        }
    }
}
