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
    public partial class frmAdmin : Form
    {
        public frmAdmin()
        {
            InitializeComponent();
            this.Load += frmAdmin_Load;
            dgvToys.SelectionChanged += dgvToys_SelectionChanged;
            dgvCustomers.SelectionChanged += dgvCustomers_SelectionChanged;
            tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;
        }

        private void frmAdmin_Load(object sender, EventArgs e)
        {
            SetupToyGrid();
            SetupSalesGrid();
            SetupCustomerGrids();
            LoadToys();
        }

        private void SetupToyGrid()
        {
            dgvToys.Columns.Clear();
            dgvToys.Columns.Add("colId", "ID");
            dgvToys.Columns.Add("colName", "Name");
            dgvToys.Columns.Add("colCategory", "Category");
            dgvToys.Columns.Add("colAge", "Age Group");
            dgvToys.Columns.Add("colPrice", "Price");
            dgvToys.Columns.Add("colStock", "Stock");
        }

        private void LoadToys()
        {
            try
            {
                ShowToys(AppData.Toys.RefreshToys());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load toys: " + ex.Message);
            }
        }

        private void ShowToys(List<ToyModel> list)
        {
            dgvToys.Rows.Clear();
            foreach (ToyModel t in list)
            {
                dgvToys.Rows.Add(t.GetToyID(), t.GetToyName(), t.GetCategory(),
                                 t.GetAgeGroup(), t.GetPrice(), t.GetStock());
            }
            dgvToys.ClearSelection();
            ClearFields();
        }

        private void dgvToys_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvToys.SelectedRows.Count == 0) return;

            DataGridViewRow row = dgvToys.SelectedRows[0];
            txtToyId.Text = row.Cells[0].Value.ToString();
            txtToyName.Text = row.Cells[1].Value.ToString();
            txtCategory.Text = row.Cells[2].Value.ToString();
            txtAgeGroup.Text = row.Cells[3].Value.ToString();
            txtPrice.Text = row.Cells[4].Value.ToString();
            txtStock.Text = row.Cells[5].Value.ToString();
            txtToyId.ReadOnly = true;
        }

        private void ClearFields()
        {
            txtToyId.Clear();
            txtToyName.Clear();
            txtCategory.Clear();
            txtAgeGroup.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            txtRestockQty.Clear();
            txtToyId.ReadOnly = false;
        }

        private ToyModel GetSelectedToy()
        {
            if (dgvToys.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a toy from the grid first.");
                return null;
            }

            string id = dgvToys.SelectedRows[0].Cells[0].Value.ToString();
            foreach (ToyModel t in AppData.Toys.RefreshToys())
            {
                if (t.GetToyID() == id) return t;
            }

            MessageBox.Show("Toy not found. Click Show All and try again.");
            return null;
        }

        private bool ReadToyFields(out string name, out string category,
                                  out string ageGroup, out float price, out int stock)
        {
            name = txtToyName.Text.Trim();
            category = txtCategory.Text.Trim();
            ageGroup = txtAgeGroup.Text.Trim();
            price = 0;
            stock = 0;

            if (name == "" || category == "" || ageGroup == "")
            {
                MessageBox.Show("Name, Category and Age Group are required.");
                return false;
            }
            if (!float.TryParse(txtPrice.Text, out price) || price <= 0)
            {
                MessageBox.Show("Price must be a number greater than 0.");
                return false;
            }
            if (!int.TryParse(txtStock.Text, out stock) || stock < 0)
            {
                MessageBox.Show("Stock must be a whole number (0 or more).");
                return false;
            }
            return true;
        }


        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabSales)  LoadSales(false);
            else if (tabMain.SelectedTab == tabCustomers) LoadCustomers();
        }

        // ---------- Sales ----------

        private void SetupSalesGrid()
        {
            dgvSales.Columns.Clear();
            dgvSales.Columns.Add("colSaleDate", "Date");
            dgvSales.Columns.Add("colSaleToy", "Toy Name");
            dgvSales.Columns.Add("colSaleQty", "Quantity");
            dgvSales.Columns.Add("colSaleAmount", "Amount");
        }

        private void LoadSales(bool sortByRevenue)
        {
            try
            {
                List<SalesModel> list;
                if (sortByRevenue)
                {
                    list = AppData.Sales.SortByRevenue();
                }
                else
                {
                    list = AppData.Sales.GetAllSales();
                }

                dgvSales.Rows.Clear();
                foreach (SalesModel s in list)
                {
                    dgvSales.Rows.Add(s.GetSaleDate(), s.GetToyName(),
                                      s.GetQuantity(), s.GetAmount());
                }
                dgvSales.ClearSelection();


                lblTotalRevenue.Text = AppData.Sales.TotalRevenue.ToString("F2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load sales:\n" + ex.Message);
            }
        }


        // ---------- Customers and history ----------

        private void SetupCustomerGrids()
        {
            dgvCustomers.Columns.Clear();
            dgvCustomers.Columns.Add("colCustId", "ID");
            dgvCustomers.Columns.Add("colCustName", "Name");
            dgvCustomers.Columns.Add("colCustMembership", "Membership");
            dgvCustomers.Columns.Add("colCustSpent", "Total Spent");

            dgvHistory.Columns.Clear();
            dgvHistory.Columns.Add("colHistDate", "Date");
            dgvHistory.Columns.Add("colHistToy", "Toy Name");
            dgvHistory.Columns.Add("colHistPrice", "Price");
            dgvHistory.Columns.Add("colHistQty", "Quantity");
            dgvHistory.Columns.Add("colHistAmount", "Amount");
        }

        private void LoadCustomers()
        {
            try
            {
                dgvCustomers.Rows.Clear();
                dgvHistory.Rows.Clear();

                foreach (UserModel u in AppData.Users.GetAllUsers())
                {
                    CustomerModel c = u as CustomerModel;
                    if (c == null)
                        continue;

                    dgvCustomers.Rows.Add(c.GetUserID(), c.GetUserName(),
                                          c.GetMembership(), c.GetTotalSpent());
                }
                dgvCustomers.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load customers:" + ex.Message);
            }
        }

        
        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            dgvHistory.Rows.Clear();
            if (dgvCustomers.SelectedRows.Count == 0)
                return;

            try
            {
                int userId = int.Parse(dgvCustomers.SelectedRows[0].Cells[0].Value.ToString());

                foreach (HistoryModel h in AppData.History.GetByUser(userId))
                {
                    
                    dgvHistory.Rows.Add(h.GetDate(), h.GetToyName(), h.GetPrice(),
                                        h.GetQuantity(), h.GetPrice() * h.GetQuantity());
                }
                dgvHistory.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load history:" + ex.Message);
            }
        }

        //  buttons

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string text = txtSearch.Text.Trim();
            if (text == "")
            {
                LoadToys();
                return;
            }

            try
            {
                List<ToyModel> found = new List<ToyModel>();
                foreach (ToyModel t in AppData.Toys.RefreshToys())
                {
                    if (t.GetToyName().Contains(text, StringComparison.OrdinalIgnoreCase))
                        found.Add(t);
                }

                if (found.Count == 0)
                    MessageBox.Show("No toys found.");

                ShowToys(found);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed:" + ex.Message);
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadToys();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtToyId.ReadOnly)
            {
                MessageBox.Show("A toy is selected. Click Clear first to add a new toy.");
                return;
            }

            string id = txtToyId.Text.Trim();
            if (id == "")
            {
                MessageBox.Show("Toy ID is required.");
                return;
            }

            string name, category, ageGroup;
            float price;
            int stock;
            if (!ReadToyFields(out name, out category, out ageGroup, out price, out stock))
                return;

            try
            {
                foreach (ToyModel t in AppData.Toys.RefreshToys())
                {
                    if (t.GetToyID() == id)
                    {
                        MessageBox.Show("This Toy ID already exists.");
                        return;
                    }
                }
                if (AppData.Toys.FindToy(name) != null)
                {
                    MessageBox.Show("A toy with this name already exists.");
                    return;
                }

                ToyModel toy = new ToyModel(id, name, category, ageGroup, price, stock);
                if (AppData.Toys.AddToy(toy))
                {
                    MessageBox.Show("Product added successfully!");
                    LoadToys();
                }
                else
                {
                    MessageBox.Show("Could not add the toy.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add failed: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            ToyModel toy = GetSelectedToy();
            if (toy == null)
                return;

            string name, category, ageGroup;
            float price;
            int stock;
            if (!ReadToyFields(out name, out category, out ageGroup, out price, out stock))
                return;

            try
            {
                ToyModel other = AppData.Toys.FindToy(name);
                if (other != null && other.GetToyID() != toy.GetToyID())
                {
                    MessageBox.Show("Another toy already uses this name.");
                    return;
                }

                if (AppData.Toys.UpdateToy(toy, name, category, ageGroup, price, stock))
                    MessageBox.Show("Updated successfully!");
                else
                    MessageBox.Show("Failed to update toy in database.");

                LoadToys();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message);
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            ToyModel toy = GetSelectedToy();
            if (toy == null)
                return;

            DialogResult answer = MessageBox.Show(
                "Delete \"" + toy.GetToyName() + "\"?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes)
                return;

            try
            {
                if (AppData.Toys.RemoveToy(toy))
                    MessageBox.Show("Toy removed successfully!");
                else
                    MessageBox.Show("Could not remove toy from database.");

                LoadToys();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvToys.ClearSelection();
            ClearFields();
        }

        private void btnRestock_Click(object sender, EventArgs e)
        {
            ToyModel toy = GetSelectedToy();
            if (toy == null)
                return;

            int qty;
            if (!int.TryParse(txtRestockQty.Text, out qty) || qty <= 0)
            {
                MessageBox.Show("Restock quantity must be a whole number greater than 0.");
                return;
            }

            try
            {
                if (AppData.Toys.RestockToy(toy, qty))
                    MessageBox.Show("Stock updated! New stock: " + toy.GetStock());
                else
                    MessageBox.Show("Failed to update stock.");

                LoadToys();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Restock failed:" + ex.Message);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSalesAll_Click(object sender, EventArgs e)
        {
            LoadSales(false);
        }

        private void btnSortRevenue_Click(object sender, EventArgs e)
        {
            LoadSales(true);
        }

        private void btnCustomersRefresh_Click(object sender, EventArgs e)
        {
            LoadCustomers();
        }
    }
}
