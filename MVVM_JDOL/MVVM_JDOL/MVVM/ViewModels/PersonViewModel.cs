using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MVVM_JDOL.MVVM.Models;
using MVVM_JDOL.MVVM.ViewModels;

namespace MVVM_JDOL.MVVM.ViewModels
{
    internal class PersonViewModel
    {
        public Person Person { get; set; }

        public PersonViewModel()
        {
            Person = new Person
            {
                Name = "Mariana",
                Age = 18,
                Married = true,
                Birthday = new DateTime(2006, 11, 30),
                Weight = 70,
                LunchTime = new TimeSpan(10,4,0)

            };
        }
    }
}
