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
    public partial class frmStore : Form
    {
        public frmStore()
        {
            InitializeComponent();
            this.Load += frmStore_Load;
            dgvStore.SelectionChanged += dgvStore_SelectionChanged;
        }


        private void frmStore_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + AppData.CurrentCustomer.GetUserName();
            UpdateHeader();
            SetupGrids();
            LoadToys();
            LoadCategories();
            RefreshCart();
        }



        // ---------- Setup ----------

        private void SetupGrids()
        {
            dgvStore.Columns.Clear();
            dgvStore.Columns.Add("colName", "Name");
            dgvStore.Columns.Add("colCategory", "Category");
            dgvStore.Columns.Add("colAge", "Age Group");
            dgvStore.Columns.Add("colPrice", "Price");
            dgvStore.Columns.Add("colStock", "Stock");

            dgvCart.Columns.Clear();
            dgvCart.Columns.Add("colCartName", "Toy Name");
            dgvCart.Columns.Add("colCartPrice", "Price");
            dgvCart.Columns.Add("colCartQty", "Quantity");
            dgvCart.Columns.Add("colCartSub", "Subtotal");
        }

        // Membership line under the welcome text
        private void UpdateHeader()
        {
            CustomerModel c = AppData.CurrentCustomer;
            lblMembership.Text = "Membership: " + c.GetMembership() +
                                 "   |   Total Spent: " + c.GetTotalSpent().ToString("F2");
        }

        private void LoadCategories()
        {
            cboCategory.Items.Clear();
            cboCategory.Items.Add("All");

            foreach (ToyModel t in AppData.Toys.GetAllToys())
            {
                if (!cboCategory.Items.Contains(t.GetCategory()))
                    cboCategory.Items.Add(t.GetCategory());
            }
            cboCategory.SelectedIndex = 0;
        }

        // ---------- Toys grid ----------

        private void LoadToys()
        {
            try
            {
                ShowToys(AppData.Toys.RefreshToys());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load toys:\n" + ex.Message);
            }
        }

        private void ShowToys(List<ToyModel> list)
        {
            dgvStore.Rows.Clear();
            foreach (ToyModel t in list)
            {
                dgvStore.Rows.Add(t.GetToyName(), t.GetCategory(), t.GetAgeGroup(),
                                  t.GetPrice(), t.GetStock());
            }
            dgvStore.ClearSelection();
            ClearSelectedToy();
        }

        // Show the clicked toy on the right side
        private void dgvStore_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStore.SelectedRows.Count == 0)
                return;

            DataGridViewRow row = dgvStore.SelectedRows[0];
            lblSelToy.Text = row.Cells[0].Value.ToString();
            lblSelPrice.Text = row.Cells[3].Value.ToString();
            lblSelStock.Text = row.Cells[4].Value.ToString();
            txtQuantity.Text = "1";
        }

        private void ClearSelectedToy()
        {
            lblSelToy.Text = "-";
            lblSelPrice.Text = "-";
            lblSelStock.Text = "-";
            txtQuantity.Text = "1";
        }

        private void RefreshCart()
        {
            dgvCart.Rows.Clear();
            foreach (CartModel item in AppData.Cart.GetCartItems())
            {
                float price = item.t.GetPrice();
                int qty = item.GetQuantity();
                dgvCart.Rows.Add(item.t.GetToyName(), price, qty, price * qty);
            }
            dgvCart.ClearSelection();

            float subtotal, discount, tax;
            float grand = AppData.Cart.CalculateGrandTotal(
                AppData.CurrentCustomer, out subtotal, out discount, out tax);

            lblSubtotal.Text = subtotal.ToString("F2");
            lblDiscount.Text = discount.ToString("F2");
            lblTax.Text = tax.ToString("F2");
            lblGrandTotal.Text = grand.ToString("F2");
        }


        // buttons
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
                MessageBox.Show("Search failed: " + ex.Message);
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cboCategory.SelectedIndex = 0;
            LoadToys();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (cboCategory.SelectedItem == null)
                return;

            string category = cboCategory.SelectedItem.ToString();
            if (category == "All")
            {
                LoadToys();
                return;
            }

            try
            {
                ShowToys(AppData.Toys.FilterByCategory(category));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Filter failed: " + ex.Message);
            }
        }

        private void btnSortPrice_Click(object sender, EventArgs e)
        {
            try
            {
                AppData.Toys.RefreshToys();
                ShowToys(AppData.Toys.SortByPrice());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sort failed: " + ex.Message);
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvStore.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a toy from the list first.");
                return;
            }

            int qty;
            if (!int.TryParse(txtQuantity.Text, out qty) || qty <= 0)
            {
                MessageBox.Show("Quantity must be a whole number greater than 0.");
                return;
            }

            try
            {
                string name = dgvStore.SelectedRows[0].Cells[0].Value.ToString();
                ToyModel toy = AppData.Toys.FindToy(name);

                // CartService checks stock and returns a message
                string result = AppData.Cart.AddToCart(toy, qty);
                MessageBox.Show(result);

                RefreshCart();
                txtQuantity.Text = "1";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add to cart: " + ex.Message);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            AppData.Cart.ClearCart();
            AppData.CurrentCustomer = null;
            this.Close();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item in the bill first.");
                return;
            }

            int index = dgvCart.SelectedRows[0].Index;

            if (AppData.Cart.RemoveItemAt(index))
                RefreshCart();
            else
                MessageBox.Show("Could not remove the item.");
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (AppData.Cart.GetCartItems().Count == 0)
            {
                MessageBox.Show("Your cart is empty. Nothing to checkout.");
                return;
            }

            try
            {
                float subtotal, discount, tax;
                float grand = AppData.Cart.CalculateGrandTotal(
                    AppData.CurrentCustomer, out subtotal, out discount, out tax);

                string summary =
                    "Subtotal: " + subtotal.ToString("F2") + "\n" +
                    "Membership Discount: " + discount.ToString("F2") + "\n" +
                    "Tax (5%): " + tax.ToString("F2") + "\n" +
                    "Grand Total: " + grand.ToString("F2") + "\n\n" +
                    "Confirm purchase?";

                DialogResult answer = MessageBox.Show(summary, "Confirm Purchase",
                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (answer != DialogResult.Yes)
                {
                    MessageBox.Show("Checkout cancelled.");
                    return;
                }

                // Same date format your console version asked for (YYYY-MM-DD)
                string today = DateTime.Now.ToString("yyyy-MM-dd");

                string message;
                bool success = AppData.Cart.Checkout(AppData.CurrentCustomer, today, out message);

                MessageBox.Show(message,
                                success ? "Success" : "Checkout failed",
                                MessageBoxButtons.OK,
                                success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

                // Redraw everything: stock changed, cart is empty, membership may be new
                RefreshCart();
                LoadToys();
                UpdateHeader();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Checkout failed: " + ex.Message);
            }
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            try
            {
                List<HistoryModel> list =
                    AppData.History.GetByUser(AppData.CurrentCustomer.GetUserID());

                if (list.Count == 0)
                {
                    MessageBox.Show("You have no purchase history yet.", "Purchase History");
                    return;
                }

                string text = "";
                int shown = 0;
                foreach (HistoryModel h in list)
                {
                    if (shown == 15)
                    {
                        text += "... and " + (list.Count - 15) + " more";
                        break;
                    }
                    text += h.GetDate().ToString() + "   " + h.GetToyName() +
                            "   x" + h.GetQuantity() +
                            "   $ " + h.GetPrice() +
                            "   = " + (h.GetPrice() * h.GetQuantity()) + "\n";
                    shown++;
                }

                MessageBox.Show(text, "My Purchase History");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load history: " + ex.Message);
            }
        }
    }
}
