using System;
using System.Collections.Generic;
using System.Text;

namespace PromedioAcademico.Models
{
	public class PromedioModel
	{
		public double CalcularPromedio(double cal1, double cal2, double cal3)
		{
			return (cal1 + cal2 + cal3) / 3;
		}
	}
}
