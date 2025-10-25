using System.Security.Cryptography.X509Certificates;
using MVVM_JDOL.MVVM.ViewModels;

namespace MVVM_JDOL.MVVM.Views;

public partial class ComandosView : ContentPage
{
	public ComandosView()
	{
		InitializeComponent();

		BindingContext = new ComandosViewModel();


		
	}

  
}