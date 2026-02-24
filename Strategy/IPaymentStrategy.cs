using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw6.Strategy
{
    public interface IPaymentStrategy
    {
        void Pay(decimal amount);
    }
}
