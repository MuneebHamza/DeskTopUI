namespace ToyShopApplication
{
    partial class frmStore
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
            lblWelcome = new Label();
            lblMembership = new Label();
            lblAllToys = new Label();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnShowAll = new Button();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            btnFilter = new Button();
            btnSortPrice = new Button();
            dgvStore = new DataGridView();
            lblAddToCart = new Label();
            lblToyCap = new Label();
            lblSelToy = new Label();
            lblPriceCap = new Label();
            lblSelPrice = new Label();
            lblStockCap = new Label();
            lblSelStock = new Label();
            lblQtyCap = new Label();
            txtQuantity = new TextBox();
            btnAddToCart = new Button();
            lblBill = new Label();
            dgvCart = new DataGridView();
            btnRemove = new Button();
            lblSubtotalCap = new Label();
            lblSubtotal = new Label();
            lblDiscountCap = new Label();
            lblDiscount = new Label();
            lblTaxCap = new Label();
            lblTax = new Label();
            label1lblGrandCap = new Label();
            lblGrandTotal = new Label();
            btnCheckout = new Button();
            btnHistory = new Button();
            btnLogout = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStore).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.SteelBlue;
            lblWelcome.Location = new Point(20, 10);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(600, 30);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome:";
            // 
            // lblMembership
            // 
            lblMembership.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMembership.ForeColor = Color.DimGray;
            lblMembership.Location = new Point(20, 42);
            lblMembership.Name = "lblMembership";
            lblMembership.Size = new Size(600, 25);
            lblMembership.TabIndex = 1;
            lblMembership.Text = "Membership:\t";
            // 
            // lblAllToys
            // 
            lblAllToys.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAllToys.Location = new Point(20, 75);
            lblAllToys.Name = "lblAllToys";
            lblAllToys.Size = new Size(200, 28);
            lblAllToys.TabIndex = 2;
            lblAllToys.Text = "All Toys";
            // 
            // lblSearch
            // 
            lblSearch.Location = new Point(20, 112);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(95, 25);
            lblSearch.TabIndex = 3;
            lblSearch.Text = "Search name:";
            lblSearch.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(120, 108);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(170, 25);
            txtSearch.TabIndex = 4;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.SteelBlue;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(298, 106);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 30);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.BackColor = Color.White;
            btnShowAll.FlatStyle = FlatStyle.Flat;
            btnShowAll.Location = new Point(384, 106);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(90, 30);
            btnShowAll.TabIndex = 6;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = false;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // lblCategory
            // 
            lblCategory.Location = new Point(20, 150);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(95, 25);
            lblCategory.TabIndex = 7;
            lblCategory.Text = "Category:";
            lblCategory.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboCategory
            // 
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(120, 146);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(170, 25);
            cboCategory.TabIndex = 8;
            // 
            // btnFilter
            // 
            btnFilter.BackColor = Color.SteelBlue;
            btnFilter.FlatStyle = FlatStyle.Flat;
            btnFilter.ForeColor = Color.White;
            btnFilter.Location = new Point(298, 144);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(80, 30);
            btnFilter.TabIndex = 9;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = false;
            btnFilter.Click += btnFilter_Click;
            // 
            // btnSortPrice
            // 
            btnSortPrice.BackColor = Color.White;
            btnSortPrice.FlatStyle = FlatStyle.Flat;
            btnSortPrice.Location = new Point(384, 144);
            btnSortPrice.Name = "btnSortPrice";
            btnSortPrice.Size = new Size(90, 30);
            btnSortPrice.TabIndex = 10;
            btnSortPrice.Text = "By Price";
            btnSortPrice.UseVisualStyleBackColor = false;
            btnSortPrice.Click += btnSortPrice_Click;
            // 
            // dgvStore
            // 
            dgvStore.AllowUserToAddRows = false;
            dgvStore.AllowUserToDeleteRows = false;
            dgvStore.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStore.BackgroundColor = Color.White;
            dgvStore.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStore.Location = new Point(20, 185);
            dgvStore.MultiSelect = false;
            dgvStore.Name = "dgvStore";
            dgvStore.ReadOnly = true;
            dgvStore.RowHeadersVisible = false;
            dgvStore.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStore.Size = new Size(470, 430);
            dgvStore.TabIndex = 11;
            // 
            // lblAddToCart
            // 
            lblAddToCart.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAddToCart.Location = new Point(520, 75);
            lblAddToCart.Name = "lblAddToCart";
            lblAddToCart.Size = new Size(200, 28);
            lblAddToCart.TabIndex = 12;
            lblAddToCart.Text = "Add to Cart:";
            // 
            // lblToyCap
            // 
            lblToyCap.Location = new Point(520, 115);
            lblToyCap.Name = "lblToyCap";
            lblToyCap.Size = new Size(80, 25);
            lblToyCap.TabIndex = 13;
            lblToyCap.Text = "Toy:";
            // 
            // lblSelToy
            // 
            lblSelToy.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSelToy.Location = new Point(610, 115);
            lblSelToy.Name = "lblSelToy";
            lblSelToy.Size = new Size(360, 25);
            lblSelToy.TabIndex = 14;
            lblSelToy.Text = "-";
            // 
            // lblPriceCap
            // 
            lblPriceCap.Location = new Point(520, 145);
            lblPriceCap.Name = "lblPriceCap";
            lblPriceCap.Size = new Size(80, 25);
            lblPriceCap.TabIndex = 15;
            lblPriceCap.Text = "Price:";
            // 
            // lblSelPrice
            // 
            lblSelPrice.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSelPrice.Location = new Point(610, 145);
            lblSelPrice.Name = "lblSelPrice";
            lblSelPrice.Size = new Size(360, 25);
            lblSelPrice.TabIndex = 16;
            lblSelPrice.Text = "-";
            // 
            // lblStockCap
            // 
            lblStockCap.Location = new Point(520, 175);
            lblStockCap.Name = "lblStockCap";
            lblStockCap.Size = new Size(80, 25);
            lblStockCap.TabIndex = 17;
            lblStockCap.Text = "In stock:";
            // 
            // lblSelStock
            // 
            lblSelStock.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSelStock.Location = new Point(610, 175);
            lblSelStock.Name = "lblSelStock";
            lblSelStock.Size = new Size(360, 25);
            lblSelStock.TabIndex = 18;
            lblSelStock.Text = "-";
            // 
            // lblQtyCap
            // 
            lblQtyCap.Location = new Point(520, 210);
            lblQtyCap.Name = "lblQtyCap";
            lblQtyCap.Size = new Size(80, 25);
            lblQtyCap.TabIndex = 19;
            lblQtyCap.Text = "Quantity:";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(610, 206);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(100, 25);
            txtQuantity.TabIndex = 20;
            txtQuantity.Text = "1";
            // 
            // btnAddToCart
            // 
            btnAddToCart.BackColor = Color.SteelBlue;
            btnAddToCart.FlatStyle = FlatStyle.Flat;
            btnAddToCart.ForeColor = Color.White;
            btnAddToCart.Location = new Point(725, 204);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(140, 34);
            btnAddToCart.TabIndex = 21;
            btnAddToCart.Text = "Add to Cart";
            btnAddToCart.UseVisualStyleBackColor = false;
            btnAddToCart.Click += btnAddToCart_Click;
            // 
            // lblBill
            // 
            lblBill.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBill.Location = new Point(520, 255);
            lblBill.Name = "lblBill";
            lblBill.Size = new Size(200, 28);
            lblBill.TabIndex = 22;
            lblBill.Text = "Current Bill:";
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Location = new Point(520, 290);
            dgvCart.MultiSelect = false;
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(460, 180);
            dgvCart.TabIndex = 23;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.White;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Location = new Point(520, 478);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(150, 30);
            btnRemove.TabIndex = 24;
            btnRemove.Text = "Remove Selected";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // lblSubtotalCap
            // 
            lblSubtotalCap.Location = new Point(720, 480);
            lblSubtotalCap.Name = "lblSubtotalCap";
            lblSubtotalCap.Size = new Size(150, 25);
            lblSubtotalCap.TabIndex = 25;
            lblSubtotalCap.Text = "Subtotal:";
            lblSubtotalCap.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSubtotal
            // 
            lblSubtotal.Location = new Point(875, 480);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(105, 25);
            lblSubtotal.TabIndex = 26;
            lblSubtotal.Text = "0.00";
            lblSubtotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDiscountCap
            // 
            lblDiscountCap.Location = new Point(720, 508);
            lblDiscountCap.Name = "lblDiscountCap";
            lblDiscountCap.Size = new Size(150, 25);
            lblDiscountCap.TabIndex = 27;
            lblDiscountCap.Text = "Membership Discount:";
            lblDiscountCap.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDiscount
            // 
            lblDiscount.Location = new Point(875, 508);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(105, 25);
            lblDiscount.TabIndex = 28;
            lblDiscount.Text = "0.00";
            lblDiscount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTaxCap
            // 
            lblTaxCap.Location = new Point(720, 536);
            lblTaxCap.Name = "lblTaxCap";
            lblTaxCap.Size = new Size(150, 25);
            lblTaxCap.TabIndex = 29;
            lblTaxCap.Text = "Tax (5%):";
            lblTaxCap.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTax
            // 
            lblTax.Location = new Point(875, 536);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(105, 25);
            lblTax.TabIndex = 30;
            lblTax.Text = "0.00";
            lblTax.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label1lblGrandCap
            // 
            label1lblGrandCap.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1lblGrandCap.Location = new Point(720, 566);
            label1lblGrandCap.Name = "label1lblGrandCap";
            label1lblGrandCap.Size = new Size(150, 28);
            label1lblGrandCap.TabIndex = 31;
            label1lblGrandCap.Text = "G. Total:";
            label1lblGrandCap.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblGrandTotal
            // 
            lblGrandTotal.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGrandTotal.ForeColor = Color.SteelBlue;
            lblGrandTotal.Location = new Point(875, 566);
            lblGrandTotal.Name = "lblGrandTotal";
            lblGrandTotal.Size = new Size(105, 28);
            lblGrandTotal.TabIndex = 32;
            lblGrandTotal.Text = "0.00";
            lblGrandTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCheckout
            // 
            btnCheckout.BackColor = Color.SeaGreen;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(520, 520);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(150, 40);
            btnCheckout.TabIndex = 33;
            btnCheckout.Text = "Checkout";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;
            // 
            // btnHistory
            // 
            btnHistory.BackColor = Color.White;
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Location = new Point(520, 572);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(150, 30);
            btnHistory.TabIndex = 34;
            btnHistory.Text = "My Purchase History";
            btnHistory.UseVisualStyleBackColor = false;
            btnHistory.Click += btnHistory_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Location = new Point(820, 619);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(150, 30);
            btnLogout.TabIndex = 35;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // frmStore
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(984, 661);
            Controls.Add(btnLogout);
            Controls.Add(btnHistory);
            Controls.Add(btnCheckout);
            Controls.Add(lblGrandTotal);
            Controls.Add(label1lblGrandCap);
            Controls.Add(lblTax);
            Controls.Add(lblTaxCap);
            Controls.Add(lblDiscount);
            Controls.Add(lblDiscountCap);
            Controls.Add(lblSubtotal);
            Controls.Add(lblSubtotalCap);
            Controls.Add(btnRemove);
            Controls.Add(dgvCart);
            Controls.Add(lblBill);
            Controls.Add(btnAddToCart);
            Controls.Add(txtQuantity);
            Controls.Add(lblQtyCap);
            Controls.Add(lblSelStock);
            Controls.Add(lblStockCap);
            Controls.Add(lblSelPrice);
            Controls.Add(lblPriceCap);
            Controls.Add(lblSelToy);
            Controls.Add(lblToyCap);
            Controls.Add(lblAddToCart);
            Controls.Add(dgvStore);
            Controls.Add(btnSortPrice);
            Controls.Add(btnFilter);
            Controls.Add(cboCategory);
            Controls.Add(lblCategory);
            Controls.Add(btnShowAll);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(lblAllToys);
            Controls.Add(lblMembership);
            Controls.Add(lblWelcome);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmStore";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Toy Store";
            ((System.ComponentModel.ISupportInitialize)dgvStore).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Label lblMembership;
        private Label lblAllToys;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnShowAll;
        private Label lblCategory;
        private ComboBox cboCategory;
        private Button btnFilter;
        private Button btnSortPrice;
        private DataGridView dgvStore;
        private Label lblAddToCart;
        private Label lblToyCap;
        private Label lblSelToy;
        private Label lblPriceCap;
        private Label lblSelPrice;
        private Label lblStockCap;
        private Label lblSelStock;
        private Label lblQtyCap;
        private TextBox txtQuantity;
        private Button btnAddToCart;
        private Label lblBill;
        private DataGridView dgvCart;
        private Button btnRemove;
        private Label lblSubtotalCap;
        private Label lblSubtotal;
        private Label lblDiscountCap;
        private Label lblDiscount;
        private Label lblTaxCap;
        private Label lblTax;
        private Label label1lblGrandCap;
        private Label lblGrandTotal;
        private Button btnCheckout;
        private Button btnHistory;
        private Button btnLogout;
    }
}