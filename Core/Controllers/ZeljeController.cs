using System;
using System.Collections.Generic;
using System.Text;
using Core.DAO;
using Core.Models;
using Core.Observer;

namespace Core.Controllers
{
    public class ZeljeController
    {
        private readonly ZeljeDAO _zeljeDAO;

        public ZeljeController()
        {
            _zeljeDAO = new ZeljeDAO();
        }

        public List<Zelje> GetAllZelje()
        {
            return _zeljeDAO.GetAllZelje();
        }

        public void AddZelja(string brojClanskeKarte, int knjigaId)
        {
            _zeljeDAO.AddZelja (brojClanskeKarte, knjigaId);
        }

        public void RemoveZelja(string brojClanskeKarte, int knjigaId)
        {
            _zeljeDAO.RemoveZelja(brojClanskeKarte, knjigaId);
        }

        public void Subscribe(IObserver observer)
        {
            _zeljeDAO.ZeljaSubject.Subscribe(observer);
        }
    }
}
