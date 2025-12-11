using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using MVVM_JDOL.MVVM.Views;


namespace MVVM_JDOL.MVVM.ViewModels
{
    public class ComandosViewModel
    {
        public ICommand ClickComand { get; }
            
        public ICommand SearchCommand { get; }

        public string SearchData { get; set;  }
        public ComandosViewModel()
        {
            ClickComand = new Command(() =>
            {
                App.Current.MainPage.DisplayAlert("Titulo", "Mensaje", "Aceptar");
            });

        }
        private void Alert()
        {
           
        }
    }

     
}
