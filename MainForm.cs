using System;
using System.Windows.Forms;
using CarsManagementApp.Models;
using CarsManagementApp.Services;

namespace CarsManagementApp
{
    public partial class MainForm : Form
    {
        private CarService carService;
        private int selectedCarId = 0;

        public MainForm()
        {
            InitializeComponent();
            carService = new CarService();
            InitializeStatusComboBox();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadCarsData();
            UpdateStatistics();
        }

        // Load all cars into DataGridView
        private void LoadCarsData()
        {
            try
            {
                var cars = carService.GetAllCars();
                dgvCars.DataSource = cars;
                ConfigureDataGridView();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Configure DataGridView appearance
        private void ConfigureDataGridView()
        {
            dgvCars.AutoGenerateColumns = true;
            dgvCars.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCars.MultiSelect = false;
            dgvCars.AllowUserToAddRows = false;
            dgvCars.ReadOnly = true;

            // Format columns
            if (dgvCars.Columns["Price"] != null)
            {
                dgvCars.Columns["Price"].DefaultCellStyle.Format = "C2";
            }
            if (dgvCars.Columns["DateAdded"] != null)
            {
                dgvCars.Columns["DateAdded"].DefaultCellStyle.Format = "MM/dd/yyyy";
            }
        }

        // Initialize Status ComboBox
        private void InitializeStatusComboBox()
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Available");
            cmbStatus.Items.Add("Sold");
            cmbStatus.Items.Add("Reserved");
            cmbStatus.SelectedIndex = 0;
        }

        // CREATE - Add new car
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs())
                    return;

                var car = new Car
                {
                    VIN = txtVIN.Text.Trim(),
                    Make = txtMake.Text.Trim(),
                    Model = txtModel.Text.Trim(),
                    Year = int.Parse(txtYear.Text),
                    Price = decimal.Parse(txtPrice.Text),
                    Color = txtColor.Text.Trim(),
                    Status = cmbStatus.SelectedItem.ToString()
                };

                carService.AddCar(car);
                MessageBox.Show("Car added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCarsData();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // UPDATE - Update existing car
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedCarId == 0)
                {
                    MessageBox.Show("Please select a car to update!", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!ValidateInputs())
                    return;

                var car = new Car
                {
                    CarId = selectedCarId,
                    VIN = txtVIN.Text.Trim(),
                    Make = txtMake.Text.Trim(),
                    Model = txtModel.Text.Trim(),
                    Year = int.Parse(txtYear.Text),
                    Price = decimal.Parse(txtPrice.Text),
                    Color = txtColor.Text.Trim(),
                    Status = cmbStatus.SelectedItem.ToString()
                };

                carService.UpdateCar(car);
                MessageBox.Show("Car updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCarsData();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // DELETE - Delete car
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedCarId == 0)
                {
                    MessageBox.Show("Please select a car to delete!", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show("Are you sure you want to delete this car?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    carService.DeleteCar(selectedCarId);
                    MessageBox.Show("Car deleted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCarsData();
                    UpdateStatistics();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Search cars
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    LoadCarsData();
                    return;
                }

                var cars = carService.SearchCars(txtSearch.Text.Trim());
                dgvCars.DataSource = cars;
                ConfigureDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Clear search and reload all
        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadCarsData();
        }

        // Clear form
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // When a row is selected in DataGridView
        private void dgvCars_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCars.SelectedRows.Count > 0)
            {
                var selectedRow = dgvCars.SelectedRows[0];
                selectedCarId = Convert.ToInt32(selectedRow.Cells["CarId"].Value);

                txtVIN.Text = selectedRow.Cells["VIN"].Value.ToString();
                txtMake.Text = selectedRow.Cells["Make"].Value.ToString();
                txtModel.Text = selectedRow.Cells["Model"].Value.ToString();
                txtYear.Text = selectedRow.Cells["Year"].Value.ToString();
                txtPrice.Text = selectedRow.Cells["Price"].Value.ToString();
                txtColor.Text = selectedRow.Cells["Color"].Value.ToString();
                cmbStatus.SelectedItem = selectedRow.Cells["Status"].Value.ToString();
            }
        }

        // Clear form fields
        private void ClearForm()
        {
            selectedCarId = 0;
            txtVIN.Clear();
            txtMake.Clear();
            txtModel.Clear();
            txtYear.Clear();
            txtPrice.Clear();
            txtColor.Clear();
            cmbStatus.SelectedIndex = 0;
            txtVIN.Focus();
        }

        // Validate inputs
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtVIN.Text))
            {
                MessageBox.Show("VIN is required!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVIN.Focus();
                return false;
            }

            if (txtVIN.Text.Length != 17)
            {
                MessageBox.Show("VIN must be 17 characters!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVIN.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtMake.Text))
            {
                MessageBox.Show("Make is required!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMake.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("Model is required!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtModel.Focus();
                return false;
            }

            if (!int.TryParse(txtYear.Text, out int year) || year < 1900 || year > 2100)
            {
                MessageBox.Show("Please enter a valid year (1900-2100)!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtYear.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }

            return true;
        }

        // Update statistics labels
        private void UpdateStatistics()
        {
            try
            {
                var stats = carService.GetStatistics();
                lblTotalCars.Text = $"Total Cars: {stats["TotalCars"]}";
                lblAvailableCars.Text = $"Available: {stats["AvailableCars"]}";
                lblSoldCars.Text = $"Sold: {stats["SoldCars"]}";
                lblAveragePrice.Text = $"Avg Price: ${stats["AveragePrice"]:N2}";
                lblTotalValue.Text = $"Total Value: ${stats["TotalValue"]:N2}";
            }
            catch
            {
                // Ignore statistics errors
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            carService?.Dispose();
            base.OnFormClosing(e);
        }
    }
}