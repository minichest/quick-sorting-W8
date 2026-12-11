using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace w9_graphs
{
    public class Graph<T> where T : IComparable
    {
        private LinkedList<GraphNode<T>> nodes;
        public Graph()
        {
            nodes = new LinkedList<GraphNode<T>>();
            counterEdges = 0;
        }
        public void AddNode(T id)
        {
            GraphNode<T> node = new GraphNode<T>(id);
            nodes.AddLast(node);
        }

        public GraphNode<T> GetNodeByID(T id)
        {
           if(nodes.Count > 0)
            {
                foreach (GraphNode<T> node in nodes)
                {
                    if (node.ID.CompareTo(id) == 0)
                    {
                        return node;
                    }
                }
            }
            return null;
        }

        public void AddEdge(T from, T to)
        {
            GraphNode<T> fromNode = GetNodeByID(from);
            GraphNode<T> toNode = GetNodeByID(to);

            if (fromNode == null || toNode == null)
            {
                Console.WriteLine("No Route");
                return;
            }
            else {
                fromNode.AddEdge(toNode);
                counterEdges++;
            }
        }

        public bool IsEmptyGraph() // check if the graph is empty (no node is present)
        public bool ContainsGraph(GraphNode<T> node) // check if node is present in the graph
        public bool IsAdjacent(GraphNode<T> from, GraphNode<T> to) // check if node ‘to’ is adjacent to ‘from’
        {
            foreach (GraphNode<T> n in nodes)
            {
                return nodes[from.ID].GetAdjList().Contains(to.ID);

            }
            return false;
        }
        public int NumNodesGraph() // returns the total number of nodes present in the graph
        {
            return nodes.Count;
        }

        public int NumEdgesGraph() // returns the total number of edges present in the graph
        {
            return counterEdges;
        }

    }

}
