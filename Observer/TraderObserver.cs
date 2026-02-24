using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw6.Observer
{
    public class TraderObserver : IObserver
    {
        public void Update(decimal rate)
        {
            Console.WriteLine($"Трейдер получил новый курс: {rate}");
        }
    }
}
