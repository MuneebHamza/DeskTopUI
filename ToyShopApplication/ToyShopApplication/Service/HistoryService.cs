using Layered_BP.Repository;
using Layered_BP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layered_BP.Service
{
    internal class HistoryService
    {
        private readonly HistoryRepository _repository;
        public List<HistoryModel> History;

        public HistoryService()
        {
            _repository = new HistoryRepository();
            History = _repository.GetAll();
        }

        public bool AddRecord(HistoryModel record)
        {
            bool inserted = _repository.Create(record);
            if (inserted)
            {
                History = _repository.GetAll();
            }
            return inserted;
        }

        public List<HistoryModel> GetAllHistory()
        {
            History = _repository.GetAll();
            return History;
        }

        // =================== history by user
        public List<HistoryModel> GetByUser(int userID)
        {
            History = _repository.GetAll();
            List<HistoryModel> result = new List<HistoryModel>();
            foreach (HistoryModel h in History)
            {
                if (h.GetUserID() == userID)
                    result.Add(h);
            }
            return result;
        }
    }
}