using PointOfSale.Business;
using PointOfSale.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentations
{
    public partial class Customers : Form
    {
        public CustomerEntities SelectedCustomer { get; set; }
        int currentPage = 1;
        int pageSize = 10;
        int totalRecords = 0;
        int totalPages = 0;

        public Customers()
        {
            InitializeComponent();
        }

        private void Customers_Load(object sender, EventArgs e)
        {
            ChargeCustomers();
        }
        private void ChargeCustomers()
        {
            dataGridView_Customers.DataSource = CustomerBusiness.ReturnCustomer();
            LoadCustomerPage();
            ImproveCustomerGridView();
        }

        private void dataGridView_Customers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var id = Convert.ToInt32(dataGridView_Customers.Rows[e.RowIndex].Cells["Id"].Value.ToString());
            SelectedCustomer = CustomerBusiness.ReturnCustomerNameById(id);
            this.Close();   
        }

        public void ImproveCustomerGridView()
        {
            dataGridView_Customers.Columns["Id"].HeaderText = "Id";
            dataGridView_Customers.Columns["IdentificationNumber"].HeaderText = "Cédula/RUC";
            dataGridView_Customers.Columns["FirstName"].HeaderText = "Nombre";
            dataGridView_Customers.Columns["LastName"].HeaderText = "Apellido";
            dataGridView_Customers.Columns["Address"].HeaderText = "Dirección";
            dataGridView_Customers.Columns["EmailAddress"].HeaderText = "Email";
            dataGridView_Customers.Columns["PhoneNumber"].HeaderText = "Teléfono";
            dataGridView_Customers.Columns["City"].HeaderText = "Ciudad";
            AlingnCustomerGridView();
        }
        public void AlingnCustomerGridView()
        {
            dataGridView_Customers.Columns["Id"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView_Customers.Columns["IdentificationNumber"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView_Customers.Columns["FirstName"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView_Customers.Columns["LastName"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView_Customers.Columns["Address"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView_Customers.Columns["EmailAddress"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView_Customers.Columns["PhoneNumber"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView_Customers.Columns["City"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        }
        private void LoadCustomerPage()
        {
            var data = CustomerBusiness.ReturnCustomerPaged(currentPage, pageSize, out totalRecords);

            totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            dataGridView_Customers.DataSource = data;

            lblCustomerPage.Text = $"Página {currentPage} de {totalPages}";
        }


        private void textBox_SearchClient_TextChanged(object sender, EventArgs e)
        {
            var searchText = textBox_SearchClient.Text.Trim();
            if (string.IsNullOrEmpty(searchText))
            {
                ChargeCustomers();
            }
            else
            {
                var allCustomers = CustomerBusiness.ReturnCustomer();
                var filtered = allCustomers.Where(c =>
                c.FirstName.ToLower().Contains(searchText.ToLower()) ||
                c.LastName.ToLower().Contains(searchText.ToLower()) ||
                c.IdentificationNumber.ToLower().Contains(searchText.ToLower()) ||
                c.Id.ToString().Equals(searchText)).ToList();

                dataGridView_Customers.DataSource = filtered;

            //    if (dataGridView_Customers.Columns.Contains("Id"))
            //        dataGridView_Customers.Columns["Id"].Visible = false;
            }
        }

        private void button_Previus_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadCustomerPage();
            }
        }

        private void button_Next_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadCustomerPage();
            }
        }
    }
}
