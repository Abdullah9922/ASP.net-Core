using Factory_Pettern__Send_Notification_;


// Client
INotification notification = NotificationFactory.CreateNotification("sms");
notification.Send();


INotification notification2 = NotificationFactory.CreateNotification("email");
notification2.Send();
