using Layered_BP.Repository;
using System;
using Layered_BP.Model;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layered_BP.Service
{
    internal class SalesService
    {
        private readonly SalesRepository _repository;
        public List<SalesModel> Sales;
        public float TotalRevenue;

        public SalesService()
        {
            _repository = new SalesRepository();
            RefreshSalesAndRevenue();
        }

        private void RefreshSalesAndRevenue()
        {
            Sales = _repository.GetAll();
            TotalRevenue = 0;
            foreach (SalesModel s in Sales)
                TotalRevenue += s.GetAmount();
        }

        public bool AddSale(SalesModel sale)
        {
            bool inserted = _repository.Create(sale);
            if (inserted)
            {
                RefreshSalesAndRevenue();
            }
            return inserted;
        }

        public List<SalesModel> GetAllSales()
        {
            RefreshSalesAndRevenue();
            return Sales;
        }

        public List<SalesModel> SortByRevenue()
        {
            RefreshSalesAndRevenue();
            List<SalesModel> sorted = new List<SalesModel>(Sales);
            sorted.Sort((x, y) => y.GetAmount().CompareTo(x.GetAmount()));
            return sorted;
        }
    }
}