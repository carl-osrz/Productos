/*
 * Creado por SharpDevelop.
 * Usuario: river
 * Fecha: 02/12/2026
 * Hora: 07:21 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Productos
{
	/// <summary>
	/// Description of clslista.
	/// </summary>
	public class clslista
	{
		//Propiedades del producto
		public int Codigo {get; set;}
		public string Nombre{get; set;}
		public double Precio {get; set;}
		public int Stock {get; set;}
		public clslista(int codigo, string nombre, double precio, int stock)
		{
			Codigo = codigo;
			Nombre = nombre;
			Precio = precio;
			Stock = stock;
		}
	}
}
