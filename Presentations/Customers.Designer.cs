namespace Presentations
{
    partial class Customers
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
            this.textBox_SearchClient = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView_Customers = new System.Windows.Forms.DataGridView();
            this.lblCustomerPage = new System.Windows.Forms.Label();
            this.button_Previus = new System.Windows.Forms.Button();
            this.button_Next = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Customers)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button_Next);
            this.groupBox1.Controls.Add(this.button_Previus);
            this.groupBox1.Controls.Add(this.lblCustomerPage);
            this.groupBox1.Controls.Add(this.textBox_SearchClient);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.dataGridView_Customers);
            this.groupBox1.Location = new System.Drawing.Point(12, 21);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1180, 574);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Clientes";
            // 
            // textBox_SearchClient
            // 
            this.textBox_SearchClient.Location = new System.Drawing.Point(151, 43);
            this.textBox_SearchClient.Name = "textBox_SearchClient";
            this.textBox_SearchClient.Size = new System.Drawing.Size(439, 22);
            this.textBox_SearchClient.TabIndex = 2;
            this.textBox_SearchClient.TextChanged += new System.EventHandler(this.textBox_SearchClient_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(34, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Buscar Cliente";
            // 
            // dataGridView_Customers
            // 
            this.dataGridView_Customers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Customers.Location = new System.Drawing.Point(18, 87);
            this.dataGridView_Customers.Name = "dataGridView_Customers";
            this.dataGridView_Customers.RowHeadersWidth = 51;
            this.dataGridView_Customers.RowTemplate.Height = 24;
            this.dataGridView_Customers.Size = new System.Drawing.Size(1139, 448);
            this.dataGridView_Customers.TabIndex = 0;
            this.dataGridView_Customers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_Customers_CellClick);
            // 
            // lblCustomerPage
            // 
            this.lblCustomerPage.AutoSize = true;
            this.lblCustomerPage.Location = new System.Drawing.Point(15, 538);
            this.lblCustomerPage.Name = "lblCustomerPage";
            this.lblCustomerPage.Size = new System.Drawing.Size(50, 16);
            this.lblCustomerPage.TabIndex = 3;
            this.lblCustomerPage.Text = "Pagina";
            // 
            // button_Previus
            // 
            this.button_Previus.Location = new System.Drawing.Point(888, 541);
            this.button_Previus.Name = "button_Previus";
            this.button_Previus.Size = new System.Drawing.Size(108, 23);
            this.button_Previus.TabIndex = 4;
            this.button_Previus.Text = "< Anterior";
            this.button_Previus.UseVisualStyleBackColor = true;
            this.button_Previus.Click += new System.EventHandler(this.button_Previus_Click);
            // 
            // button_Next
            // 
            this.button_Next.Location = new System.Drawing.Point(1053, 541);
            this.button_Next.Name = "button_Next";
            this.button_Next.Size = new System.Drawing.Size(104, 23);
            this.button_Next.TabIndex = 4;
            this.button_Next.Text = "Siguiente >";
            this.button_Next.UseVisualStyleBackColor = true;
            this.button_Next.Click += new System.EventHandler(this.button_Next_Click);
            // 
            // Customers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1215, 607);
            this.Controls.Add(this.groupBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Customers";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Clientes";
            this.Load += new System.EventHandler(this.Customers_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Customers)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridView_Customers;
        private System.Windows.Forms.TextBox textBox_SearchClient;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblCustomerPage;
        private System.Windows.Forms.Button button_Next;
        private System.Windows.Forms.Button button_Previus;
    }
}