using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StackAndQueue
{
    public class Queue
    {
        private Node top;
        private Node bottom;

        public Queue() { }

        public void enqueue()
        {
            //create node
            Node n = createNode();

            //populate node
            n = populateNode(n);

            enqueue(n);
        }

        public void enqueue(Node n)
        {
            //special case empty queue
            if (top == null)
            {
                top = n;
                bottom = n;
            }
            else
            {
                bottom.prev = n;
                bottom = n;
            }

            lookAtTheQueue();
        }

        public void dequeue()
        {
            InputOutput inOut = new InputOutput();

            if (top != null)
            {
                inOut.showMessageToUser(top.getName() + " is being removed from the queue");
                if (top.prev == null)
                {
                    top = null;
                    bottom = null;
                }
                else
                    top = top.prev;
            }
            
            lookAtTheQueue();
        }

        private Node createNode()
        {
            return new Node();
        }

        private Node populateNode(Node n)
        {
            InputOutput inOut = new InputOutput();

            n.setName(inOut.obtainInfoFromUser("what name goes with this new node?"));

            return n;
        }

        private void lookAtTheQueue()
        {
            InputOutput inOut = new InputOutput();

            String outputString = "\n\nthe queue contains\n";

            if (top == null)
                outputString = "\n\nempty queue";
            else
            {
                Node temp = top;

                while (temp != null)
                {
                    outputString += temp.getName() + "\n";
                    temp = temp.prev;
                }
            }

            inOut.showMessageToUser(outputString);
        }
    }
}

