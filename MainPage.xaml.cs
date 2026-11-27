using PromedioAcademico.ViewModels;

namespace PromedioAcademico
{
	public partial class MainPage : ContentPage
	{

		public MainPage()
		{
			InitializeComponent();

			BindingContext = new PromedioViewModel();
		}
	}
}
