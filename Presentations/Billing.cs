using PointOfSale.Business;
using PointOfSale.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentations
{
    public partial class Billing : Form
    {
        CustomerEntities ReturnedCustomer ;
        ProductEntities ReturnedProduct;

        HeadBoard_SaleEntities HeadBoard_Sale = new HeadBoard_SaleEntities();
        double VATsale = 0, subtotalSale = 0, totalSale = 0;
        bool EditingMode = false;
        Sale_DetailEntities DetailBeingEdited = null;

        public Billing()
        {
            InitializeComponent();
        }

        public void CallFromCustomers()
        {
            // Abrir el formulario de clientes y obtener el cliente seleccionado
            Customers customersForm = new Customers();
            customersForm.ShowDialog();
             ReturnedCustomer = customersForm.SelectedCustomer;
            if (ReturnedCustomer != null)
            {
                textBox_Cl.Text = ReturnedCustomer.IdentificationNumber;
                textBox_Name.Text = ReturnedCustomer.FirstName;
                textBox_LastName.Text = ReturnedCustomer.LastName;
                textBox_Address.Text = ReturnedCustomer.Address;
                textBox_EmailAddress.Text = ReturnedCustomer.EmailAddress;
                textBox_PhoneNumber.Text = ReturnedCustomer.PhoneNumber;
                textBox_City.Text = ReturnedCustomer.City;
               
            }
           
        }
        public void CallFromProducts()
        {
            // Abrir el formulario de productos y obtener el producto seleccionado
            Products productsForm = new Products();
            productsForm.ShowDialog();
            ReturnedProduct = productsForm.SelectedProduct;


            if (ReturnedProduct != null)
            {

                if (ReturnedProduct.Stock <= 0)
                {
                    MessageBox.Show("El producto seleccionado esta fuera de Stock", "Error", MessageBoxButtons.OK,MessageBoxIcon.Information);
                    ReturnedProduct = null;
                    return;
                }
                textBox_IdProduct.Text = ReturnedProduct.Id.ToString();
                textBox_Product.Text = ReturnedProduct.Name;
                textBox_Brand.Text = ReturnedProduct.Brand;
                textBox_Presentation.Text = ReturnedProduct.Presentation;
                textBox_Price.Text = ReturnedProduct.Price.ToString();

            }
        }

        public void AddProductToBill()
        {
            if (ReturnedProduct == null)
            {
                MessageBox.Show("Por favor seleccione un producto primero");
                return;
            }

            // Validar cantidad ingresada
            if (string.IsNullOrWhiteSpace(textBox_Amount.Text) ||
                !int.TryParse(textBox_Amount.Text, out int amount) || amount <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida");
                return;
            }

            // Modo para editar cantidad de un producto ya agregado
            if (EditingMode && DetailBeingEdited != null)
            {
                // Validar stock
                if (amount > ReturnedProduct.Stock)
                {
                    MessageBox.Show($"Stock insuficiente.\nDisponible: {ReturnedProduct.Stock}");
                    return;
                }

                // Aplicar nueva cantidad
                DetailBeingEdited.Quantity = amount;
                DetailBeingEdited.Subtotal = amount * DetailBeingEdited.SalePrice;

                EditingMode = false;
                DetailBeingEdited = null;

                RefreshGrid();
                CalculateSalesAmounts();
                ClearDataSaleProduct();
                return;
            }

            // Agreagr Producto a la venta

            var existingDetail = HeadBoard_Sale.SaleDetails.FirstOrDefault(d => d.Product.Id == ReturnedProduct.Id);

            int currentAmount = existingDetail != null ? existingDetail.Quantity : 0;
            int totalRequested = currentAmount + amount;

            if (totalRequested > ReturnedProduct.Stock)
            {
                MessageBox.Show(
                    $"Stock insuficiente.\nStock disponible: {ReturnedProduct.Stock}\nSolicitado: {totalRequested}"
                );
                return;
            }

            if (existingDetail != null)
            {
                existingDetail.Quantity = totalRequested;
                existingDetail.Subtotal = totalRequested * existingDetail.SalePrice;
            }
            else
            {
                HeadBoard_Sale.SaleDetails.Add(new Sale_DetailEntities(
                    0,
                    HeadBoard_Sale.Id,
                    ReturnedProduct,
                    amount,
                    Convert.ToDouble(ReturnedProduct.Price),
                    amount * Convert.ToDouble(ReturnedProduct.Price)
                ));
            }

            RefreshGrid();
            CalculateSalesAmounts();
            ClearDataSaleProduct();
        }
        private void RefreshGrid()
        {
            List<Sale_Details_SummaryEntities> summary = new List<Sale_Details_SummaryEntities>();

            int index = 1;
            foreach (var d in HeadBoard_Sale.SaleDetails)
            {
                summary.Add(new Sale_Details_SummaryEntities(
                    index,
                    d.Product.Name,
                    d.Product.Brand,
                    d.Product.Presentation,
                    d.Quantity,
                    d.SalePrice,
                    d.Subtotal
                ));
                index++;
            }

            dataGridView_Bill.DataSource = null;
            dataGridView_Bill.DataSource = summary;
            ImprovedGridViewAppearance();
        }
        public void ImprovedGridViewAppearance()
        {
            // Cambiar encabezados
            dataGridView_Bill.Columns["Id"].HeaderText = "Id";
            dataGridView_Bill.Columns["ProductName"].HeaderText = "Producto";
            dataGridView_Bill.Columns["Brand"].HeaderText = "Marca";
            dataGridView_Bill.Columns["Presentation"].HeaderText = "Presentación";
            dataGridView_Bill.Columns["Quantity"].HeaderText = "Cantidad";
            dataGridView_Bill.Columns["SalePrice"].HeaderText = "Precio Unitario.";
            dataGridView_Bill.Columns["Subtotal"].HeaderText = "Subtotal";

            // Formato moneda
            dataGridView_Bill.Columns["SalePrice"].DefaultCellStyle.Format = "C2";
            dataGridView_Bill.Columns["Subtotal"].DefaultCellStyle.Format = "C2";

            // Alineaciones personalizadas
            AlignColumns();

            // Encabezados centrados
            dataGridView_Bill.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Ajuste de tamaño automático
            dataGridView_Bill.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void AlignColumns()
        {
            // Texto → Izquierda
          
            dataGridView_Bill.Columns["ProductName"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView_Bill.Columns["Brand"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView_Bill.Columns["Presentation"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Cantidad → Centrada
            dataGridView_Bill.Columns["Id"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView_Bill.Columns["Quantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Valores numéricos → Derecha
            if (dataGridView_Bill.Columns["SalePrice"] != null)
                dataGridView_Bill.Columns["SalePrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            if (dataGridView_Bill.Columns["Subtotal"] != null)
                dataGridView_Bill.Columns["Subtotal"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        #region UnusedEvents
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox_EmailAddress_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox_Presentation_TextChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView_Bill_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        #endregion
        public void SaveSale() 
        {
            // Guaardar la venta utilizando HeadBoard_SaleBusiness
            HeadBoard_Sale.SaleDate = dateTimePicker_SaleDate.Value;
            
            if (string.IsNullOrWhiteSpace(textBox_NBill.Text))
            {
                MessageBox.Show("Número de factura erronea","Error",MessageBoxButtons.OK);
                return;
            }

            HeadBoard_Sale.InvoiceNumber = textBox_NBill.Text;
            HeadBoard_Sale.Customer = ReturnedCustomer;
            if (HeadBoard_Sale.Customer == null) 
            {
                MessageBox.Show("Asegurese de seleccionar un cliente valido.","Error");
                return;
            }
            if (HeadBoard_Sale.SaleDetails.Count == 0) 
            {
                MessageBox.Show("Por favor agrege un producto primero");
                return;
            }

            HeadBoard_Sale.SaleDetails = HeadBoard_Sale.SaleDetails;


            HeadBoard_Sale = HeadBoard_SaleBusiness.NewSale(HeadBoard_Sale);

            if (HeadBoard_Sale != null)
            {
                MessageBox.Show("La venta fue realizada con exito.","Exito",MessageBoxButtons.OK,MessageBoxIcon.Information);
                ResetForm();
            }
            else
            {
                MessageBox.Show("Error: La venta no pudo ser registrada.", "Error", MessageBoxButtons.OK,MessageBoxIcon.Error);

            }

        }
        private void ResetForm()
        {
            // Limpiar los campos de cliente
            textBox_Cl.Clear();
            textBox_Name.Clear();
            textBox_LastName.Clear();
            textBox_Address.Clear();
            textBox_EmailAddress.Clear();
            textBox_PhoneNumber.Clear();
            textBox_City.Clear();


            // Limpiar los campos de producto
            ClearDataSaleProduct();

            // Limpiar la grilla
            dataGridView_Bill.DataSource = null;

            // Reiniciar los objetos internos
            ReturnedCustomer = null;
            ReturnedProduct = null;
            HeadBoard_Sale = new HeadBoard_SaleEntities(); 
            HeadBoard_Sale.SaleDetails = new List<Sale_DetailEntities>();

            // Reiniciar número de factura y fecha
            textBox_NBill.Text = HeadBoard_SaleBusiness.GetNextInvoiceNumber().ToString();
            dateTimePicker_SaleDate.Value = DateTime.Now;

            // Reiniciar cálculos de venta
            VATsale = 0;
            subtotalSale = 0;
            totalSale = 0;
            textBox_Subtotal.Clear();
            textBox_VAT.Clear();
            textBox_Total.Clear();
        }

        public void ClearDataSaleProduct()
        {
            textBox_IdProduct.Clear();
            textBox_Product.Clear();
            textBox_Brand.Clear();
            textBox_Presentation.Clear();
            textBox_Price.Clear();
            textBox_Amount.Clear();

            EditingMode = false;
            DetailBeingEdited = null;
        }

        private void Billing_Load(object sender, EventArgs e)
        {
            HeadBoard_Sale.SaleDetails = new List<Sale_DetailEntities>();
            textBox_NBill.Text = HeadBoard_SaleBusiness.GetNextInvoiceNumber().ToString();
        }
        #region Calculate sale Amounts
        public void CalculateVATSale()
        {
            VATsale = subtotalSale * Properties.Settings.Default.Iva;
            textBox_VAT.Text = VATsale.ToString("0.00");
        }
        public void CalculateTotalSale()
        {
            totalSale = subtotalSale + VATsale;
            textBox_Total.Text = totalSale.ToString("0.00");
        }
        public void CalculateSubtotalSale()
        {
            subtotalSale = 0;
            foreach (var item in HeadBoard_Sale.SaleDetails)
            {
                subtotalSale += item.Subtotal;
            }
            textBox_Subtotal.Text = subtotalSale.ToString("0.00");

        }
        public void CalculateSalesAmounts()
        {
            CalculateSubtotalSale();
            CalculateVATSale();
            CalculateTotalSale();
        } 
        #endregion

        private void showBillsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SalesHistory salesHistory = new SalesHistory();
            salesHistory.ShowDialog();
        }


        public void UpdateProductInBill()
        {
            if (dataGridView_Bill.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto para editar.");
                return;
            }

            int selectedIndex = dataGridView_Bill.SelectedRows[0].Index;

            if (selectedIndex < 0 || selectedIndex >= HeadBoard_Sale.SaleDetails.Count)
                return;

            DetailBeingEdited = HeadBoard_Sale.SaleDetails[selectedIndex];
            EditingMode = true;

            ReturnedProduct = DetailBeingEdited.Product;

            // Devolver los datos al formulario
            textBox_IdProduct.Text = DetailBeingEdited.Product.Id.ToString();
            textBox_Product.Text = DetailBeingEdited.Product.Name;
            textBox_Brand.Text = DetailBeingEdited.Product.Brand;
            textBox_Presentation.Text = DetailBeingEdited.Product.Presentation;
            textBox_Price.Text = DetailBeingEdited.SalePrice.ToString();
            textBox_Amount.Text = DetailBeingEdited.Quantity.ToString();
        }
        public void DeleteProductFromBill()
        {

            if (dataGridView_Bill.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedIndex = dataGridView_Bill.SelectedRows[0].Index;

            if (selectedIndex < 0 || selectedIndex >= HeadBoard_Sale.SaleDetails.Count)
                return;

           
            DialogResult confirm1 = MessageBox.Show(
                "¿Está seguro que desea eliminar este producto de la lista?",
                "Confirmación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm1 == DialogResult.No)
                return;

            
            DialogResult confirm2 = MessageBox.Show(
                "Esta acción eliminará completamente el producto seleccionado.\n\n¿Desea continuar?",
                "Confirmación Final",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm2 == DialogResult.No)
                return;

           
            HeadBoard_Sale.SaleDetails.RemoveAt(selectedIndex);

            RefreshGrid();
            CalculateSalesAmounts();

           
            EditingMode = false;
            DetailBeingEdited = null;
            ClearDataSaleProduct();

            MessageBox.Show("Producto eliminado correctamente de la lista.", "Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void button_DeleteProduct_Click(object sender, EventArgs e)
        {
            DeleteProductFromBill();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            CallFromProducts();
        }
        private void button_ShowCustomer_Click(object sender, EventArgs e)
        {
            CallFromCustomers();
        }
        private void button_updateAmountProduct_Click(object sender, EventArgs e)
        {
            UpdateProductInBill();
        }

        private void button_CancelSale_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                  "¿Está seguro que desea cancelar esta venta?\nSe perderán todos los datos ingresados.",
                  "Cancelar venta",
                  MessageBoxButtons.YesNo,
                  MessageBoxIcon.Warning
             );

            if (confirm == DialogResult.Yes)
            {
                ResetForm();
            }
        }

        private void button_AddProduct_Click(object sender, EventArgs e)
        {
            AddProductToBill();
            CalculateSalesAmounts();
        }

        private void button_Keep_Click(object sender, EventArgs e)
        {
            SaveSale();

        }
    }
}
