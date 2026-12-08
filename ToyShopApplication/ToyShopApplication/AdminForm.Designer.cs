namespace ToyShopApplication
{
    partial class frmAdmin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabMain = new TabControl();
            tabToys = new TabPage();
            dgvToys = new DataGridView();
            gbDetails = new GroupBox();
            btnRestock = new Button();
            txtRestockQty = new TextBox();
            lblRestock = new Label();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            txtStock = new TextBox();
            lblStock = new Label();
            txtPrice = new TextBox();
            lblPrice = new Label();
            txtAgeGroup = new TextBox();
            lblAgeGroup = new Label();
            txtCategory = new TextBox();
            lblCategory = new Label();
            txtToyName = new TextBox();
            lblToyName = new Label();
            btnAdd = new Button();
            txtToyId = new TextBox();
            lblToyId = new Label();
            btnShowAll = new Button();
            btnSearch = new Button();
            txtSearch = new TextBox();
            lblSearch = new Label();
            tabSales = new TabPage();
            btnSalesAll = new Button();
            lblRevenueCaption = new Label();
            tabCustomers = new TabPage();
            btnLogout = new Button();
            lblTotalRevenue = new Label();
            btnSortRevenue = new Button();
            dgvSales = new DataGridView();
            lblCustomers = new Label();
            btnCustomersRefresh = new Button();
            dgvCustomers = new DataGridView();
            lblHistory = new Label();
            dgvHistory = new DataGridView();
            tabMain.SuspendLayout();
            tabToys.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvToys).BeginInit();
            gbDetails.SuspendLayout();
            tabSales.SuspendLayout();
            tabCustomers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            SuspendLayout();
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabToys);
            tabMain.Controls.Add(tabSales);
            tabMain.Controls.Add(tabCustomers);
            tabMain.Location = new Point(10, 10);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(880, 555);
            tabMain.TabIndex = 0;
            // 
            // tabToys
            // 
            tabToys.Controls.Add(dgvToys);
            tabToys.Controls.Add(gbDetails);
            tabToys.Controls.Add(btnShowAll);
            tabToys.Controls.Add(btnSearch);
            tabToys.Controls.Add(txtSearch);
            tabToys.Controls.Add(lblSearch);
            tabToys.Location = new Point(4, 26);
            tabToys.Name = "tabToys";
            tabToys.Padding = new Padding(3);
            tabToys.Size = new Size(872, 525);
            tabToys.TabIndex = 0;
            tabToys.Text = "Toys";
            tabToys.UseVisualStyleBackColor = true;
            // 
            // dgvToys
            // 
            dgvToys.AllowUserToAddRows = false;
            dgvToys.AllowUserToDeleteRows = false;
            dgvToys.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvToys.BackgroundColor = Color.White;
            dgvToys.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvToys.Location = new Point(15, 55);
            dgvToys.MultiSelect = false;
            dgvToys.Name = "dgvToys";
            dgvToys.ReadOnly = true;
            dgvToys.RowHeadersVisible = false;
            dgvToys.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvToys.Size = new Size(840, 230);
            dgvToys.TabIndex = 5;
            // 
            // gbDetails
            // 
            gbDetails.Controls.Add(btnRestock);
            gbDetails.Controls.Add(txtRestockQty);
            gbDetails.Controls.Add(lblRestock);
            gbDetails.Controls.Add(btnClear);
            gbDetails.Controls.Add(btnDelete);
            gbDetails.Controls.Add(btnUpdate);
            gbDetails.Controls.Add(txtStock);
            gbDetails.Controls.Add(lblStock);
            gbDetails.Controls.Add(txtPrice);
            gbDetails.Controls.Add(lblPrice);
            gbDetails.Controls.Add(txtAgeGroup);
            gbDetails.Controls.Add(lblAgeGroup);
            gbDetails.Controls.Add(txtCategory);
            gbDetails.Controls.Add(lblCategory);
            gbDetails.Controls.Add(txtToyName);
            gbDetails.Controls.Add(lblToyName);
            gbDetails.Controls.Add(btnAdd);
            gbDetails.Controls.Add(txtToyId);
            gbDetails.Controls.Add(lblToyId);
            gbDetails.Location = new Point(15, 295);
            gbDetails.Name = "gbDetails";
            gbDetails.Size = new Size(840, 215);
            gbDetails.TabIndex = 4;
            gbDetails.TabStop = false;
            gbDetails.Text = "Toy Details\t";
            // 
            // btnRestock
            // 
            btnRestock.BackColor = Color.SteelBlue;
            btnRestock.FlatStyle = FlatStyle.Flat;
            btnRestock.ForeColor = Color.White;
            btnRestock.Location = new Point(620, 100);
            btnRestock.Name = "btnRestock";
            btnRestock.Size = new Size(150, 35);
            btnRestock.TabIndex = 18;
            btnRestock.Text = "Restock Selected";
            btnRestock.UseVisualStyleBackColor = false;
            btnRestock.Click += btnRestock_Click;
            // 
            // txtRestockQty
            // 
            txtRestockQty.Location = new Point(620, 60);
            txtRestockQty.Name = "txtRestockQty";
            txtRestockQty.Size = new Size(150, 25);
            txtRestockQty.TabIndex = 17;
            // 
            // lblRestock
            // 
            lblRestock.Location = new Point(620, 33);
            lblRestock.Name = "lblRestock";
            lblRestock.Size = new Size(150, 25);
            lblRestock.TabIndex = 16;
            lblRestock.Text = "Restock quantity:";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.White;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.Black;
            btnClear.Location = new Point(345, 165);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 35);
            btnClear.TabIndex = 15;
            btnClear.Text = "Clear\t";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.IndianRed;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(235, 165);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 35);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.SteelBlue;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(125, 165);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 35);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // txtStock
            // 
            txtStock.Location = new Point(375, 120);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(200, 25);
            txtStock.TabIndex = 12;
            // 
            // lblStock
            // 
            lblStock.Location = new Point(290, 123);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(80, 25);
            lblStock.TabIndex = 11;
            lblStock.Text = "Stock:";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(100, 120);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(160, 25);
            txtPrice.TabIndex = 10;
            // 
            // lblPrice
            // 
            lblPrice.Location = new Point(15, 123);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(80, 25);
            lblPrice.TabIndex = 9;
            lblPrice.Text = "Price:";
            // 
            // txtAgeGroup
            // 
            txtAgeGroup.Location = new Point(375, 75);
            txtAgeGroup.Name = "txtAgeGroup";
            txtAgeGroup.Size = new Size(200, 25);
            txtAgeGroup.TabIndex = 8;
            // 
            // lblAgeGroup
            // 
            lblAgeGroup.Location = new Point(290, 78);
            lblAgeGroup.Name = "lblAgeGroup";
            lblAgeGroup.Size = new Size(80, 25);
            lblAgeGroup.TabIndex = 7;
            lblAgeGroup.Text = "Age Group:";
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(100, 75);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(160, 25);
            txtCategory.TabIndex = 6;
            // 
            // lblCategory
            // 
            lblCategory.Location = new Point(15, 78);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(80, 25);
            lblCategory.TabIndex = 5;
            lblCategory.Text = "Category:";
            // 
            // txtToyName
            // 
            txtToyName.Location = new Point(375, 30);
            txtToyName.Name = "txtToyName";
            txtToyName.Size = new Size(200, 25);
            txtToyName.TabIndex = 4;
            // 
            // lblToyName
            // 
            lblToyName.Location = new Point(290, 33);
            lblToyName.Name = "lblToyName";
            lblToyName.Size = new Size(80, 25);
            lblToyName.TabIndex = 3;
            lblToyName.Text = "Name:";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.SteelBlue;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(15, 165);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 35);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add Toy";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtToyId
            // 
            txtToyId.Location = new Point(100, 30);
            txtToyId.Name = "txtToyId";
            txtToyId.Size = new Size(160, 25);
            txtToyId.TabIndex = 1;
            // 
            // lblToyId
            // 
            lblToyId.Location = new Point(15, 33);
            lblToyId.Name = "lblToyId";
            lblToyId.Size = new Size(80, 25);
            lblToyId.TabIndex = 0;
            lblToyId.Text = "Toy ID:";
            // 
            // btnShowAll
            // 
            btnShowAll.BackColor = Color.White;
            btnShowAll.FlatStyle = FlatStyle.Flat;
            btnShowAll.Location = new Point(440, 12);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(90, 32);
            btnShowAll.TabIndex = 3;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = false;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.SteelBlue;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(350, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 32);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(140, 14);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 25);
            txtSearch.TabIndex = 1;
            // 
            // lblSearch
            // 
            lblSearch.Location = new Point(15, 17);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(120, 25);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search by name:";
            lblSearch.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabSales
            // 
            tabSales.Controls.Add(dgvSales);
            tabSales.Controls.Add(btnSortRevenue);
            tabSales.Controls.Add(lblTotalRevenue);
            tabSales.Controls.Add(btnSalesAll);
            tabSales.Controls.Add(lblRevenueCaption);
            tabSales.Location = new Point(4, 26);
            tabSales.Name = "tabSales";
            tabSales.Padding = new Padding(3);
            tabSales.Size = new Size(872, 525);
            tabSales.TabIndex = 1;
            tabSales.Text = "Sales";
            tabSales.UseVisualStyleBackColor = true;
            // 
            // btnSalesAll
            // 
            btnSalesAll.BackColor = Color.White;
            btnSalesAll.FlatStyle = FlatStyle.Flat;
            btnSalesAll.Location = new Point(520, 12);
            btnSalesAll.Name = "btnSalesAll";
            btnSalesAll.Size = new Size(150, 32);
            btnSalesAll.TabIndex = 1;
            btnSalesAll.Text = "Show All Sales";
            btnSalesAll.UseVisualStyleBackColor = false;
            btnSalesAll.Click += btnSalesAll_Click;
            // 
            // lblRevenueCaption
            // 
            lblRevenueCaption.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRevenueCaption.Location = new Point(15, 17);
            lblRevenueCaption.Name = "lblRevenueCaption";
            lblRevenueCaption.Size = new Size(130, 28);
            lblRevenueCaption.TabIndex = 0;
            lblRevenueCaption.Text = "Total Revenue:\t";
            lblRevenueCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabCustomers
            // 
            tabCustomers.Controls.Add(dgvHistory);
            tabCustomers.Controls.Add(lblHistory);
            tabCustomers.Controls.Add(dgvCustomers);
            tabCustomers.Controls.Add(btnCustomersRefresh);
            tabCustomers.Controls.Add(lblCustomers);
            tabCustomers.Location = new Point(4, 26);
            tabCustomers.Name = "tabCustomers";
            tabCustomers.Size = new Size(872, 525);
            tabCustomers.TabIndex = 2;
            tabCustomers.Text = "Customers";
            tabCustomers.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Location = new Point(770, 573);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(120, 35);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblTotalRevenue
            // 
            lblTotalRevenue.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalRevenue.ForeColor = Color.SteelBlue;
            lblTotalRevenue.Location = new Point(150, 17);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(130, 28);
            lblTotalRevenue.TabIndex = 2;
            lblTotalRevenue.Text = "0";
            lblTotalRevenue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnSortRevenue
            // 
            btnSortRevenue.BackColor = Color.SteelBlue;
            btnSortRevenue.FlatStyle = FlatStyle.Flat;
            btnSortRevenue.ForeColor = Color.White;
            btnSortRevenue.Location = new Point(680, 12);
            btnSortRevenue.Name = "btnSortRevenue";
            btnSortRevenue.Size = new Size(170, 32);
            btnSortRevenue.TabIndex = 3;
            btnSortRevenue.Text = "Sort by Revenue";
            btnSortRevenue.UseVisualStyleBackColor = false;
            btnSortRevenue.Click += btnSortRevenue_Click;
            // 
            // dgvSales
            // 
            dgvSales.AllowUserToAddRows = false;
            dgvSales.AllowUserToDeleteRows = false;
            dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSales.BackgroundColor = Color.White;
            dgvSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSales.Location = new Point(15, 55);
            dgvSales.MultiSelect = false;
            dgvSales.Name = "dgvSales";
            dgvSales.ReadOnly = true;
            dgvSales.RowHeadersVisible = false;
            dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSales.Size = new Size(840, 455);
            dgvSales.TabIndex = 4;
            // 
            // lblCustomers
            // 
            lblCustomers.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCustomers.Location = new Point(15, 12);
            lblCustomers.Name = "lblCustomers";
            lblCustomers.Size = new Size(200, 25);
            lblCustomers.TabIndex = 0;
            lblCustomers.Text = "All Customers:";
            // 
            // btnCustomersRefresh
            // 
            btnCustomersRefresh.BackColor = Color.White;
            btnCustomersRefresh.FlatStyle = FlatStyle.Flat;
            btnCustomersRefresh.Location = new Point(755, 8);
            btnCustomersRefresh.Name = "btnCustomersRefresh";
            btnCustomersRefresh.Size = new Size(100, 30);
            btnCustomersRefresh.TabIndex = 1;
            btnCustomersRefresh.Text = "Refresh";
            btnCustomersRefresh.UseVisualStyleBackColor = false;
            btnCustomersRefresh.Click += btnCustomersRefresh_Click;
            // 
            // dgvCustomers
            // 
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(15, 42);
            dgvCustomers.MultiSelect = false;
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(840, 170);
            dgvCustomers.TabIndex = 2;
            // 
            // lblHistory
            // 
            lblHistory.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHistory.Location = new Point(15, 225);
            lblHistory.Name = "lblHistory";
            lblHistory.Size = new Size(450, 25);
            lblHistory.TabIndex = 3;
            lblHistory.Text = "Purchase history of selected customer:";
            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.BackgroundColor = Color.White;
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistory.Location = new Point(15, 255);
            dgvHistory.MultiSelect = false;
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.Size = new Size(840, 250);
            dgvHistory.TabIndex = 4;
            // 
            // frmAdmin
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(899, 611);
            Controls.Add(btnLogout);
            Controls.Add(tabMain);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmAdmin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Panel";
            tabMain.ResumeLayout(false);
            tabToys.ResumeLayout(false);
            tabToys.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvToys).EndInit();
            gbDetails.ResumeLayout(false);
            gbDetails.PerformLayout();
            tabSales.ResumeLayout(false);
            tabCustomers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabToys;
        private TabPage tabSales;
        private TabPage tabCustomers;
        private Button btnLogout;
        private DataGridView dgvToys;
        private GroupBox gbDetails;
        private Button btnShowAll;
        private Button btnSearch;
        private TextBox txtSearch;
        private Label lblSearch;
        private Label lblToyId;
        private Button btnAdd;
        private TextBox txtToyId;
        private Label lblToyName;
        private TextBox txtToyName;
        private Label lblCategory;
        private TextBox txtCategory;
        private Label lblAgeGroup;
        private TextBox txtAgeGroup;
        private Label lblPrice;
        private TextBox txtPrice;
        private Label lblStock;
        private TextBox txtStock;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Label lblRestock;
        private TextBox txtRestockQty;
        private Button btnRestock;
        private Button btnSalesAll;
        private Label lblRevenueCaption;
        private Label lblTotalRevenue;
        private Button btnSortRevenue;
        private DataGridView dgvSales;
        private Label lblCustomers;
        private Button btnCustomersRefresh;
        private DataGridView dgvCustomers;
        private Label lblHistory;
        private DataGridView dgvHistory;
    }
}