using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;
using Core.DAO;
using Core.Observer;

namespace Core.Controllers
{
    public class IzdavacController
    {
        private readonly IzdavacDAO _izdavacDAO;

        public IzdavacController()
        {
            _izdavacDAO = new IzdavacDAO();
        }

        public List<Izdavac> GetAllIzdavac()
        {
            return _izdavacDAO.GetAll();
        }

        public void Add(Izdavac izdavac)
        {
            _izdavacDAO.Add(izdavac);
        }

        public void RemoveIzdavac(int id)
        {
            _izdavacDAO.Delete(id);
        }

        public void Subscribe(IObserver observer)
        {
            _izdavacDAO.IzdavacSubject.Subscribe(observer);
        }
    }
}
