using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StackAndQueue
{

    public class Stack
    {
        private Node top = null;

        public Stack() { }

        public void push()
        {
            Node newNode = createNode();
            newNode = populateNode(newNode);

            push(newNode);
        }

        public void push(Node newNode)
        {
            //special case - stack is empty
            if (top == null)
                top = newNode;
            else
            {
                newNode.prev = top;
                top = newNode;
            }

            lookAtTheStack();
        }

        public void pop()
        {
            InputOutput inOut = new InputOutput();

            if(top!=null)
            {
                inOut.showMessageToUser(top.getName() + " is being removed from the stack");
                top = top.prev;
            }
            else
                inOut.showMessageToUser("the stack is empty");
         
            lookAtTheStack();
        }

        public void peek()
        {
            InputOutput inOut = new InputOutput();

            if (top == null)
            {
                inOut.showMessageToUser("the stack is empty");
            }

          //  inOut.showMessageToUser(top.getName() + " is at the top of the stack");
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

        private void lookAtTheStack()
        {
            InputOutput inOut = new InputOutput();

            String outputString = "\n\nthe stack contains\n";
            if (top == null)
                outputString = "\n\nempty stack";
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
