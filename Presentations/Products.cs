using PointOfSale.Business;
using PointOfSale.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentations
{
    public partial class Products : Form
    {
        public ProductEntities SelectedProduct { get; set; }
        int pageSize = 10;
        int currentPage = 1;
        int totalRecords = 0;
        int totalPages = 0;

        public Products()
        {
            InitializeComponent();
        }

        private void Products_Load(object sender, EventArgs e)
        {
            ChargeProducts();
        }
        private void ChargeProducts()
        {
            dataGridView_Products.DataSource = ProductBusiness.ReturnProduct();
            LoadProductPage();
            ImproveProductGridView();

        }
        public void ImproveProductGridView()
        {
            dataGridView_Products.Columns["Id"].HeaderText = "Id";
            dataGridView_Products.Columns["Name"].HeaderText = "Producto";
            dataGridView_Products.Columns["Brand"].HeaderText = "Marca";
            dataGridView_Products.Columns["Presentation"].HeaderText = "Presentación";
            dataGridView_Products.Columns["Price"].HeaderText = "Precio Unitario";
            dataGridView_Products.Columns["Price"].DefaultCellStyle.Format = "C2";
            dataGridView_Products.Columns["Stock"].HeaderText = "Stock";
            dataGridView_Products.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView_Products.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


           // dataGridView_Products.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView_Products.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView_Products.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            AlingnProductGridView();
        }
        public void AlingnProductGridView()
        {
            dataGridView_Products.Columns["Id"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView_Products.Columns["Name"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView_Products.Columns["Brand"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView_Products.Columns["Presentation"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView_Products.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView_Products.Columns["Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        private void LoadProductPage()
        {
            var data = ProductBusiness.ReturnProductPaged(currentPage, pageSize, out totalRecords);

            totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            dataGridView_Products.DataSource = data;

            lblProductPage.Text = $"Página {currentPage} de {totalPages}";
        }


        private void dataGridView_Products_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView_Products_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var id = Convert.ToInt32(dataGridView_Products.Rows[e.RowIndex].Cells["Id"].Value.ToString());
            SelectedProduct = ProductBusiness.ReturnProductById(id);
            this.Close();
        }

        private void textBox_SearchProduct_TextChanged(object sender, EventArgs e)
        {
            var searchText = textBox_SearchProduct.Text.Trim();
            if (string.IsNullOrEmpty(searchText))
            {
                ChargeProducts();
            }
            else
            {
                var allProducts = ProductBusiness.ReturnProduct();
                var filtered = allProducts.Where(p =>
                p.Name.ToLower().Contains(searchText.ToLower()) ||
                p.Brand.ToLower().Contains(searchText.ToLower()) ||
                p.Presentation.ToLower().Contains(searchText.ToLower()) ||
                p.Id.ToString().Equals(searchText)  ).ToList();
                dataGridView_Products.DataSource = filtered;

              
            }
        }

        private void button_Previus_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadProductPage();
            }
        }

        private void button_Next_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadProductPage();
            }

        }
    }
}
