using PointOfSale.Business;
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
    public partial class SalesHistory : Form
    {
        int currentPage = 1;
        int pageSize = 10;
        int totalRecords = 0;
        int totalPages = 0;

        public SalesHistory()
        {
            InitializeComponent();
        }

        private void SalesHistory_Load(object sender, EventArgs e)
        {
            LoadSalesSummary();
        }
        private void LoadSalesSummary()
        {
            var summary = SalesHistoryBusiness.GetSalesSummary();
            dataGridView_Summary.DataSource = summary;
            dataGridView_Summary.Columns["SaleId"].Visible = false;


            dataGridView_Summary.Columns["SubtotalSale"].DefaultCellStyle.Format = "C2";
            dataGridView_Summary.Columns["VATSale"].DefaultCellStyle.Format = "C2";
            dataGridView_Summary.Columns["TotalSale"].DefaultCellStyle.Format = "C2";
            LoadSalesHistoryPage();
        }

        private void dataGridView_Summary_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int saleId = Convert.ToInt32(dataGridView_Summary.Rows[e.RowIndex].Cells["SaleId"].Value);
                var details = SalesHistoryBusiness.GetSalesDetailsBySaleId(saleId);
                dataGridView_Details.DataSource = details;

                RenameDetailColumns();
                FormatDetailCurrency();

            }
        }
        private void LoadSalesHistoryPage()
        {
            var data = SalesHistoryBusiness.GetSalesSummaryPaged(currentPage, pageSize, out totalRecords);

            totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            dataGridView_Summary.DataSource = data;

            label_PageInfo.Text = $"Página {currentPage} de {totalPages}";
            // --- Renombrar columnas ---
            RenameSummaryColumns();
            ConfigureSummaryGrid();
            ConfigureDetailGrid();
            // --- Formato de moneda ---
            FormatSummaryCurrency();
        }
        private void ConfigureSummaryGrid()
        {
            var dgv = dataGridView_Summary;

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgv.RowTemplate.Height = 28;

            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
        }

        private void ConfigureDetailGrid()
        {
            var dgv = dataGridView_Details;

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgv.RowTemplate.Height = 28;

            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
        }

        private void RenameSummaryColumns()
        {
            dataGridView_Summary.Columns["InvoiceNumber"].HeaderText = "N° Factura";
            dataGridView_Summary.Columns["SaleDate"].HeaderText = "Fecha";
            dataGridView_Summary.Columns["CustomerFullName"].HeaderText = "Cliente";
            dataGridView_Summary.Columns["SubtotalSale"].HeaderText = "Subtotal";
            dataGridView_Summary.Columns["VATSale"].HeaderText = "IVA";
            dataGridView_Summary.Columns["TotalSale"].HeaderText = "Total";
        }

        private void FormatSummaryCurrency()
        {
            dataGridView_Summary.Columns["SubtotalSale"].DefaultCellStyle.Format = "C2";
            dataGridView_Summary.Columns["VATSale"].DefaultCellStyle.Format = "C2";
            dataGridView_Summary.Columns["TotalSale"].DefaultCellStyle.Format = "C2";

            dataGridView_Summary.Columns["SubtotalSale"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView_Summary.Columns["VATSale"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView_Summary.Columns["TotalSale"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        private void RenameDetailColumns()
        {
            dataGridView_Details.Columns["ProductName"].HeaderText = "Producto";
            dataGridView_Details.Columns["Brand"].HeaderText = "Marca";
            dataGridView_Details.Columns["Presentation"].HeaderText = "Presentación";
            dataGridView_Details.Columns["Quantity"].HeaderText = "Cant.";
            dataGridView_Details.Columns["UnitPrice"].HeaderText = "P. Unitario";
            dataGridView_Details.Columns["Subtotal"].HeaderText = "Subtotal";
        }

        private void FormatDetailCurrency()
        {
            dataGridView_Details.Columns["UnitPrice"].DefaultCellStyle.Format = "C2";
            dataGridView_Details.Columns["Subtotal"].DefaultCellStyle.Format = "C2";

            dataGridView_Details.Columns["UnitPrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView_Details.Columns["Subtotal"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            //dataGridView_Details.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView_Details.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView_Details.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }

        private void button_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button_Previus_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadSalesHistoryPage();
            }
        }

        private void button_Next_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadSalesHistoryPage();
            }

        }

        private void dataGridView_Summary_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
