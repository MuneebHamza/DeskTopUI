using Layered_BP.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ToyShopApp;

namespace ToyShopApplication
{
    public partial class frmLogin : Form
    {
        private string role;
        private int attempt = 0;
        public frmLogin(string role)
        {
            InitializeComponent();
            this.role = role;
            lblTitle.Text = role + " Login";
            if (role == "Customer")
            {
                lblUser.Text = "Your Name: ";
                lblPass.Visible = false;
                txtPass.Visible = false;
                btnLogin.Top = 150;
                btnBack.Top = 150;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (role == "Admin")
            {
                DoAdminLogin();
            }
            else
            {
                DoCustomerLogin();
            }
        }

        private void DoAdminLogin()
        {
            string uname = txtUser.Text.Trim();
            string upass = txtPass.Text;

            if (uname == "admin" && upass == "123")
            {
                this.Hide();
                frmAdmin admin = new frmAdmin();
                admin.ShowDialog();
                this.Close();
                return;
            }
            attempt++;
            if (attempt >= 3)
            {
                MessageBox.Show("3 failed attempts. Access denied.");
                this.Close();
                return;
            }

            MessageBox.Show("Invalid username or password. Attempts left: " + (3 - attempt));
            txtPass.Clear();
            txtPass.Focus();
        }

        private void DoCustomerLogin()
        {
            string name = txtUser.Text.Trim();
            if (name == "")
            {
                MessageBox.Show("Please enter your name.");
                return;
            }
            try
            {
                CustomerModel customer = AppData.Users.FindCustomer(name);

                if (customer == null)
                {
                    DialogResult answer = MessageBox.Show(
                        "Name not found. Register as a new customer?",
                        "Register", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (answer != DialogResult.Yes) return;

                    customer = new CustomerModel(GetNextUserId(), name, "None", 0);

                    if (!AppData.Users.AddCustomer(customer))
                    {
                        MessageBox.Show("Could not create the account.");
                        return;
                    }
                    MessageBox.Show("Account created! Welcome, " + name + "!");
                }

                AppData.CurrentCustomer = customer;
                AppData.Cart.ClearCart();

                this.Hide();
                frmStore store = new frmStore();
                store.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error:" + ex.Message);
            }
        }

        private int GetNextUserId()
        {
            int max = 0;
            foreach (UserModel u in AppData.Users.GetAllUsers())
            {
                if (u.GetUserID() > max)
                    max = u.GetUserID();
            }
            return max + 1;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
