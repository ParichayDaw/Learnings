using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prac.codingFeatures
{
    public interface INotificationAction
    {
        void ActOnNotification(string message);
    }
    class simple
    {
        INotificationAction task = null;
        public void notify(INotificationAction at, string messages)
        { 
            task = at;
            task.ActOnNotification(messages);
        }
    }
    public class PropertyInjection : INotificationAction
    {
        public void ActOnNotification(string message)
        {
            Console.WriteLine("Click in the bell icon for :- ");
        }
    }
}
