using System;
using System.Collections.Generic;
using System.Text;
using Core.Models;
using Core.DAO;
using Core.Observer;

namespace Core.Controllers
{
    public class AutorController
    {
        private readonly AutorDAO _autorDAO;

        public AutorController() : this(new AutorDAO())
        {
        }

        public AutorController(AutorDAO autorDAO)
        {
            _autorDAO = autorDAO;
        }

        public List<Autor> GetAllAutor()
        {
            return _autorDAO.GetAllAutor();
        }

        public void Add(Autor autor)
        {
            _autorDAO.AddAutor(autor);
        }

        public void RemoveAutor(int id)
        {
            _autorDAO.RemoveAutor(id);
        }

        public void Subscribe(IObserver observer)
        {
            _autorDAO.AutorSubject.Subscribe(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            _autorDAO.AutorSubject.Unsubscribe(observer);
        }
    }
}
