using Layered_BP.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layered_BP.Model
{
    internal class UserModel
    {
        protected int userID;
        protected string userName;
        protected string role;

        public UserModel()
        {
        }

        public UserModel(int userID, string userName, string role)
        {
            this.userID = userID;
            this.userName = userName;
            this.role = role;
        }

        public int GetUserID()
        {
            return userID;
        }

        public void SetUserID(int userID)
        {
            this.userID = userID;
        }

        public string GetUserName()
        {
            return userName;
        }

        public void SetUserName(string userName)
        {
            this.userName = userName;
        }

        public string GetRole()
        {
            return role;
        }

        public void SetRole(string role)
        {
            this.role = role;
        }
    }
}

internal class CustomerModel : UserModel
{
    private string membership;
    private float totalSpent;

    public CustomerModel() : base()
    {
        role = "Customer";
        membership = "None";
        totalSpent = 0;
    }

    public CustomerModel(int userID, string userName, string membership, float totalSpent)
        : base(userID, userName, "Customer")
    {
        this.membership = membership;
        this.totalSpent = totalSpent;
    }

    public string GetMembership()
    {
        return membership;
    }

    public void SetMembership(string membership)
    {
        this.membership = membership;
    }

    public float GetTotalSpent()
    {
        return totalSpent;
    }

    public void SetTotalSpent(float totalSpent)
    {
        this.totalSpent = totalSpent;
    }

    public void AddSpending(float amount)
    {
        if (amount > 0)
        {
            totalSpent += amount;
            if (totalSpent >= 15000)
                membership = "Gold";
            else if (totalSpent >= 8000)
                membership = "Silver";
        }
    }
}

internal class AdminModel : UserModel
{
    

    public AdminModel() : base()
    {
        role = "Admin";
        
    }

    public AdminModel(int userID, string userName)
        : base(userID, userName, "Admin")
    {
        
    }
}