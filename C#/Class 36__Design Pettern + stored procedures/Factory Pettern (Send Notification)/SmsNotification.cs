using System;
using System.Collections.Generic;
using System.Text;

namespace Factory_Pettern__Send_Notification_
{
    public class SmsNotification : INotification
    {
        // Concrete Product 2
        public void Send()
        {
            Console.WriteLine("SMS....");
        }
    }
}
