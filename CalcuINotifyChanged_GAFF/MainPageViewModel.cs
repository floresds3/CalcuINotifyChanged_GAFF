using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CalcuINotifyChanged_GAFF
{
    [AddINotifyPropertyChangedInterface]
    internal class MainPageViewModel
    {
        public int Num1 { get; set; }
        public int Num2 { get; set; }
        public int Resultado { get; set; }

        public ICommand SumarCommand => 
            new Command(() =>
            {
                Resultado = Num1 + Num2;
            });
    }
}
