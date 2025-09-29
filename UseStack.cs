using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StackAndQueue
{
    public class UseStack
    {
        public UseStack()
        {
            InputOutput inOut = new InputOutput();
            Stack theStack = new Stack();

            inOut.showMessageToUser("manipulating the stack\n");

            theStack.push();
            theStack.push();
            theStack.pop();
            theStack.pop();
            theStack.pop();

        }
    }
}
