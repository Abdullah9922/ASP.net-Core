using System;
using System.Collections.Generic;
using System.Text;

namespace Factory_Pattern__Payment_System_
{
    public interface IPayment
    {
        void Pay(decimal amount);
    }
}
