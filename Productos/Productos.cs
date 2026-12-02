/*
 * Creado por SharpDevelop.
 * Usuario: river
 * Fecha: 01/12/2026
 * Hora: 07:54 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Productos
{
	/// <summary>
	/// Description of Productos.
	/// </summary>
	public partial class Productos : Form
	{
		List<clslista> miLista = new List<clslista>();
		public Productos()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		private bool ValidarCodigo()
		{
			int codigo;
			if (!int.TryParse(txtCodigo.Text, out codigo))
			{
				erpError.SetError(txtCodigo, "Debe ingresar un valor numérico.");
				txtCodigo.Clear();
				txtCodigo.Focus();
				return false;
			}
			else
			{
				erpError.SetError(txtCodigo, "");
				return true;
			}
		}
		
		private bool ValidarNombre()
		{
			if (string.IsNullOrEmpty(txtNombre.Text))
			{
				erpError.SetError(txtNombre, "Debe ingresar un nombre.");
				return false;
			}
			else
			{
				erpError.SetError(txtNombre, "");
				return true;
			}
		}
		
		private bool ValidarPrecio()
		{
			double precio;
			if (!double.TryParse(txtPrecio.Text, out precio))
			{
				erpError.SetError(txtPrecio, "Debe ingresar un valor numérico.");
				txtPrecio.Clear();
				txtPrecio.Focus();
				return false;
			}
			else
			{
				erpError.SetError(txtPrecio, "");
				return true;
			}
		}
		
		private bool ValidarStock()
		{
			int stock;
			if (!int.TryParse(txtStock.Text, out stock))
			{
				erpError.SetError(txtStock, "Debe ingresar un valor numérico.");
				txtStock.Clear();
				txtStock.Focus();
				return false;
			}
			else
			{
				erpError.SetError(txtStock, "");
				return true;
			}
		}
		
		//Metodo para validar productos con el mismo nombre
		private bool Existe(string Codigo)
		{
			foreach (clslista miProducto in miLista)
			{
				if (miProducto.Codigo.ToString() == Codigo)
					return true;
			}
			return false;
		}
		
		void TsbSalirClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
		
		void MainFormLoad(object sender, EventArgs e)
		{
			tsbConsultar.Enabled = false;
			tsbEliminar.Enabled = false;
		}
		
		private clslista GetCodigo(string nombre)
		{
			return miLista.Find(producto => producto.Codigo.ToString() == nombre);
		}
		
		void TsbAgregarClick(object sender, EventArgs e)
		{
			if (ValidarCodigo() == false) return;
			if (ValidarNombre() == false) return;
			if (ValidarPrecio() == false) return;
			if (ValidarStock() == false) return;
			if (Existe(txtCodigo.Text))
			{
				erpError.SetError(txtCodigo, "Ya existe este producto.");
				LimpiarControles();
				txtCodigo.Focus();
				return;
			}
			erpError.SetError(txtCodigo, "");
			//Aqui mandamos llamar a la clase clslista para crear el producto
			clslista miProducto = new clslista(int.Parse(txtCodigo.Text), txtNombre.Text, double.Parse(txtPrecio.Text), int.Parse(txtStock.Text));
			//La guardamos en nuestra List común
			miLista.Add(miProducto);
			//Refrescamos manualmente el DataGridView para que
			dgvProductos.DataSource = null;
			dgvProductos.DataSource = miLista;
			LimpiarControles();
			txtNombre.Focus();
			tsbConsultar.Enabled = true;
		}
		
		void TsbLimpiarClick(object sender, EventArgs e)
		{
			txtCodigo.Clear();
			txtNombre.Clear();
			txtPrecio.Clear();
			txtStock.Clear();
		}
		
		void LimpiarControles()
		{
			txtCodigo.Clear();
			txtNombre.Clear();
			txtPrecio.Clear();
			txtStock.Clear();
		}
		
		void TsbConsultarClick(object sender, EventArgs e)
		{
			if (ValidarCodigo() == false) return;
			clslista miProducto = GetCodigo(txtCodigo.Text);
			if (miProducto == null)
			{
				erpError.SetError(txtCodigo, "El producto no existe.");
				LimpiarControles();
				txtCodigo.Focus();
			}
			else
			{
				erpError.SetError(txtNombre,"");
				txtCodigo.Text = miProducto.Codigo.ToString();
				txtNombre.Text = miProducto.Nombre;
				txtPrecio.Text = miProducto.Precio.ToString();
				txtStock.Text = miProducto.Stock.ToString();
				tsbEliminar.Enabled = true;
			}
		}
		
		void TsbEliminarClick(object sender, EventArgs e)
		{
			if (txtCodigo.Text == "")
			{
				erpError.SetError(txtCodigo, "Debe consultar el producto.");
				LimpiarControles();
				txtCodigo.Focus();
				tsbEliminar.Enabled = false;
				return;
			}
			else
			{
				erpError.SetError(txtCodigo, "");
				DialogResult respuesta = MessageBox.Show("¿Estás seguro de eliminar?", "Confirmación.", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (respuesta == DialogResult.Yes)
				{
					clslista productoEliminar = miLista.Find(m => m.Codigo.ToString() == txtCodigo.Text);
					if (productoEliminar != null)
					{
						miLista.Remove(productoEliminar);
						dgvProductos.DataSource = null;
						dgvProductos.DataSource = miLista;
						LimpiarControles();
						tsbEliminar.Enabled = false;
					}
				}
			}
		}
	}
}
