namespace CarsManagementApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvCars;
        private System.Windows.Forms.GroupBox grpCarDetails;
        private System.Windows.Forms.Label lblVIN;
        private System.Windows.Forms.Label lblMake;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtVIN;
        private System.Windows.Forms.TextBox txtMake;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtColor;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClearSearch;
        private System.Windows.Forms.Panel pnlStatistics;
        private System.Windows.Forms.Label lblTotalCars;
        private System.Windows.Forms.Label lblAvailableCars;
        private System.Windows.Forms.Label lblSoldCars;
        private System.Windows.Forms.Label lblAveragePrice;
        private System.Windows.Forms.Label lblTotalValue;
        private System.Windows.Forms.Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvCars = new System.Windows.Forms.DataGridView();
            this.grpCarDetails = new System.Windows.Forms.GroupBox();
            this.lblVIN = new System.Windows.Forms.Label();
            this.lblMake = new System.Windows.Forms.Label();
            this.lblModel = new System.Windows.Forms.Label();
            this.lblYear = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblColor = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtVIN = new System.Windows.Forms.TextBox();
            this.txtMake = new System.Windows.Forms.TextBox();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtColor = new System.Windows.Forms.TextBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClearSearch = new System.Windows.Forms.Button();
            this.pnlStatistics = new System.Windows.Forms.Panel();
            this.lblTotalCars = new System.Windows.Forms.Label();
            this.lblAvailableCars = new System.Windows.Forms.Label();
            this.lblSoldCars = new System.Windows.Forms.Label();
            this.lblAveragePrice = new System.Windows.Forms.Label();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvCars)).BeginInit();
            this.grpCarDetails.SuspendLayout();
            this.grpSearch.SuspendLayout();
            this.pnlStatistics.SuspendLayout();
            this.SuspendLayout();

            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 800);
            this.Name = "MainForm";
            this.Text = "Cars Management System - CRUD Operations";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // 
            // lblTitle
            // 
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Size = new System.Drawing.Size(600, 40);
            this.lblTitle.Text = "🚗 Cars Management System";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.Controls.Add(this.lblTitle);

            // 
            // pnlStatistics
            // 
            this.pnlStatistics.Location = new System.Drawing.Point(20, 60);
            this.pnlStatistics.Size = new System.Drawing.Size(1360, 60);
            this.pnlStatistics.BackColor = System.Drawing.Color.White;
            this.pnlStatistics.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStatistics.Controls.Add(this.lblTotalCars);
            this.pnlStatistics.Controls.Add(this.lblAvailableCars);
            this.pnlStatistics.Controls.Add(this.lblSoldCars);
            this.pnlStatistics.Controls.Add(this.lblAveragePrice);
            this.pnlStatistics.Controls.Add(this.lblTotalValue);
            this.Controls.Add(this.pnlStatistics);

            // Statistics Labels
            this.lblTotalCars.Location = new System.Drawing.Point(20, 15);
            this.lblTotalCars.Size = new System.Drawing.Size(200, 30);
            this.lblTotalCars.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalCars.ForeColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.lblTotalCars.Text = "Total Cars: 0";

            this.lblAvailableCars.Location = new System.Drawing.Point(250, 15);
            this.lblAvailableCars.Size = new System.Drawing.Size(200, 30);
            this.lblAvailableCars.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblAvailableCars.ForeColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.lblAvailableCars.Text = "Available: 0";

            this.lblSoldCars.Location = new System.Drawing.Point(480, 15);
            this.lblSoldCars.Size = new System.Drawing.Size(200, 30);
            this.lblSoldCars.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSoldCars.ForeColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.lblSoldCars.Text = "Sold: 0";

            this.lblAveragePrice.Location = new System.Drawing.Point(710, 15);
            this.lblAveragePrice.Size = new System.Drawing.Size(250, 30);
            this.lblAveragePrice.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblAveragePrice.ForeColor = System.Drawing.Color.FromArgb(155, 89, 182);
            this.lblAveragePrice.Text = "Avg Price: $0.00";

            this.lblTotalValue.Location = new System.Drawing.Point(990, 15);
            this.lblTotalValue.Size = new System.Drawing.Size(300, 30);
            this.lblTotalValue.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTotalValue.ForeColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.lblTotalValue.Text = "Total Value: $0.00";

            // 
            // grpSearch
            // 
            this.grpSearch.Location = new System.Drawing.Point(20, 130);
            this.grpSearch.Size = new System.Drawing.Size(1360, 70);
            this.grpSearch.Text = "Search Cars";
            this.grpSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpSearch.Controls.Add(this.txtSearch);
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Controls.Add(this.btnClearSearch);
            this.Controls.Add(this.grpSearch);

            this.txtSearch.Location = new System.Drawing.Point(20, 28);
            this.txtSearch.Size = new System.Drawing.Size(1050, 30);
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.PlaceholderText = "Search by VIN, Make, Model, Color, or Status...";

            this.btnSearch.Location = new System.Drawing.Point(1085, 25);
            this.btnSearch.Size = new System.Drawing.Size(120, 35);
            this.btnSearch.Text = "🔍 Search";
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.btnClearSearch.Location = new System.Drawing.Point(1220, 25);
            this.btnClearSearch.Size = new System.Drawing.Size(120, 35);
            this.btnClearSearch.Text = "Clear";
            this.btnClearSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnClearSearch.BackColor = System.Drawing.Color.FromArgb(149, 165, 166);
            this.btnClearSearch.ForeColor = System.Drawing.Color.White;
            this.btnClearSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearSearch.Click += new System.EventHandler(this.btnClearSearch_Click);

            // 
            // dgvCars
            // 
            this.dgvCars.Location = new System.Drawing.Point(20, 210);
            this.dgvCars.Size = new System.Drawing.Size(900, 560);
            this.dgvCars.BackgroundColor = System.Drawing.Color.White;
            this.dgvCars.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCars.AllowUserToAddRows = false;
            this.dgvCars.ReadOnly = true;
            this.dgvCars.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvCars.SelectionChanged += new System.EventHandler(this.dgvCars_SelectionChanged);
            this.Controls.Add(this.dgvCars);

            // 
            // grpCarDetails
            // 
            this.grpCarDetails.Location = new System.Drawing.Point(930, 210);
            this.grpCarDetails.Size = new System.Drawing.Size(450, 560);
            this.grpCarDetails.Text = "Car Details";
            this.grpCarDetails.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpCarDetails.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.grpCarDetails);

            // Labels and TextBoxes
            int yPos = 35;
            int spacing = 65;

            // VIN
            this.lblVIN.Location = new System.Drawing.Point(20, yPos);
            this.lblVIN.Size = new System.Drawing.Size(150, 23);
            this.lblVIN.Text = "VIN Number:";
            this.lblVIN.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpCarDetails.Controls.Add(this.lblVIN);

            this.txtVIN.Location = new System.Drawing.Point(20, yPos + 25);
            this.txtVIN.Size = new System.Drawing.Size(410, 27);
            this.txtVIN.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtVIN.MaxLength = 17;
            this.grpCarDetails.Controls.Add(this.txtVIN);

            // Make
            yPos += spacing;
            this.lblMake.Location = new System.Drawing.Point(20, yPos);
            this.lblMake.Size = new System.Drawing.Size(150, 23);
            this.lblMake.Text = "Make:";
            this.lblMake.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpCarDetails.Controls.Add(this.lblMake);

            this.txtMake.Location = new System.Drawing.Point(20, yPos + 25);
            this.txtMake.Size = new System.Drawing.Size(410, 27);
            this.txtMake.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpCarDetails.Controls.Add(this.txtMake);

            // Model
            yPos += spacing;
            this.lblModel.Location = new System.Drawing.Point(20, yPos);
            this.lblModel.Size = new System.Drawing.Size(150, 23);
            this.lblModel.Text = "Model:";
            this.lblModel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpCarDetails.Controls.Add(this.lblModel);

            this.txtModel.Location = new System.Drawing.Point(20, yPos + 25);
            this.txtModel.Size = new System.Drawing.Size(410, 27);
            this.txtModel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpCarDetails.Controls.Add(this.txtModel);

            // Year
            yPos += spacing;
            this.lblYear.Location = new System.Drawing.Point(20, yPos);
            this.lblYear.Size = new System.Drawing.Size(150, 23);
            this.lblYear.Text = "Year:";
            this.lblYear.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpCarDetails.Controls.Add(this.lblYear);

            this.txtYear.Location = new System.Drawing.Point(20, yPos + 25);
            this.txtYear.Size = new System.Drawing.Size(410, 27);
            this.txtYear.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpCarDetails.Controls.Add(this.txtYear);

            // Price
            yPos += spacing;
            this.lblPrice.Location = new System.Drawing.Point(20, yPos);
            this.lblPrice.Size = new System.Drawing.Size(150, 23);
            this.lblPrice.Text = "Price ($):";
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpCarDetails.Controls.Add(this.lblPrice);

            this.txtPrice.Location = new System.Drawing.Point(20, yPos + 25);
            this.txtPrice.Size = new System.Drawing.Size(410, 27);
            this.txtPrice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpCarDetails.Controls.Add(this.txtPrice);

            // Color
            yPos += spacing;
            this.lblColor.Location = new System.Drawing.Point(20, yPos);
            this.lblColor.Size = new System.Drawing.Size(150, 23);
            this.lblColor.Text = "Color:";
            this.lblColor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpCarDetails.Controls.Add(this.lblColor);

            this.txtColor.Location = new System.Drawing.Point(20, yPos + 25);
            this.txtColor.Size = new System.Drawing.Size(410, 27);
            this.txtColor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpCarDetails.Controls.Add(this.txtColor);

            // Status
            yPos += spacing;
            this.lblStatus.Location = new System.Drawing.Point(20, yPos);
            this.lblStatus.Size = new System.Drawing.Size(150, 23);
            this.lblStatus.Text = "Status:";
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpCarDetails.Controls.Add(this.lblStatus);

            this.cmbStatus.Location = new System.Drawing.Point(20, yPos + 25);
            this.cmbStatus.Size = new System.Drawing.Size(410, 27);
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.grpCarDetails.Controls.Add(this.cmbStatus);

            // Buttons
            yPos += spacing + 10;
            this.btnAdd.Location = new System.Drawing.Point(20, yPos);
            this.btnAdd.Size = new System.Drawing.Size(195, 40);
            this.btnAdd.Text = "➕ Add Car";
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.grpCarDetails.Controls.Add(this.btnAdd);

            this.btnUpdate.Location = new System.Drawing.Point(235, yPos);
            this.btnUpdate.Size = new System.Drawing.Size(195, 40);
            this.btnUpdate.Text = "✏️ Update Car";
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            this.grpCarDetails.Controls.Add(this.btnUpdate);

            yPos += 50;
            this.btnDelete.Location = new System.Drawing.Point(20, yPos);
            this.btnDelete.Size = new System.Drawing.Size(195, 40);
            this.btnDelete.Text = "🗑️ Delete Car";
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.grpCarDetails.Controls.Add(this.btnDelete);

            this.btnClear.Location = new System.Drawing.Point(235, yPos);
            this.btnClear.Size = new System.Drawing.Size(195, 40);
            this.btnClear.Text = "🔄 Clear Form";
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(149, 165, 166);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            this.grpCarDetails.Controls.Add(this.btnClear);

            ((System.ComponentModel.ISupportInitialize)(this.dgvCars)).EndInit();
            this.grpCarDetails.ResumeLayout(false);
            this.grpCarDetails.PerformLayout();
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            this.pnlStatistics.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}