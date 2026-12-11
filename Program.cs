
using System;
using System.Collections.Generic;

// Abstract Base Class
abstract class PaymentProcessor
{
    protected decimal Amount { get; set; }

    public PaymentProcessor(decimal amount)
    {
        Amount = amount;
    }

    public abstract void ProcessPayment();

    public void PrintReceipt()
    {
        Console.WriteLine("Payment Amount: Rs." + Amount);
        Console.WriteLine("Receipt Generated Successfully");
        Console.WriteLine("-----------------------------");
    }
}

// Credit Card Payment
class CreditCardProcessor : PaymentProcessor
{
    public CreditCardProcessor(decimal amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("Credit Card Payment Processing...");
        Console.WriteLine("Credit Card Payment Successful!");
    }
}

// PayPal Payment
class PayPalProcessor : PaymentProcessor
{
    public PayPalProcessor(decimal amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("PayPal Payment Processing...");
        Console.WriteLine("PayPal Payment Successful!");
    }
}

// Main Program
class Program
{
    static void Main(string[] args)
    {
        List<PaymentProcessor> payments = new List<PaymentProcessor>();

        payments.Add(new CreditCardProcessor(2500));
        payments.Add(new PayPalProcessor(1500));

        for (int i = 0; i < payments.Count; i++)
        {
            payments[i].ProcessPayment();
            payments[i].PrintReceipt();
        }

        Console.ReadLine();
    }
}
