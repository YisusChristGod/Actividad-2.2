using MVVM_JDOL.MVVM.ViewModels;

namespace MVVM_JDOL.MVVM.Views;

public partial class PersonView : ContentPage
{
	public PersonView()
	{
		InitializeComponent();

        BindingContext = new PersonViewModel();
    }
	
}