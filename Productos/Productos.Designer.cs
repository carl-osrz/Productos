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
			this.tsbAgregar = new System.Windows.Forms.ToolStripButton();
			this.tsbConsultar = new System.Windows.Forms.ToolStripButton();
			this.tsbEliminar = new System.Windows.Forms.ToolStripButton();
			this.tsbLimpiar = new System.Windows.Forms.ToolStripButton();
			this.tsbSalir = new System.Windows.Forms.ToolStripButton();
			this.erpError = new System.Windows.Forms.ErrorProvider(this.components);
			this.lblCodigo = new System.Windows.Forms.Label();
			this.lblNombre = new System.Windows.Forms.Label();
			this.lblPrecio = new System.Windows.Forms.Label();
			this.lblStock = new System.Windows.Forms.Label();
			this.txtCodigo = new System.Windows.Forms.TextBox();
			this.txtNombre = new System.Windows.Forms.TextBox();
			this.txtPrecio = new System.Windows.Forms.TextBox();
			this.txtStock = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
			this.toolStrip1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.erpError)).BeginInit();
			this.SuspendLayout();
			// 
			// dgvProductos
			// 
			this.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvProductos.Location = new System.Drawing.Point(18, 322);
			this.dgvProductos.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.dgvProductos.Name = "dgvProductos";
			this.dgvProductos.Size = new System.Drawing.Size(651, 246);
			this.dgvProductos.TabIndex = 0;
			// 
			// toolStrip1
			// 
			this.toolStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
			this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.tsbAgregar,
									this.tsbConsultar,
									this.tsbEliminar,
									this.tsbLimpiar,
									this.tsbSalir});
			this.toolStrip1.Location = new System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new System.Drawing.Size(687, 32);
			this.toolStrip1.TabIndex = 1;
			this.toolStrip1.Text = "toolStrip1";
			// 
			// tsbAgregar
			// 
			this.tsbAgregar.Image = ((System.Drawing.Image)(resources.GetObject("tsbAgregar.Image")));
			this.tsbAgregar.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbAgregar.Name = "tsbAgregar";
			this.tsbAgregar.Size = new System.Drawing.Size(101, 29);
			this.tsbAgregar.Text = "Agregar ";
			this.tsbAgregar.Click += new System.EventHandler(this.TsbAgregarClick);
			// 
			// tsbConsultar
			// 
			this.tsbConsultar.Image = ((System.Drawing.Image)(resources.GetObject("tsbConsultar.Image")));
			this.tsbConsultar.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbConsultar.Name = "tsbConsultar";
			this.tsbConsultar.Size = new System.Drawing.Size(107, 29);
			this.tsbConsultar.Text = "Consultar";
			this.tsbConsultar.Click += new System.EventHandler(this.TsbConsultarClick);
			// 
			// tsbEliminar
			// 
			this.tsbEliminar.Image = ((System.Drawing.Image)(resources.GetObject("tsbEliminar.Image")));
			this.tsbEliminar.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbEliminar.Name = "tsbEliminar";
			this.tsbEliminar.Size = new System.Drawing.Size(94, 29);
			this.tsbEliminar.Text = "Eliminar";
			this.tsbEliminar.Click += new System.EventHandler(this.TsbEliminarClick);
			// 
			// tsbLimpiar
			// 
			this.tsbLimpiar.Image = ((System.Drawing.Image)(resources.GetObject("tsbLimpiar.Image")));
			this.tsbLimpiar.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbLimpiar.Name = "tsbLimpiar";
			this.tsbLimpiar.Size = new System.Drawing.Size(90, 29);
			this.tsbLimpiar.Text = "Limpiar";
			this.tsbLimpiar.Click += new System.EventHandler(this.TsbLimpiarClick);
			// 
			// tsbSalir
			// 
			this.tsbSalir.Image = ((System.Drawing.Image)(resources.GetObject("tsbSalir.Image")));
			this.tsbSalir.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbSalir.Name = "tsbSalir";
			this.tsbSalir.Size = new System.Drawing.Size(65, 29);
			this.tsbSalir.Text = "Salir";
			this.tsbSalir.Click += new System.EventHandler(this.TsbSalirClick);
			// 
			// erpError
			// 
			this.erpError.ContainerControl = this;
			// 
			// lblCodigo
			// 
			this.lblCodigo.Font = new System.Drawing.Font("Microsoft Uighur", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblCodigo.Location = new System.Drawing.Point(18, 69);
			this.lblCodigo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblCodigo.Name = "lblCodigo";
			this.lblCodigo.Size = new System.Drawing.Size(150, 35);
			this.lblCodigo.TabIndex = 2;
			this.lblCodigo.Text = "Codigo";
			// 
			// lblNombre
			// 
			this.lblNombre.Font = new System.Drawing.Font("Microsoft Uighur", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNombre.Location = new System.Drawing.Point(18, 119);
			this.lblNombre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblNombre.Name = "lblNombre";
			this.lblNombre.Size = new System.Drawing.Size(169, 35);
			this.lblNombre.TabIndex = 3;
			this.lblNombre.Text = "Nombre del produto";
			// 
			// lblPrecio
			// 
			this.lblPrecio.Font = new System.Drawing.Font("Microsoft Uighur", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblPrecio.Location = new System.Drawing.Point(18, 179);
			this.lblPrecio.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblPrecio.Name = "lblPrecio";
			this.lblPrecio.Size = new System.Drawing.Size(150, 35);
			this.lblPrecio.TabIndex = 4;
			this.lblPrecio.Text = "Precio";
			// 
			// lblStock
			// 
			this.lblStock.Font = new System.Drawing.Font("Microsoft Uighur", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblStock.Location = new System.Drawing.Point(18, 234);
			this.lblStock.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblStock.Name = "lblStock";
			this.lblStock.Size = new System.Drawing.Size(150, 35);
			this.lblStock.TabIndex = 5;
			this.lblStock.Text = "Stock";
			// 
			// txtCodigo
			// 
			this.txtCodigo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
			this.txtCodigo.Location = new System.Drawing.Point(206, 65);
			this.txtCodigo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtCodigo.Name = "txtCodigo";
			this.txtCodigo.Size = new System.Drawing.Size(148, 26);
			this.txtCodigo.TabIndex = 7;
			// 
			// txtNombre
			// 
			this.txtNombre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
			this.txtNombre.Location = new System.Drawing.Point(206, 114);
			this.txtNombre.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtNombre.Name = "txtNombre";
			this.txtNombre.Size = new System.Drawing.Size(148, 26);
			this.txtNombre.TabIndex = 8;
			// 
			// txtPrecio
			// 
			this.txtPrecio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
			this.txtPrecio.Location = new System.Drawing.Point(206, 174);
			this.txtPrecio.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtPrecio.Name = "txtPrecio";
			this.txtPrecio.Size = new System.Drawing.Size(148, 26);
			this.txtPrecio.TabIndex = 9;
			// 
			// txtStock
			// 
			this.txtStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
			this.txtStock.Location = new System.Drawing.Point(206, 229);
			this.txtStock.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtStock.Name = "txtStock";
			this.txtStock.Size = new System.Drawing.Size(148, 26);
			this.txtStock.TabIndex = 10;
			// 
			// Productos
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
			this.ClientSize = new System.Drawing.Size(687, 601);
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
			this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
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
		private System.Windows.Forms.ToolStripButton tsbEliminar;
		private System.Windows.Forms.ToolStripButton tsbConsultar;
		private System.Windows.Forms.ToolStripButton tsbAgregar;
		private System.Windows.Forms.ToolStrip toolStrip1;
		private System.Windows.Forms.DataGridView dgvProductos;
	}
}
