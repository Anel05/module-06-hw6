using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw6.Observer
{
    public class MobileAppObserver : IObserver
    {
        public void Update(decimal rate)
        {
            Console.WriteLine($"Мобильное приложение обновило курс: {rate}");
        }
    }
}
