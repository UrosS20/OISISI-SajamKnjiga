using System.Collections.Generic;
using Core.Models;
using Core.DAO;
using Core.Observer;

namespace Core.Controllers
{
    public class AdresaControllers
    {
        private readonly AdresaDAO _adreseDAO;
        
        public AdresaControllers(){
            _adreseDAO = new AdresaDAO();
        }

        public List<Adresa> GetAllAdresa()
        {
            return _adreseDAO.GetAllAdresa();
        }

        public void Add(Adresa adresa)
        {
            _adreseDAO.AddAdresa(adresa);
        }

        public void Delete(int id)
        {
            _adreseDAO.RemoveAdresa(id);
        }

        public void Subscribe(IObserver observer)
        {
            _adreseDAO.AdresaSubject.Subscribe(observer);
        }
    }
}