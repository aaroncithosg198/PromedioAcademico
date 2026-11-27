using System.ComponentModel;
using System.Windows.Input;
using PromedioAcademico.Models;

namespace PromedioAcademico.ViewModels
{
	public class PromedioViewModel : INotifyPropertyChanged
	{
		private string cal1 = "";
		private string cal2 = "";
		private string cal3 = "";
		private string promedio = "";
		private string nivel = "";
		private string mensaje = "";

		public event PropertyChangedEventHandler PropertyChanged;

		public string Cal1
		{
			get => cal1;
			set
			{
				cal1 = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Cal1)));
			}
		}

		public string Cal2
		{
			get => cal2;
			set
			{
				cal2 = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Cal2)));
			}
		}

		public string Cal3
		{
			get => cal3;
			set
			{
				cal3 = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Cal3)));
			}
		}

		public string Promedio
		{
			get => promedio;
			set
			{
				promedio = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Promedio)));
			}
		}

		public string Nivel
		{
			get => nivel;
			set
			{
				nivel = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Nivel)));
			}
		}

		public string Mensaje
		{
			get => mensaje;
			set
			{
				mensaje = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Mensaje)));
			}
		}

		public ICommand CalcularCommand { get; }

		public PromedioViewModel()
		{
			CalcularCommand = new Command(Calcular);
		}

		private void Calcular()
		{
			if (!double.TryParse(Cal1, out double n1) ||
				!double.TryParse(Cal2, out double n2) ||
				!double.TryParse(Cal3, out double n3))
			{
				Mensaje = "Ingresa las 3 calificaciones correctamente.";
				Promedio = "";
				Nivel = "";
				return;
			}

			if (n1 < 0 || n1 > 10 || n2 < 0 || n2 > 10 ||
				n3 < 0 || n3 > 10)
			{
				Mensaje = "Las calificaciones deben estar entre 0 y 10.";
				Promedio = "";
				Nivel = "";
				return;
			}

			PromedioModel modelo = new PromedioModel();
			double resultado = modelo.CalcularPromedio(n1, n2, n3);

			Promedio = resultado.ToString("F2");
			Mensaje = "";

			if (resultado < 7)
				Nivel = "No acreditado";
			else if (resultado < 8)
				Nivel = "Suficiente";
			else if (resultado < 9)
				Nivel = "Bueno";
			else
				Nivel = "Excelente";
		}
	}
}