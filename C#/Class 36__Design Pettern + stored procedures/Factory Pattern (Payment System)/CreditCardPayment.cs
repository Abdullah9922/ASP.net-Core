using System;
using System.Collections.Generic;
using System.Text;

namespace Factory_Pattern__Payment_System_
{
    public class CreditCardPayment : IPayment
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid {amount} using Credit Card.");
        }
    }
}
