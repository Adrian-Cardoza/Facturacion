using Facturacion.Business;
using Facturacion.Legacy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Facturacion.Adapters
{
	public class FacturaAdapter : IFacturaModerna
	{
		private readonly SistemaFacturacionViejo _sistemaViejo;

		public FacturaAdapter(SistemaFacturacionViejo sistemaViejo)
		{
			_sistemaViejo = sistemaViejo;
		}

		public void ProcesarFactura(string cliente, double monto)
		{
			_sistemaViejo.RealizarCobroAntiguo(monto, cliente);
		}
	}
}
