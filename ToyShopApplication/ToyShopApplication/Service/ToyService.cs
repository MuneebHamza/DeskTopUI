using Layered_BP.Repository;
using Layered_BP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layered_BP.Service
{
    internal class ToyService
    {
        private readonly ToyRepository _toyRepository;
        public List<ToyModel> toys;

        public ToyService()
        {
            _toyRepository = new ToyRepository();
            toys = _toyRepository.GetAll();
        }

        public ToyModel FindToy(string name)
        {
            return _toyRepository.GetByName(name);
        }

        public bool AddToy(ToyModel toy)
        {
            bool inserted = _toyRepository.Create(toy);
            if (inserted && toys != null)
            {
                toys.Add(toy);
            }
            return inserted;
        }


        public bool UpdateToy(ToyModel toy, string name, string category, string ageGroup, float price, int stock)
        {
            toy.SetToyName(name);
            toy.SetCategory(category);
            toy.SetAgeGroup(ageGroup);
            toy.SetPrice(price);
            toy.SetStock(stock);

            return _toyRepository.Update(toy);
        }

        public bool RemoveToy(ToyModel toy)
        {

            bool deleted = _toyRepository.Delete(toy.GetToyID());

            if (deleted && toys != null)
            {
                toys.Remove(toy);
            }

            return deleted;
        }

        public bool RestockToy(ToyModel toy, int quantity)
        {

            bool updated = _toyRepository.UpdateStock(toy.GetToyID(), quantity);

            if (updated)
            {
                toy.SetStock(toy.GetStock() + quantity);
            }

            return updated;

        }

        public List<ToyModel> GetAllToys()
        {
            return toys;
        }

        public List<ToyModel> RefreshToys()
        {
            toys = _toyRepository.GetAll();
            return toys;
        }

        public List<ToyModel> SortByStock()
        {
            toys = _toyRepository.GetAll();
            List<ToyModel> sorted = new List<ToyModel>(toys);
            sorted.Sort((x, y) => x.GetStock().CompareTo(y.GetStock()));
            return sorted;
        }

        public List<ToyModel> SortByPrice()
        {
            List<ToyModel> sorted = new List<ToyModel>(toys);
            sorted.Sort((x, y) => x.GetPrice().CompareTo(y.GetPrice()));
            return sorted;
        }

        public List<ToyModel> FilterByCategory(string category)
        {
            return _toyRepository.GetByCategory(category);
        }
    }
}
