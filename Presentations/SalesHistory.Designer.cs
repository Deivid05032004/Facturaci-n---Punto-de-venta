namespace Presentations
{
    partial class SalesHistory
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
            this.dataGridView_Summary = new System.Windows.Forms.DataGridView();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button_Exit = new System.Windows.Forms.Button();
            this.dataGridView_Details = new System.Windows.Forms.DataGridView();
            this.label_PageInfo = new System.Windows.Forms.Label();
            this.button_Next = new System.Windows.Forms.Button();
            this.button_Previus = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Summary)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Details)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button_Next);
            this.groupBox1.Controls.Add(this.button_Previus);
            this.groupBox1.Controls.Add(this.label_PageInfo);
            this.groupBox1.Controls.Add(this.dataGridView_Summary);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1335, 420);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Ventas";
            // 
            // dataGridView_Summary
            // 
            this.dataGridView_Summary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Summary.Location = new System.Drawing.Point(16, 21);
            this.dataGridView_Summary.Name = "dataGridView_Summary";
            this.dataGridView_Summary.RowHeadersWidth = 51;
            this.dataGridView_Summary.RowTemplate.Height = 24;
            this.dataGridView_Summary.Size = new System.Drawing.Size(1297, 360);
            this.dataGridView_Summary.TabIndex = 0;
            this.dataGridView_Summary.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_Summary_CellClick);
            this.dataGridView_Summary.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_Summary_CellContentClick);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.button_Exit);
            this.groupBox2.Controls.Add(this.dataGridView_Details);
            this.groupBox2.Location = new System.Drawing.Point(12, 438);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1335, 382);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Detalle de Venta";
            // 
            // button_Exit
            // 
            this.button_Exit.Location = new System.Drawing.Point(1238, 316);
            this.button_Exit.Name = "button_Exit";
            this.button_Exit.Size = new System.Drawing.Size(75, 23);
            this.button_Exit.TabIndex = 1;
            this.button_Exit.Text = "Salir";
            this.button_Exit.UseVisualStyleBackColor = true;
            this.button_Exit.Click += new System.EventHandler(this.button_Exit_Click);
            // 
            // dataGridView_Details
            // 
            this.dataGridView_Details.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Details.Location = new System.Drawing.Point(16, 39);
            this.dataGridView_Details.Name = "dataGridView_Details";
            this.dataGridView_Details.RowHeadersWidth = 51;
            this.dataGridView_Details.RowTemplate.Height = 24;
            this.dataGridView_Details.Size = new System.Drawing.Size(1297, 262);
            this.dataGridView_Details.TabIndex = 0;
            // 
            // label_PageInfo
            // 
            this.label_PageInfo.AutoSize = true;
            this.label_PageInfo.Location = new System.Drawing.Point(13, 384);
            this.label_PageInfo.Name = "label_PageInfo";
            this.label_PageInfo.Size = new System.Drawing.Size(50, 16);
            this.label_PageInfo.TabIndex = 1;
            this.label_PageInfo.Text = "Pagina";
            // 
            // button_Next
            // 
            this.button_Next.Location = new System.Drawing.Point(1209, 387);
            this.button_Next.Name = "button_Next";
            this.button_Next.Size = new System.Drawing.Size(104, 23);
            this.button_Next.TabIndex = 5;
            this.button_Next.Text = "Siguiente >";
            this.button_Next.UseVisualStyleBackColor = true;
            this.button_Next.Click += new System.EventHandler(this.button_Next_Click);
            // 
            // button_Previus
            // 
            this.button_Previus.Location = new System.Drawing.Point(1044, 387);
            this.button_Previus.Name = "button_Previus";
            this.button_Previus.Size = new System.Drawing.Size(108, 23);
            this.button_Previus.TabIndex = 6;
            this.button_Previus.Text = "< Anterior";
            this.button_Previus.UseVisualStyleBackColor = true;
            this.button_Previus.Click += new System.EventHandler(this.button_Previus_Click);
            // 
            // SalesHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1374, 832);
            this.ControlBox = false;
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SalesHistory";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Historia de Ventas";
            this.Load += new System.EventHandler(this.SalesHistory_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Summary)).EndInit();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Details)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridView_Summary;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dataGridView_Details;
        private System.Windows.Forms.Button button_Exit;
        private System.Windows.Forms.Label label_PageInfo;
        private System.Windows.Forms.Button button_Next;
        private System.Windows.Forms.Button button_Previus;
    }
}