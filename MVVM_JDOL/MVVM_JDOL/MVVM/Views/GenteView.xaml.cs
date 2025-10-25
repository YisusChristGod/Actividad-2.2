using MVVM_JDOL.MVVM.ViewModels;

namespace MVVM_JDOL.MVVM.Views;

public partial class GenteView : ContentPage
{
	public GenteView()
	{
		InitializeComponent();

        BindingContext = new GenteViewModel();

    }
}