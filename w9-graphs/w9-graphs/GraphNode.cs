using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace w9_graphs
{
    public class GraphNode<T>
    {
        private T id;
        private LinkedList<T> adjList;

        public GraphNode(T id)
        {
            ID = id;
            adjList = new LinkedList<T>();
        }

        // set and get the data stored in the node 
        public T ID
        {
            set { id = value; }
            get { return id; }
        }
        public LinkedList<T> GetAdjList() { return adjList; }

        public void AddEdge(GraphNode<T> to)
        {
            adjList.AddLast(to.ID);
        }
    }

}
