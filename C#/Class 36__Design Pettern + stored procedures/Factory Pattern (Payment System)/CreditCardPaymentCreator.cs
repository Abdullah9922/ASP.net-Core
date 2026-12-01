using System;
using System.Collections.Generic;
using System.Text;

namespace Factory_Pattern__Payment_System_
{
    public class CreditCardPaymentCreator : PaymentCreator
    {
        public override IPayment CreatePayment()
        {
            return new CreditCardPayment();
        }
    }
}
