using MVVM_JDOL.MVVM.Views;
namespace MVVM_JDOL
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new ComandosView();
        }
    }
}
