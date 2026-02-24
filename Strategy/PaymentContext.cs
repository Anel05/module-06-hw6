using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw6.Strategy
{
    public class PaymentContext
    {
        private IPaymentStrategy _paymentStrategy;

        public void SetStrategy(IPaymentStrategy paymentStrategy)
        {
            _paymentStrategy = paymentStrategy;
        }

        public void ExecutePayment(decimal amount)
        {
            if (_paymentStrategy == null)
            {
                throw new InvalidOperationException("Стратегия оплаты не выбрана.");
            }

            _paymentStrategy.Pay(amount);
        }
    }
}
