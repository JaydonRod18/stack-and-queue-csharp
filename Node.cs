using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StackAndQueue
{
    public class Node
    {
        public Node prev;
        private String name;

        public Node() { }

        public bool setName(String s)
        {
            if(s!=null && s.Length>0)
            {
                name = s;
                return true;
            }
            return false;
        }

        public String getName() 
        { 
            return name; 
        }    
    }
}
