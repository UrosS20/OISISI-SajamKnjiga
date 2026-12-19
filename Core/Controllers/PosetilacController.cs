using System;
using System.Collections.Generic;
using System.Text;
using Core.DAO;
using Core.Models;
using Core.Observer;

namespace Core.Controllers
{
    public class PosetilacController
    {
        private readonly PosetilacDAO _posetilacDAO;

        public PosetilacController() : this(new PosetilacDAO())
        {
        }

        public PosetilacController(PosetilacDAO posetilacDAO)
        {
            _posetilacDAO = posetilacDAO;
        }

        public List<Posetilac> GetAllPosetioci()
        {
            return _posetilacDAO.GetAllPosetioci();
        }

        public void Add(Posetilac posetilac)
        {
            _posetilacDAO.AddPosetilac(posetilac);
        }

        public void RemovePosetilac(int id)
        {
            _posetilacDAO.RemovePosetilac(id);
        }

        public void Subscribe(IObserver observer)
        {
            _posetilacDAO.PosetilacSubject.Subscribe(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            _posetilacDAO.PosetilacSubject.Unsubscribe(observer);
        }
    }
}
