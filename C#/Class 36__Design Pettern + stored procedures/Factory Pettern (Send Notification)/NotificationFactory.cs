using System;
using System.Collections.Generic;
using System.Text;

namespace Factory_Pettern__Send_Notification_
{
    public class NotificationFactory
    {
        public static INotification CreateNotification(string type)
        {
            if(type == "email")
                return new EmailNotification();
            else if (type == "sms")
                return new SmsNotification();
            throw new ArgumentException("Invalid notification type");
        }
    }
}
