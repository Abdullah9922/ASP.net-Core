using System;
using System.Collections.Generic;
using System.Text;

namespace Factory_Pattern__Payment_System_
{
    public class PaypalPayment : IPayment
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid {amount} using PayPal.");
        }
    }
}
