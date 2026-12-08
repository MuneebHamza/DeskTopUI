using Layered_BP.Repository;
using Layered_BP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layered_BP.Service
{
    internal class UserService
    {
        private readonly UserRepository _repository;
        public List<UserModel> Users;

        public UserService()
        {
            _repository = new UserRepository();
            Users = _repository.GetAll();
        }

        public CustomerModel FindCustomer(string name)
        {
            UserModel u = _repository.GetByName(name);
            return u as CustomerModel;
        }

        public bool AddCustomer(CustomerModel user)
        {
            bool inserted = _repository.Create(user);
            if (inserted)
            {
                Users = _repository.GetAll();
            }
            return inserted;
        }

        public bool UpdateMembership(CustomerModel user, float amountSpent)
        {
            if (user == null)
                return false;

            user.AddSpending(amountSpent);

            bool updated = _repository.Update(user);
            if (updated)
            {
                Users = _repository.GetAll();
            }
            return updated;
        }

        public List<UserModel> GetAllUsers()
        {
            Users = _repository.GetAll();
            return Users;
        }
    }
}