/*
 * Creado por SharpDevelop.
 * Usuario: river
 * Fecha: 01/12/2026
 * Hora: 07:48 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Productos
{
	/// <summary>
	/// Description of Menu.
	/// </summary>
	public partial class Menu : Form
	{
		public Menu()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void SalirToolStripMenuItemClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
		
		void ProductosToolStripMenuItemClick(object sender, EventArgs e)
		{
			Productos p = new Productos();
			p.Show();
			this.Hide();
		}
	}
}
