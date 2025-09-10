using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solidprinciples
{


    public  abstract class  Notification
    {
        public abstract void Send(string message);
    }
    public class EmailNotification:Notification
    {
        public override void Send(string message)
        {
            Console.WriteLine("sending Email", message);
        }
    }
    public class SmsNotification : Notification
    {
        public override void Send(string message)
        {
            Console.WriteLine("sending SMS", message);
        }
    }

    class OCPusage
    {


        public static void Main()
        {
            Notification email = new EmailNotification();
            Notification sms = new SmsNotification();

            Console.WriteLine("Enter message to send:");
            string message = Console.ReadLine();

            // Send notification directly without a service class
            email.Send(message);
            sms.Send(message);
        }

    }
}
