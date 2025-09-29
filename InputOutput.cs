using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StackAndQueue
{
    public class InputOutput
    {
        public InputOutput() { }

        public void showMessageToUser(String message)
        {
            Console.WriteLine(message);
        }

        public String obtainInfoFromUser(String message)
        {
            Console.Write(message + "  ");
            return Console.ReadLine();
        }
    }
}
