using System;
using System.Collections.Generic;
using System.Text;

namespace Factory_Pettern__Send_Notification_
{
    public class EmailNotification : INotification
    {
        // Concrete Product 1
        public void Send()
        {
            Console.WriteLine("Email...");
        }
    }
}
