using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Facturacion.Business
{
	public interface IFacturaModerna
	{
		void ProcesarFactura(string cliente, double monto);
	}
}
