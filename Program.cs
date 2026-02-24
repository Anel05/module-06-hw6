using hw6.Observer;
using hw6.Strategy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw6
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("ПАТТЕРН STRATEGY\n");

            RunStrategyDemo();

            Console.WriteLine("\n=======================================\n");

            Console.WriteLine("ПАТТЕРН OBSERVER\n");

            RunObserverDemo();

            Console.WriteLine("\nРабота программы завершена.");
            Console.ReadKey();
        }

        // STRATEGY 

        static void RunStrategyDemo()
        {
            PaymentContext context = new PaymentContext();

            Console.Write("Введите сумму оплаты: ");
            decimal amount = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Выберите способ оплаты:");
            Console.WriteLine("1 - Банковская карта");
            Console.WriteLine("2 - PayPal");
            Console.WriteLine("3 - Криптовалюта");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Введите номер карты: ");
                    string card = Console.ReadLine();
                    context.SetStrategy(new CreditCardPayment(card));
                    break;

                case "2":
                    Console.Write("Введите email PayPal: ");
                    string email = Console.ReadLine();
                    context.SetStrategy(new PayPalPayment(email));
                    break;

                case "3":
                    Console.Write("Введите адрес криптокошелька: ");
                    string wallet = Console.ReadLine();
                    context.SetStrategy(new CryptoPayment(wallet));
                    break;

                default:
                    Console.WriteLine("Неверный выбор. Оплата отменена.");
                    return;
            }

            context.ExecutePayment(amount);
        }

        // OBSERVER 

        static void RunObserverDemo()
        {
            CurrencyExchange exchange = new CurrencyExchange();

            IObserver trader = new TraderObserver();
            IObserver bank = new BankObserver();
            IObserver mobileApp = new MobileAppObserver();

            exchange.Attach(trader);
            exchange.Attach(bank);
            exchange.Attach(mobileApp);

            Console.Write("Введите новый курс валюты: ");
            decimal rate = decimal.Parse(Console.ReadLine());

            exchange.Rate = rate;

            Console.WriteLine("\nУдаляем мобильное приложение из подписчиков...");
            exchange.Detach(mobileApp);

            Console.Write("Введите новый курс валюты: ");
            rate = decimal.Parse(Console.ReadLine());

            exchange.Rate = rate;
        }
    }
}
