using Facturacion.Adapters;
using Facturacion.Business;
using Facturacion.Legacy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Facturacion
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("=== Sistema de Facturación Integrado ===");

			SistemaFacturacionViejo sistemaAntiguo = new SistemaFacturacionViejo();
			IFacturaModerna adaptador = new FacturaAdapter(sistemaAntiguo);

			EjecutarProceso(adaptador, "Adrian Cardoza", 150.75);
			EjecutarProceso(adaptador, "Distribuidora Central", 2500.00);

			Console.WriteLine("\nProceso finalizado. Presione cualquier tecla para salir.");
			Console.ReadKey();
		}

		static void EjecutarProceso(IFacturaModerna sistema, string cliente, double total)
		{
			sistema.ProcesarFactura(cliente, total);
		}
	}
}
