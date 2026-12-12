namespace TiendaDI
{
    partial class FrmVentasClientes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmVentasClientes));
            pnlFiltros = new Panel();
            btnExcel = new Button();
            btnPdf = new Button();
            btnImprimir = new Button();
            cmbEstado = new ComboBox();
            lblEstado = new Label();
            btnVer = new Button();
            dtpDesde = new DateTimePicker();
            dtpHasta = new DateTimePicker();
            lblDesde = new Label();
            lblHasta = new Label();
            pnlFiltros.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFiltros
            // 
            pnlFiltros.Controls.Add(btnExcel);
            pnlFiltros.Controls.Add(btnPdf);
            pnlFiltros.Controls.Add(btnImprimir);
            pnlFiltros.Controls.Add(cmbEstado);
            pnlFiltros.Controls.Add(lblEstado);
            pnlFiltros.Controls.Add(btnVer);
            pnlFiltros.Controls.Add(dtpDesde);
            pnlFiltros.Controls.Add(dtpHasta);
            pnlFiltros.Controls.Add(lblDesde);
            pnlFiltros.Controls.Add(lblHasta);
            pnlFiltros.Dock = DockStyle.Top;
            pnlFiltros.Location = new Point(0, 0);
            pnlFiltros.Margin = new Padding(4, 3, 4, 3);
            pnlFiltros.Name = "pnlFiltros";
            pnlFiltros.Size = new Size(1148, 55);
            pnlFiltros.TabIndex = 0;
            // 
            // btnExcel
            // 
            btnExcel.Location = new Point(947, 14);
            btnExcel.Margin = new Padding(4, 3, 4, 3);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(88, 27);
            btnExcel.TabIndex = 1;
            btnExcel.Text = "Exportar Excel";
            btnExcel.Click += btnExcel_Click;
            // 
            // btnPdf
            // 
            btnPdf.Location = new Point(755, 13);
            btnPdf.Margin = new Padding(4, 3, 4, 3);
            btnPdf.Name = "btnPdf";
            btnPdf.Size = new Size(88, 27);
            btnPdf.TabIndex = 2;
            btnPdf.Text = "Exportar PDF";
            btnPdf.Click += btnPdf_Click;
            // 
            // btnImprimir
            // 
            btnImprimir.Location = new Point(851, 14);
            btnImprimir.Margin = new Padding(4, 3, 4, 3);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(88, 27);
            btnImprimir.TabIndex = 0;
            btnImprimir.Text = "Imprimir";
            btnImprimir.Click += btnImprimir_Click;
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Items.AddRange(new object[] { "Todos", "Pendiente", "Enviado", "Entregado", "Cancelado" });
            cmbEstado.Location = new Point(463, 13);
            cmbEstado.Margin = new Padding(4, 3, 4, 3);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(140, 23);
            cmbEstado.TabIndex = 11;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(406, 18);
            lblEstado.Margin = new Padding(4, 0, 4, 0);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(45, 15);
            lblEstado.TabIndex = 10;
            lblEstado.Text = "Estado:";
            // 
            // btnVer
            // 
            btnVer.Location = new Point(630, 12);
            btnVer.Margin = new Padding(4, 3, 4, 3);
            btnVer.Name = "btnVer";
            btnVer.Size = new Size(117, 29);
            btnVer.TabIndex = 9;
            btnVer.Text = "Ver informe";
            btnVer.UseVisualStyleBackColor = true;
            btnVer.Click += btnVer_Click;
            // 
            // dtpDesde
            // 
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(71, 14);
            dtpDesde.Margin = new Padding(4, 3, 4, 3);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(116, 23);
            dtpDesde.TabIndex = 6;
            // 
            // dtpHasta
            // 
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(264, 14);
            dtpHasta.Margin = new Padding(4, 3, 4, 3);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(116, 23);
            dtpHasta.TabIndex = 8;
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(16, 18);
            lblDesde.Margin = new Padding(4, 0, 4, 0);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(42, 15);
            lblDesde.TabIndex = 5;
            lblDesde.Text = "Desde:";
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(212, 18);
            lblHasta.Margin = new Padding(4, 0, 4, 0);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(40, 15);
            lblHasta.TabIndex = 7;
            lblHasta.Text = "Hasta:";
            // 
            // FrmVentasClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1148, 763);
            Controls.Add(pnlFiltros);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmVentasClientes";
            Text = "Ventas por cliente";
            WindowState = FormWindowState.Maximized;
            Load += FrmVentasClientes_Load;
            pnlFiltros.ResumeLayout(false);
            pnlFiltros.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlFiltros;
        private System.Windows.Forms.Button btnVer;
        private System.Windows.Forms.Button btnPdf;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Label lblEstado;
    }
}