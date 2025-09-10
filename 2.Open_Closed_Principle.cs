using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//Changing this class every time a new notification type is added violates OCP
namespace solidprinciples
{
 public class NotificationService
    {
        public void Send(string message,string type)
        {
            if(type=="Email")
            {
                Console.WriteLine("Sending Email: " + message);
            }
            else if (type == "SMS")
            {
                // send sms
                Console.WriteLine("Sending SMS: " + message);
            }
        }
    }
}
