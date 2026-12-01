/*
 * Creado por SharpDevelop.
 * Usuario: river
 * Fecha: 01/12/2026
 * Hora: 07:54 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace Productos
{
	partial class Productos
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Productos));
			this.dgvProductos = new System.Windows.Forms.DataGridView();
			this.toolStrip1 = new System.Windows.Forms.ToolStrip();
			this.erpError = new System.Windows.Forms.ErrorProvider(this.components);
			this.tsbAgregar = new System.Windows.Forms.ToolStripButton();
			this.tsbConsultar = new System.Windows.Forms.ToolStripButton();
			this.tslbEliminar = new System.Windows.Forms.ToolStripButton();
			this.lblCodigo = new System.Windows.Forms.Label();
			this.lblNombre = new System.Windows.Forms.Label();
			this.lblPrecio = new System.Windows.Forms.Label();
			this.lblStock = new System.Windows.Forms.Label();
			this.txtCodigo = new System.Windows.Forms.TextBox();
			this.txtNombre = new System.Windows.Forms.TextBox();
			this.txtPrecio = new System.Windows.Forms.TextBox();
			this.txtStock = new System.Windows.Forms.TextBox();
			this.tsbLimpiar = new System.Windows.Forms.ToolStripButton();
			this.tsbSalir = new System.Windows.Forms.ToolStripButton();
			((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
			this.toolStrip1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.erpError)).BeginInit();
			this.SuspendLayout();
			// 
			// dgvProductos
			// 
			this.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvProductos.Location = new System.Drawing.Point(12, 210);
			this.dgvProductos.Name = "dgvProductos";
			this.dgvProductos.Size = new System.Drawing.Size(434, 160);
			this.dgvProductos.TabIndex = 0;
			// 
			// toolStrip1
			// 
			this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.tsbAgregar,
									this.tsbConsultar,
									this.tslbEliminar,
									this.tsbLimpiar,
									this.tsbSalir});
			this.toolStrip1.Location = new System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new System.Drawing.Size(458, 25);
			this.toolStrip1.TabIndex = 1;
			this.toolStrip1.Text = "toolStrip1";
			// 
			// erpError
			// 
			this.erpError.ContainerControl = this;
			// 
			// tsbAgregar
			// 
			this.tsbAgregar.Image = ((System.Drawing.Image)(resources.GetObject("tsbAgregar.Image")));
			this.tsbAgregar.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbAgregar.Name = "tsbAgregar";
			this.tsbAgregar.Size = new System.Drawing.Size(72, 22);
			this.tsbAgregar.Text = "Agregar ";
			// 
			// tsbConsultar
			// 
			this.tsbConsultar.Image = ((System.Drawing.Image)(resources.GetObject("tsbConsultar.Image")));
			this.tsbConsultar.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbConsultar.Name = "tsbConsultar";
			this.tsbConsultar.Size = new System.Drawing.Size(78, 22);
			this.tsbConsultar.Text = "Consultar";
			// 
			// tslbEliminar
			// 
			this.tslbEliminar.Image = ((System.Drawing.Image)(resources.GetObject("tslbEliminar.Image")));
			this.tslbEliminar.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tslbEliminar.Name = "tslbEliminar";
			this.tslbEliminar.Size = new System.Drawing.Size(70, 22);
			this.tslbEliminar.Text = "Eliminar";
			// 
			// lblCodigo
			// 
			this.lblCodigo.Location = new System.Drawing.Point(12, 45);
			this.lblCodigo.Name = "lblCodigo";
			this.lblCodigo.Size = new System.Drawing.Size(100, 23);
			this.lblCodigo.TabIndex = 2;
			this.lblCodigo.Text = "Codigo";
			// 
			// lblNombre
			// 
			this.lblNombre.Location = new System.Drawing.Point(12, 77);
			this.lblNombre.Name = "lblNombre";
			this.lblNombre.Size = new System.Drawing.Size(100, 23);
			this.lblNombre.TabIndex = 3;
			this.lblNombre.Text = "Nombre del produto";
			// 
			// lblPrecio
			// 
			this.lblPrecio.Location = new System.Drawing.Point(12, 116);
			this.lblPrecio.Name = "lblPrecio";
			this.lblPrecio.Size = new System.Drawing.Size(100, 23);
			this.lblPrecio.TabIndex = 4;
			this.lblPrecio.Text = "Precio";
			// 
			// lblStock
			// 
			this.lblStock.Location = new System.Drawing.Point(12, 152);
			this.lblStock.Name = "lblStock";
			this.lblStock.Size = new System.Drawing.Size(100, 23);
			this.lblStock.TabIndex = 5;
			this.lblStock.Text = "Stock";
			// 
			// txtCodigo
			// 
			this.txtCodigo.Location = new System.Drawing.Point(137, 42);
			this.txtCodigo.Name = "txtCodigo";
			this.txtCodigo.Size = new System.Drawing.Size(100, 20);
			this.txtCodigo.TabIndex = 7;
			// 
			// txtNombre
			// 
			this.txtNombre.Location = new System.Drawing.Point(137, 74);
			this.txtNombre.Name = "txtNombre";
			this.txtNombre.Size = new System.Drawing.Size(100, 20);
			this.txtNombre.TabIndex = 8;
			// 
			// txtPrecio
			// 
			this.txtPrecio.Location = new System.Drawing.Point(137, 113);
			this.txtPrecio.Name = "txtPrecio";
			this.txtPrecio.Size = new System.Drawing.Size(100, 20);
			this.txtPrecio.TabIndex = 9;
			// 
			// txtStock
			// 
			this.txtStock.Location = new System.Drawing.Point(137, 149);
			this.txtStock.Name = "txtStock";
			this.txtStock.Size = new System.Drawing.Size(100, 20);
			this.txtStock.TabIndex = 10;
			// 
			// tsbLimpiar
			// 
			this.tsbLimpiar.Image = ((System.Drawing.Image)(resources.GetObject("tsbLimpiar.Image")));
			this.tsbLimpiar.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbLimpiar.Name = "tsbLimpiar";
			this.tsbLimpiar.Size = new System.Drawing.Size(67, 22);
			this.tsbLimpiar.Text = "Limpiar";
			// 
			// tsbSalir
			// 
			this.tsbSalir.Image = ((System.Drawing.Image)(resources.GetObject("tsbSalir.Image")));
			this.tsbSalir.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbSalir.Name = "tsbSalir";
			this.tsbSalir.Size = new System.Drawing.Size(49, 22);
			this.tsbSalir.Text = "Salir";
			this.tsbSalir.Click += new System.EventHandler(this.TsbSalirClick);
			// 
			// Productos
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(458, 391);
			this.Controls.Add(this.txtStock);
			this.Controls.Add(this.txtPrecio);
			this.Controls.Add(this.txtNombre);
			this.Controls.Add(this.txtCodigo);
			this.Controls.Add(this.lblStock);
			this.Controls.Add(this.lblPrecio);
			this.Controls.Add(this.lblNombre);
			this.Controls.Add(this.lblCodigo);
			this.Controls.Add(this.toolStrip1);
			this.Controls.Add(this.dgvProductos);
			this.Name = "Productos";
			this.Text = "Productos";
			((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.erpError)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.Label lblCodigo;
		private System.Windows.Forms.Label lblNombre;
		private System.Windows.Forms.Label lblPrecio;
		private System.Windows.Forms.Label lblStock;
		private System.Windows.Forms.TextBox txtCodigo;
		private System.Windows.Forms.TextBox txtNombre;
		private System.Windows.Forms.TextBox txtPrecio;
		private System.Windows.Forms.TextBox txtStock;
		private System.Windows.Forms.ErrorProvider erpError;
		private System.Windows.Forms.ToolStripButton tsbSalir;
		private System.Windows.Forms.ToolStripButton tsbLimpiar;
		private System.Windows.Forms.ToolStripButton tslbEliminar;
		private System.Windows.Forms.ToolStripButton tsbConsultar;
		private System.Windows.Forms.ToolStripButton tsbAgregar;
		private System.Windows.Forms.ToolStrip toolStrip1;
		private System.Windows.Forms.DataGridView dgvProductos;
	}
}
