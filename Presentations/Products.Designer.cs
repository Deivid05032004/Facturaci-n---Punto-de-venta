namespace Presentations
{
    partial class Products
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBox_SearchProduct = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView_Products = new System.Windows.Forms.DataGridView();
            this.button_Next = new System.Windows.Forms.Button();
            this.button_Previus = new System.Windows.Forms.Button();
            this.lblCustomerPage = new System.Windows.Forms.Label();
            this.lblProductPage = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Products)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblProductPage);
            this.groupBox1.Controls.Add(this.button_Next);
            this.groupBox1.Controls.Add(this.button_Previus);
            this.groupBox1.Controls.Add(this.lblCustomerPage);
            this.groupBox1.Controls.Add(this.textBox_SearchProduct);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.dataGridView_Products);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(861, 655);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Productos";
            // 
            // textBox_SearchProduct
            // 
            this.textBox_SearchProduct.Location = new System.Drawing.Point(140, 41);
            this.textBox_SearchProduct.Name = "textBox_SearchProduct";
            this.textBox_SearchProduct.Size = new System.Drawing.Size(439, 22);
            this.textBox_SearchProduct.TabIndex = 4;
            this.textBox_SearchProduct.TextChanged += new System.EventHandler(this.textBox_SearchProduct_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Buscar Producto";
            // 
            // dataGridView_Products
            // 
            this.dataGridView_Products.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_Products.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView_Products.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Products.Location = new System.Drawing.Point(16, 93);
            this.dataGridView_Products.Name = "dataGridView_Products";
            this.dataGridView_Products.RowHeadersWidth = 51;
            this.dataGridView_Products.RowTemplate.Height = 24;
            this.dataGridView_Products.Size = new System.Drawing.Size(820, 520);
            this.dataGridView_Products.TabIndex = 0;
            this.dataGridView_Products.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_Products_CellClick);
            this.dataGridView_Products.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_Products_CellContentClick);
            // 
            // button_Next
            // 
            this.button_Next.Location = new System.Drawing.Point(732, 619);
            this.button_Next.Name = "button_Next";
            this.button_Next.Size = new System.Drawing.Size(104, 23);
            this.button_Next.TabIndex = 7;
            this.button_Next.Text = "Siguiente >";
            this.button_Next.UseVisualStyleBackColor = true;
            this.button_Next.Click += new System.EventHandler(this.button_Next_Click);
            // 
            // button_Previus
            // 
            this.button_Previus.Location = new System.Drawing.Point(570, 619);
            this.button_Previus.Name = "button_Previus";
            this.button_Previus.Size = new System.Drawing.Size(108, 23);
            this.button_Previus.TabIndex = 6;
            this.button_Previus.Text = "< Anterior";
            this.button_Previus.UseVisualStyleBackColor = true;
            this.button_Previus.Click += new System.EventHandler(this.button_Previus_Click);
            // 
            // lblCustomerPage
            // 
            this.lblCustomerPage.AutoSize = true;
            this.lblCustomerPage.Location = new System.Drawing.Point(-303, 616);
            this.lblCustomerPage.Name = "lblCustomerPage";
            this.lblCustomerPage.Size = new System.Drawing.Size(50, 16);
            this.lblCustomerPage.TabIndex = 5;
            this.lblCustomerPage.Text = "Pagina";
            // 
            // lblProductPage
            // 
            this.lblProductPage.AutoSize = true;
            this.lblProductPage.Location = new System.Drawing.Point(17, 616);
            this.lblProductPage.Name = "lblProductPage";
            this.lblProductPage.Size = new System.Drawing.Size(50, 16);
            this.lblProductPage.TabIndex = 8;
            this.lblProductPage.Text = "Pagina";
            // 
            // Products
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(881, 665);
            this.Controls.Add(this.groupBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Products";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Productos";
            this.Load += new System.EventHandler(this.Products_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Products)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridView_Products;
        private System.Windows.Forms.TextBox textBox_SearchProduct;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button_Next;
        private System.Windows.Forms.Button button_Previus;
        private System.Windows.Forms.Label lblCustomerPage;
        private System.Windows.Forms.Label lblProductPage;
    }
}