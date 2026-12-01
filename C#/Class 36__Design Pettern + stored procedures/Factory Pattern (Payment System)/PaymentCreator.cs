using System;
using System.Collections.Generic;
using System.Text;

namespace Factory_Pattern__Payment_System_
{
    public abstract class PaymentCreator
    {
        public abstract IPayment CreatePayment();

        public void ProcessPayment(decimal amount)
        {
            IPayment payment = CreatePayment();
            payment.Pay(amount);
        }
    }
}
