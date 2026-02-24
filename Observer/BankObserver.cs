using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw6.Observer
{
    public class BankObserver : IObserver
    {
        public void Update(decimal rate)
        {
            Console.WriteLine($"Банк пересчитал внутренние ставки по курсу: {rate}");
        }
    }
}
