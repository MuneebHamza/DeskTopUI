namespace ToyShopApplication
{
    partial class WelcomeForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            btnAdmin = new Button();
            btnCustomer = new Button();
            btnExit = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.SteelBlue;
            lblTitle.Location = new Point(50, 40);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(400, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Toy Shop Management System";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.ForeColor = Color.DimGray;
            lblSubtitle.Location = new Point(50, 90);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(400, 25);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Please choose how to continue\t";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAdmin
            // 
            btnAdmin.BackColor = Color.SteelBlue;
            btnAdmin.FlatStyle = FlatStyle.Flat;
            btnAdmin.ForeColor = Color.White;
            btnAdmin.Location = new Point(150, 140);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(200, 40);
            btnAdmin.TabIndex = 2;
            btnAdmin.Text = "Admin Login";
            btnAdmin.UseVisualStyleBackColor = false;
            btnAdmin.Click += btnAdmin_Click;
            // 
            // btnCustomer
            // 
            btnCustomer.BackColor = Color.SteelBlue;
            btnCustomer.FlatStyle = FlatStyle.Flat;
            btnCustomer.ForeColor = Color.White;
            btnCustomer.Location = new Point(150, 195);
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Size = new Size(200, 40);
            btnCustomer.TabIndex = 3;
            btnCustomer.Text = "Customer Login";
            btnCustomer.UseVisualStyleBackColor = false;
            btnCustomer.Click += btnCustomer_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.White;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.ForeColor = Color.Black;
            btnExit.Location = new Point(150, 250);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(200, 40);
            btnExit.TabIndex = 4;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SteelBlue;
            label1.Location = new Point(50, 9);
            label1.Name = "label1";
            label1.Size = new Size(400, 40);
            label1.TabIndex = 5;
            label1.Text = "Welcome to";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmWelcome
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(484, 291);
            Controls.Add(label1);
            Controls.Add(btnExit);
            Controls.Add(btnCustomer);
            Controls.Add(btnAdmin);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmWelcome";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Toy Shop Management System";
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnAdmin;
        private Button btnCustomer;
        private Button btnExit;
        private Label label1;
    }
}
