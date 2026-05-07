using System;
namespace StrategyExample
{
    public interface IPaymentStrategy
    {
        void Pay(double amount);
    }
    public class CreditCardPayment : IPaymentStrategy
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Оплата {amount} руб. банковской картой.");
        }
    }
    public class PayPalPayment : IPaymentStrategy
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Оплата {amount} руб. через PayPal.");
        }
    }
    public class BitcoinPayment : IPaymentStrategy
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Оплата {amount} руб. с помощью Bitcoin.");
        }
    }
    public class PaymentProcessor
    {
        private IPaymentStrategy _strategy;
        public void SetPaymentStrategy(IPaymentStrategy strategy)
        {
            _strategy = strategy;
        }
        public void ProcessOrder(double amount)
        {
            if (_strategy == null)
            {
                Console.WriteLine("Ошибка: Способ оплаты не выбран!");
                return;
            }
            _strategy.Pay(amount);
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            PaymentProcessor processor = new PaymentProcessor();
            processor.SetPaymentStrategy(new CreditCardPayment());
            processor.ProcessOrder(1500.50);
            processor.SetPaymentStrategy(new PayPalPayment());
            processor.ProcessOrder(500.00);
            processor.SetPaymentStrategy(new BitcoinPayment());
            processor.ProcessOrder(0.0025);
            Console.ReadKey();
        }
    }
}
