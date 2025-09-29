using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StackAndQueue
{
    public class UseQueue
    {

        public UseQueue() 
        {

            InputOutput inOut = new InputOutput();
            Queue theQueue = new Queue();

            inOut.showMessageToUser("\n************************\n\nmanipulating the queue\n");

            theQueue.enqueue();
            theQueue.enqueue();
            theQueue.dequeue();
            theQueue.dequeue();
            theQueue.dequeue();
        }
    }
}
