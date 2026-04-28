using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Facturacion.Legacy
{
	public class SistemaFacturacionViejo
	{
		public void RealizarCobroAntiguo(double cantidad, string nombreCliente)
		{
			Console.WriteLine($"[Sistema Legado] Cobrando ${cantidad} al registro: {nombreCliente.ToUpper()}");
			Console.WriteLine("[Sistema Legado] Registro guardado en formato .DAT antiguo.");
		}
	}
}
