using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw6.Observer
{
    public interface IObserver
    {
        void Update(decimal rate);
    }
}
