using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw6.Strategy
{
    public class CryptoPayment : IPaymentStrategy
    {
        private string _walletAddress;

        public CryptoPayment(string walletAddress)
        {
            _walletAddress = walletAddress;
        }

        public void Pay(decimal amount)
        {
            Console.WriteLine($"Оплата {amount}₸ криптовалютой с кошелька {_walletAddress}");
        }
    }
}
