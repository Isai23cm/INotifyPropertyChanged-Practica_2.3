using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using PropertyChanged;

namespace CalcuNotifyChange
{
    [AddINotifyPropertyChangedInterface]
    internal class MainPageViewModel
    {
        public int num1 { get; set; }
        public int num2 { get; set; }
        public int result { get; set; }

        public ICommand SumaCommand =>
            new Command(o =>
            {
                result = num1 + num2;
            });
    }
}
