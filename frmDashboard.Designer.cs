namespace RX_Store
{
    partial class frmDashboard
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
            this.gunaControlBox2 = new Guna.UI.WinForms.GunaControlBox();
            this.btnExit = new Guna.UI.WinForms.GunaControlBox();
            this.gunaControlBox3 = new Guna.UI.WinForms.GunaControlBox();
            this.gunaPanel2 = new Guna.UI.WinForms.GunaPanel();
            this.gunaPanel1 = new Guna.UI.WinForms.GunaPanel();
            this.btnLogOut = new Guna.UI.WinForms.GunaButton();
            this.btnInvoiceDetail = new Guna.UI.WinForms.GunaButton();
            this.btnInvoice = new Guna.UI.WinForms.GunaButton();
            this.btnStock = new Guna.UI.WinForms.GunaButton();
            this.btnCustomer = new Guna.UI.WinForms.GunaButton();
            this.btnStaff = new Guna.UI.WinForms.GunaButton();
            this.btnProduct = new Guna.UI.WinForms.GunaButton();
            this.btnHome = new Guna.UI.WinForms.GunaButton();
            this.label1 = new System.Windows.Forms.Label();
            this.gunaPictureBox1 = new Guna.UI.WinForms.GunaPictureBox();
            this.CenterPanel = new Guna.UI.WinForms.GunaPanel();
            this.label12 = new System.Windows.Forms.Label();
            this.gunaPanel2.SuspendLayout();
            this.gunaPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gunaPictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // gunaControlBox2
            // 
            this.gunaControlBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.gunaControlBox2.AnimationHoverSpeed = 0.07F;
            this.gunaControlBox2.AnimationSpeed = 0.03F;
            this.gunaControlBox2.BackColor = System.Drawing.Color.DarkGray;
            this.gunaControlBox2.ControlBoxType = Guna.UI.WinForms.FormControlBoxType.MinimizeBox;
            this.gunaControlBox2.IconColor = System.Drawing.Color.Black;
            this.gunaControlBox2.IconSize = 15F;
            this.gunaControlBox2.Location = new System.Drawing.Point(1104, 3);
            this.gunaControlBox2.Name = "gunaControlBox2";
            this.gunaControlBox2.OnHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(58)))), ((int)(((byte)(183)))));
            this.gunaControlBox2.OnHoverIconColor = System.Drawing.Color.White;
            this.gunaControlBox2.OnPressedColor = System.Drawing.Color.Black;
            this.gunaControlBox2.Size = new System.Drawing.Size(45, 29);
            this.gunaControlBox2.TabIndex = 3;
            this.gunaControlBox2.Click += new System.EventHandler(this.gunaControlBox2_Click);
            // 
            // btnExit
            // 
            this.btnExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExit.AnimationHoverSpeed = 0.07F;
            this.btnExit.AnimationSpeed = 0.03F;
            this.btnExit.BackColor = System.Drawing.Color.Red;
            this.btnExit.CustomClick = true;
            this.btnExit.IconColor = System.Drawing.Color.Black;
            this.btnExit.IconSize = 15F;
            this.btnExit.Location = new System.Drawing.Point(1206, 3);
            this.btnExit.Name = "btnExit";
            this.btnExit.OnHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(58)))), ((int)(((byte)(183)))));
            this.btnExit.OnHoverIconColor = System.Drawing.Color.White;
            this.btnExit.OnPressedColor = System.Drawing.Color.Black;
            this.btnExit.Size = new System.Drawing.Size(45, 29);
            this.btnExit.TabIndex = 2;
            this.btnExit.Click += new System.EventHandler(this.gunaControlBox1_Click);
            // 
            // gunaControlBox3
            // 
            this.gunaControlBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.gunaControlBox3.AnimationHoverSpeed = 0.07F;
            this.gunaControlBox3.AnimationSpeed = 0.03F;
            this.gunaControlBox3.BackColor = System.Drawing.Color.DarkGray;
            this.gunaControlBox3.ControlBoxType = Guna.UI.WinForms.FormControlBoxType.MaximizeBox;
            this.gunaControlBox3.IconColor = System.Drawing.Color.Black;
            this.gunaControlBox3.IconSize = 15F;
            this.gunaControlBox3.Location = new System.Drawing.Point(1155, 3);
            this.gunaControlBox3.Name = "gunaControlBox3";
            this.gunaControlBox3.OnHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(58)))), ((int)(((byte)(183)))));
            this.gunaControlBox3.OnHoverIconColor = System.Drawing.Color.White;
            this.gunaControlBox3.OnPressedColor = System.Drawing.Color.Black;
            this.gunaControlBox3.Size = new System.Drawing.Size(45, 29);
            this.gunaControlBox3.TabIndex = 4;
            // 
            // gunaPanel2
            // 
            this.gunaPanel2.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.gunaPanel2.Controls.Add(this.label12);
            this.gunaPanel2.Controls.Add(this.gunaControlBox2);
            this.gunaPanel2.Controls.Add(this.btnExit);
            this.gunaPanel2.Controls.Add(this.gunaControlBox3);
            this.gunaPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.gunaPanel2.Location = new System.Drawing.Point(0, 0);
            this.gunaPanel2.Name = "gunaPanel2";
            this.gunaPanel2.Size = new System.Drawing.Size(1254, 51);
            this.gunaPanel2.TabIndex = 6;
            this.gunaPanel2.Paint += new System.Windows.Forms.PaintEventHandler(this.gunaPanel2_Paint);
            // 
            // gunaPanel1
            // 
            this.gunaPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.gunaPanel1.BackColor = System.Drawing.Color.Indigo;
            this.gunaPanel1.Controls.Add(this.btnLogOut);
            this.gunaPanel1.Controls.Add(this.btnInvoiceDetail);
            this.gunaPanel1.Controls.Add(this.btnInvoice);
            this.gunaPanel1.Controls.Add(this.btnStock);
            this.gunaPanel1.Controls.Add(this.btnCustomer);
            this.gunaPanel1.Controls.Add(this.btnStaff);
            this.gunaPanel1.Controls.Add(this.btnProduct);
            this.gunaPanel1.Controls.Add(this.btnHome);
            this.gunaPanel1.Controls.Add(this.label1);
            this.gunaPanel1.Controls.Add(this.gunaPictureBox1);
            this.gunaPanel1.Location = new System.Drawing.Point(0, 33);
            this.gunaPanel1.Name = "gunaPanel1";
            this.gunaPanel1.Size = new System.Drawing.Size(224, 800);
            this.gunaPanel1.TabIndex = 7;
            // 
            // btnLogOut
            // 
            this.btnLogOut.AnimationHoverSpeed = 0.07F;
            this.btnLogOut.AnimationSpeed = 0.03F;
            this.btnLogOut.BaseColor = System.Drawing.Color.Red;
            this.btnLogOut.BorderColor = System.Drawing.Color.Black;
            this.btnLogOut.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnLogOut.FocusedColor = System.Drawing.Color.Empty;
            this.btnLogOut.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogOut.ForeColor = System.Drawing.Color.White;
            this.btnLogOut.Image = null;
            this.btnLogOut.ImageSize = new System.Drawing.Size(20, 20);
            this.btnLogOut.Location = new System.Drawing.Point(58, 746);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.OnHoverBaseColor = System.Drawing.Color.DarkRed;
            this.btnLogOut.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnLogOut.OnHoverForeColor = System.Drawing.Color.White;
            this.btnLogOut.OnHoverImage = null;
            this.btnLogOut.OnPressedColor = System.Drawing.Color.Black;
            this.btnLogOut.Size = new System.Drawing.Size(107, 42);
            this.btnLogOut.TabIndex = 0;
            this.btnLogOut.Text = "Log Out";
            this.btnLogOut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnLogOut.Click += new System.EventHandler(this.gunaButton1_Click);
            // 
            // btnInvoiceDetail
            // 
            this.btnInvoiceDetail.AnimationHoverSpeed = 0.07F;
            this.btnInvoiceDetail.AnimationSpeed = 0.03F;
            this.btnInvoiceDetail.BaseColor = System.Drawing.Color.Indigo;
            this.btnInvoiceDetail.BorderColor = System.Drawing.Color.Black;
            this.btnInvoiceDetail.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnInvoiceDetail.FocusedColor = System.Drawing.Color.Empty;
            this.btnInvoiceDetail.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInvoiceDetail.ForeColor = System.Drawing.Color.White;
            this.btnInvoiceDetail.Image = global::RX_Store.Properties.Resources.invoice_detail;
            this.btnInvoiceDetail.ImageOffsetX = 10;
            this.btnInvoiceDetail.ImageSize = new System.Drawing.Size(35, 35);
            this.btnInvoiceDetail.Location = new System.Drawing.Point(12, 666);
            this.btnInvoiceDetail.Name = "btnInvoiceDetail";
            this.btnInvoiceDetail.OnHoverBaseColor = System.Drawing.Color.DarkViolet;
            this.btnInvoiceDetail.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnInvoiceDetail.OnHoverForeColor = System.Drawing.Color.Black;
            this.btnInvoiceDetail.OnHoverImage = null;
            this.btnInvoiceDetail.OnPressedColor = System.Drawing.Color.Black;
            this.btnInvoiceDetail.Size = new System.Drawing.Size(257, 47);
            this.btnInvoiceDetail.TabIndex = 6;
            this.btnInvoiceDetail.Text = "INVOICE DETAIL";
            this.btnInvoiceDetail.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnInvoiceDetail.TextOffsetX = 10;
            this.btnInvoiceDetail.Click += new System.EventHandler(this.btnInvoiceDetail_Click);
            // 
            // btnInvoice
            // 
            this.btnInvoice.AnimationHoverSpeed = 0.07F;
            this.btnInvoice.AnimationSpeed = 0.03F;
            this.btnInvoice.BaseColor = System.Drawing.Color.Indigo;
            this.btnInvoice.BorderColor = System.Drawing.Color.Black;
            this.btnInvoice.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnInvoice.FocusedColor = System.Drawing.Color.Empty;
            this.btnInvoice.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInvoice.ForeColor = System.Drawing.Color.White;
            this.btnInvoice.Image = global::RX_Store.Properties.Resources.invoice;
            this.btnInvoice.ImageOffsetX = 10;
            this.btnInvoice.ImageSize = new System.Drawing.Size(35, 35);
            this.btnInvoice.Location = new System.Drawing.Point(12, 584);
            this.btnInvoice.Name = "btnInvoice";
            this.btnInvoice.OnHoverBaseColor = System.Drawing.Color.DarkViolet;
            this.btnInvoice.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnInvoice.OnHoverForeColor = System.Drawing.Color.Black;
            this.btnInvoice.OnHoverImage = null;
            this.btnInvoice.OnPressedColor = System.Drawing.Color.Black;
            this.btnInvoice.Size = new System.Drawing.Size(190, 47);
            this.btnInvoice.TabIndex = 5;
            this.btnInvoice.Text = "INVOICE";
            this.btnInvoice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnInvoice.TextOffsetX = 10;
            this.btnInvoice.Click += new System.EventHandler(this.btnInvoice_Click);
            // 
            // btnStock
            // 
            this.btnStock.AnimationHoverSpeed = 0.07F;
            this.btnStock.AnimationSpeed = 0.03F;
            this.btnStock.BaseColor = System.Drawing.Color.Indigo;
            this.btnStock.BorderColor = System.Drawing.Color.Black;
            this.btnStock.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnStock.FocusedColor = System.Drawing.Color.Empty;
            this.btnStock.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStock.ForeColor = System.Drawing.Color.White;
            this.btnStock.Image = global::RX_Store.Properties.Resources.stock;
            this.btnStock.ImageOffsetX = 10;
            this.btnStock.ImageSize = new System.Drawing.Size(35, 35);
            this.btnStock.Location = new System.Drawing.Point(12, 502);
            this.btnStock.Name = "btnStock";
            this.btnStock.OnHoverBaseColor = System.Drawing.Color.DarkViolet;
            this.btnStock.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnStock.OnHoverForeColor = System.Drawing.Color.Black;
            this.btnStock.OnHoverImage = null;
            this.btnStock.OnPressedColor = System.Drawing.Color.Black;
            this.btnStock.Size = new System.Drawing.Size(179, 47);
            this.btnStock.TabIndex = 4;
            this.btnStock.Text = "STOCK";
            this.btnStock.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnStock.TextOffsetX = 10;
            this.btnStock.Click += new System.EventHandler(this.btnStock_Click);
            // 
            // btnCustomer
            // 
            this.btnCustomer.AnimationHoverSpeed = 0.07F;
            this.btnCustomer.AnimationSpeed = 0.03F;
            this.btnCustomer.BaseColor = System.Drawing.Color.Indigo;
            this.btnCustomer.BorderColor = System.Drawing.Color.Black;
            this.btnCustomer.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnCustomer.FocusedColor = System.Drawing.Color.Empty;
            this.btnCustomer.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCustomer.ForeColor = System.Drawing.Color.White;
            this.btnCustomer.Image = global::RX_Store.Properties.Resources.staff;
            this.btnCustomer.ImageOffsetX = 10;
            this.btnCustomer.ImageSize = new System.Drawing.Size(35, 35);
            this.btnCustomer.Location = new System.Drawing.Point(12, 419);
            this.btnCustomer.Name = "btnCustomer";
            this.btnCustomer.OnHoverBaseColor = System.Drawing.Color.DarkViolet;
            this.btnCustomer.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnCustomer.OnHoverForeColor = System.Drawing.Color.Black;
            this.btnCustomer.OnHoverImage = null;
            this.btnCustomer.OnPressedColor = System.Drawing.Color.Black;
            this.btnCustomer.Size = new System.Drawing.Size(225, 47);
            this.btnCustomer.TabIndex = 3;
            this.btnCustomer.Text = "CUSTOMER";
            this.btnCustomer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnCustomer.TextOffsetX = 10;
            this.btnCustomer.Click += new System.EventHandler(this.gunaButton4_Click);
            // 
            // btnStaff
            // 
            this.btnStaff.AnimationHoverSpeed = 0.07F;
            this.btnStaff.AnimationSpeed = 0.03F;
            this.btnStaff.BaseColor = System.Drawing.Color.Indigo;
            this.btnStaff.BorderColor = System.Drawing.Color.Black;
            this.btnStaff.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnStaff.FocusedColor = System.Drawing.Color.Empty;
            this.btnStaff.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStaff.ForeColor = System.Drawing.Color.White;
            this.btnStaff.Image = global::RX_Store.Properties.Resources.stafff;
            this.btnStaff.ImageOffsetX = 10;
            this.btnStaff.ImageSize = new System.Drawing.Size(35, 35);
            this.btnStaff.Location = new System.Drawing.Point(12, 344);
            this.btnStaff.Name = "btnStaff";
            this.btnStaff.OnHoverBaseColor = System.Drawing.Color.DarkViolet;
            this.btnStaff.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnStaff.OnHoverForeColor = System.Drawing.Color.Black;
            this.btnStaff.OnHoverImage = null;
            this.btnStaff.OnPressedColor = System.Drawing.Color.Black;
            this.btnStaff.Size = new System.Drawing.Size(179, 47);
            this.btnStaff.TabIndex = 2;
            this.btnStaff.Text = "STAFF";
            this.btnStaff.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnStaff.TextOffsetX = 10;
            this.btnStaff.Click += new System.EventHandler(this.btnStaff_Click);
            // 
            // btnProduct
            // 
            this.btnProduct.AnimationHoverSpeed = 0.07F;
            this.btnProduct.AnimationSpeed = 0.03F;
            this.btnProduct.BaseColor = System.Drawing.Color.Indigo;
            this.btnProduct.BorderColor = System.Drawing.Color.Black;
            this.btnProduct.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnProduct.FocusedColor = System.Drawing.Color.Empty;
            this.btnProduct.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProduct.ForeColor = System.Drawing.Color.White;
            this.btnProduct.Image = global::RX_Store.Properties.Resources.product;
            this.btnProduct.ImageOffsetX = 10;
            this.btnProduct.ImageSize = new System.Drawing.Size(35, 35);
            this.btnProduct.Location = new System.Drawing.Point(12, 262);
            this.btnProduct.Name = "btnProduct";
            this.btnProduct.OnHoverBaseColor = System.Drawing.Color.DarkViolet;
            this.btnProduct.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnProduct.OnHoverForeColor = System.Drawing.Color.Black;
            this.btnProduct.OnHoverImage = null;
            this.btnProduct.OnPressedColor = System.Drawing.Color.Black;
            this.btnProduct.Size = new System.Drawing.Size(209, 47);
            this.btnProduct.TabIndex = 1;
            this.btnProduct.Text = "PRODUCT";
            this.btnProduct.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnProduct.TextOffsetX = 10;
            this.btnProduct.Click += new System.EventHandler(this.gunaButton2_Click);
            // 
            // btnHome
            // 
            this.btnHome.AnimationHoverSpeed = 0.07F;
            this.btnHome.AnimationSpeed = 0.03F;
            this.btnHome.BackColor = System.Drawing.Color.Indigo;
            this.btnHome.BaseColor = System.Drawing.Color.Indigo;
            this.btnHome.BorderColor = System.Drawing.Color.Black;
            this.btnHome.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnHome.FocusedColor = System.Drawing.Color.Empty;
            this.btnHome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Image = global::RX_Store.Properties.Resources.home_2;
            this.btnHome.ImageOffsetX = 10;
            this.btnHome.ImageSize = new System.Drawing.Size(35, 35);
            this.btnHome.Location = new System.Drawing.Point(12, 181);
            this.btnHome.Name = "btnHome";
            this.btnHome.OnHoverBaseColor = System.Drawing.Color.DarkViolet;
            this.btnHome.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnHome.OnHoverForeColor = System.Drawing.Color.Black;
            this.btnHome.OnHoverImage = null;
            this.btnHome.OnPressedColor = System.Drawing.Color.DarkViolet;
            this.btnHome.Size = new System.Drawing.Size(179, 47);
            this.btnHome.TabIndex = 0;
            this.btnHome.Text = "HOME";
            this.btnHome.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnHome.TextOffsetX = 10;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(64, 122);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "RX Store";
            // 
            // gunaPictureBox1
            // 
            this.gunaPictureBox1.BaseColor = System.Drawing.Color.White;
            this.gunaPictureBox1.Image = global::RX_Store.Properties.Resources.store__2_1;
            this.gunaPictureBox1.Location = new System.Drawing.Point(24, 15);
            this.gunaPictureBox1.Name = "gunaPictureBox1";
            this.gunaPictureBox1.Size = new System.Drawing.Size(167, 104);
            this.gunaPictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.gunaPictureBox1.TabIndex = 0;
            this.gunaPictureBox1.TabStop = false;
            // 
            // CenterPanel
            // 
            this.CenterPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.CenterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.CenterPanel.Location = new System.Drawing.Point(222, 33);
            this.CenterPanel.Name = "CenterPanel";
            this.CenterPanel.Size = new System.Drawing.Size(1032, 800);
            this.CenterPanel.TabIndex = 8;
            this.CenterPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.CenterPanel_Paint);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("AKbalthom Freehand", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(3, 6);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(574, 31);
            this.label12.TabIndex = 21;
            this.label12.Text = "@Copyright Project Store Management System-G25-A2-Group3(2024)";
            // 
            // frmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(243)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1254, 833);
            this.Controls.Add(this.CenterPanel);
            this.Controls.Add(this.gunaPanel1);
            this.Controls.Add(this.gunaPanel2);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmDashboard_Load);
            this.gunaPanel2.ResumeLayout(false);
            this.gunaPanel2.PerformLayout();
            this.gunaPanel1.ResumeLayout(false);
            this.gunaPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gunaPictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI.WinForms.GunaControlBox gunaControlBox2;
        private Guna.UI.WinForms.GunaControlBox btnExit;
        private Guna.UI.WinForms.GunaControlBox gunaControlBox3;
        private Guna.UI.WinForms.GunaPanel gunaPanel2;
        private Guna.UI.WinForms.GunaPanel gunaPanel1;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox1;
        private System.Windows.Forms.Label label1;
        private Guna.UI.WinForms.GunaButton btnHome;
        private Guna.UI.WinForms.GunaButton btnStock;
        private Guna.UI.WinForms.GunaButton btnCustomer;
        private Guna.UI.WinForms.GunaButton btnStaff;
        private Guna.UI.WinForms.GunaButton btnProduct;
        private Guna.UI.WinForms.GunaButton btnInvoice;
        private Guna.UI.WinForms.GunaButton btnInvoiceDetail;
        private Guna.UI.WinForms.GunaPanel CenterPanel;
        private Guna.UI.WinForms.GunaButton btnLogOut;
        private System.Windows.Forms.Label label12;
    }
}

