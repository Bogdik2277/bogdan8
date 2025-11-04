using System;

namespace CafeOrders
{
    public interface IBeverage
    {
        double GetCost();
        string GetDescription();
    }

    public class Coffee : IBeverage
    {
        public double GetCost() => 50.0;
        public string GetDescription() => "Coffee";
    }

    public abstract class BeverageDecorator : IBeverage
    {
        protected IBeverage _beverage;
        public BeverageDecorator(IBeverage beverage) => _beverage = beverage;
        public virtual double GetCost() => _beverage.GetCost();
        public virtual string GetDescription() => _beverage.GetDescription();
    }

    public class MilkDecorator : BeverageDecorator
    {
        public MilkDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 10.0;
        public override string GetDescription() => base.GetDescription() + ", Milk";
    }

    public class SugarDecorator : BeverageDecorator
    {
        public SugarDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 5.0;
        public override string GetDescription() => base.GetDescription() + ", Sugar";
    }

    public class ChocolateDecorator : BeverageDecorator
    {
        public ChocolateDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 15.0;
        public override string GetDescription() => base.GetDescription() + ", Chocolate";
    }

    public class VanillaDecorator : BeverageDecorator
    {
        public VanillaDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 12.0;
        public override string GetDescription() => base.GetDescription() + ", Vanilla";
    }

    public class CinnamonDecorator : BeverageDecorator
    {
        public CinnamonDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 8.0;
        public override string GetDescription() => base.GetDescription() + ", Cinnamon";
    }

    public interface IPaymentProcessor
    {
        void ProcessPayment(double amount);
        void RefundPayment(double amount);
    }

    public class InternalPaymentProcessor : IPaymentProcessor
    {
        public void ProcessPayment(double amount) => Console.WriteLine($"Processing payment of {amount} via internal system.");
        public void RefundPayment(double amount) => Console.WriteLine($"Refunding payment of {amount} via internal system.");
    }

    public class ExternalPaymentSystemA
    {
        public void MakePayment(double amount) => Console.WriteLine($"Making payment of {amount} via Kaspi Bank.");
        public void MakeRefund(double amount) => Console.WriteLine($"Refunding {amount} via Kaspi Bank.");
    }

    public class ExternalPaymentSystemB
    {
        public void SendPayment(double amount) => Console.WriteLine($"Sending payment of {amount} via Halyk Bank.");
        public void ProcessRefund(double amount) => Console.WriteLine($"Refunding {amount} via Halyk Bank.");
    }

    public class PaymentAdapterA : IPaymentProcessor
    {
        private ExternalPaymentSystemA _externalSystemA;
        public PaymentAdapterA(ExternalPaymentSystemA externalSystemA) => _externalSystemA = externalSystemA;
        public void ProcessPayment(double amount) => _externalSystemA.MakePayment(amount);
        public void RefundPayment(double amount) => _externalSystemA.MakeRefund(amount);
    }

    public class PaymentAdapterB : IPaymentProcessor
    {
        private ExternalPaymentSystemB _externalSystemB;
        public PaymentAdapterB(ExternalPaymentSystemB externalSystemB) => _externalSystemB = externalSystemB;
        public void ProcessPayment(double amount) => _externalSystemB.SendPayment(amount);
        public void RefundPayment(double amount) => _externalSystemB.ProcessRefund(amount);
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== ДЕКОРАТОР ===");
            IBeverage beverage = new Coffee();
            beverage = new MilkDecorator(beverage);
            beverage = new SugarDecorator(beverage);
            beverage = new ChocolateDecorator(beverage);
            beverage = new VanillaDecorator(beverage);
            beverage = new CinnamonDecorator(beverage);
            Console.WriteLine($"Ваш напиток: {beverage.GetDescription()}");
            Console.WriteLine($"Итоговая стоимость: {beverage.GetCost()} тг\n");

            Console.WriteLine("=== АДАПТЕР ===");
            Console.Write("Выберите способ оплаты (1 - Kaspi Bank, 2 - Halyk Bank): ");
            string choice = Console.ReadLine();

            IPaymentProcessor processor = choice switch
            {
                "1" => new PaymentAdapterA(new ExternalPaymentSystemA()),
                "2" => new PaymentAdapterB(new ExternalPaymentSystemB()),
                _ => new InternalPaymentProcessor()
            };

            processor.ProcessPayment(beverage.GetCost());
            processor.RefundPayment(beverage.GetCost() / 2);
        }
    }
}
