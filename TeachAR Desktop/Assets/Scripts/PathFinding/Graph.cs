using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEditor.MemoryProfiler;
using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.UIElements;

public class Graph : BuildingEntity
{
    public int nodeNumber = 0;
    public int edgeNumber = 0;
    public List<Node> graphList = new List<Node>();

    public void CreateGraph()
    {
        foreach (Edge edge in ApplicationManager.Instance.edges)
        {
            int positionOne = FindNode(edge.positionOne, edge.floorOne);
            int positionTwo = FindNode(edge.positionTwo, edge.floorTwo);
           
            if (positionOne != -1 && positionTwo != -1)
            {
                if (FindEdge(graphList[positionOne], edge.positionTwo, edge.floorTwo) == false)
                {
                    AddEdge(positionOne, positionTwo);
                }

                if (FindEdge(graphList[positionTwo], edge.positionOne, edge.floorOne) == false)
                {
                    AddEdge(positionTwo, positionOne);
                }
            }
        }
    }

    public int FindNode(Vector2 position, int floor)
    {
        int found = -1;

        for (int i = 0; i < graphList.Count; i++)
        {
            if (position == graphList[i].position && floor == graphList[i].floor)
            {
                found = i;
                break;
            }
        }

        return found;
    }

    public int AddNode(Vector2 position, string name, int floor)
    {
        if (FindNode(position, floor) == -1)
        {
            Node node = new Node();
            node.id = nodeNumber;
            node.name = name;
            node.position = position;
            node.floor = floor;
            node.connections = new List<Node.Connection>();
            graphList.Add(node);
            nodeNumber += 1;

            return node.id;
        }

        return -1;
    }

    public void DeleteNode(Vector2 position, int floor)
    {
        int index = FindNode(position, floor);

        if (index != -1)
        {
            graphList[index].connections.Clear();
            graphList.RemoveAt(index);
        }
    }

    public bool FindEdge(Node node, Vector2 position, int floor)
    {
        for (int i = 0; i < node.connections.Count; i++)
        {
            if (graphList[node.connections[i].id].position == position && graphList[node.connections[i].id].floor == floor)
            {
                return true;
            }
        }

        return false;
    }

    public void AddEdge(int id1, int id2)
    {
        Node.Connection connection = new Node.Connection();
        connection.id = id2;

        if (graphList[id1].name.StartsWith("Stairs") && graphList[id2].name.StartsWith("Stairs") && graphList[id1].floor != graphList[id2].floor)
        {
            connection.score = Math.Abs(graphList[id1].floor - graphList[id2].floor);
        }
        else
        {
            if (graphList[id1].name.StartsWith("Elevator") && graphList[id2].name.StartsWith("Elevator") && graphList[id1].floor != graphList[id2].floor)
            {
                connection.score = 0.0f;
            }
            else
            {
                //connection.score = Vector2.Distance(graphList[id1].position, graphList[id2].position);
            }
        }

        graphList[id1].connections.Add(connection);
        //PrintGraph();
    }

    public void DestroyGraph()
    {
        for (int i = 0; i < graphList.Count; i++)
        {
            graphList[i].connections.Clear();
        }

        graphList.Clear();
        nodeNumber = 0;
    }

    public int ConnectedComponents()
    {
        int connectedComponents = 0;
        bool[] visited = new bool[graphList.Count];

        for (int i = 0; i < graphList.Count; i++)
        {
            visited[i] = false;
        }

        for (int i = 0; i < graphList.Count; i++)
        {
            if (visited[i] == false)
            {
                DFS(i, visited);

                //if (graphList[i].floor == FloorList.Instance.edit)
                {
                    connectedComponents += 1;
                }
            }
        }
        
        return connectedComponents;
    }

    public void DFS(int id, bool[] visited)
    {
        visited[id] = true;

        foreach (Node.Connection x in graphList[id].connections)
        {
            if (visited[x.id] == false)
            {
                DFS(x.id, visited);
            }
        }
    }

    int MinDistance(float[] distances, bool[] visited)
    {
        float min = float.MaxValue;
        int min_index = -1;

        for (int i = 0; i < graphList.Count; i++)
        {
            if (visited[i] == false && distances[i] <= min)
            {
                min = distances[i];
                min_index = i;
            }
        }

        return min_index;
    }

    public void Dijkstra(int source, int destination, bool test)
    {
        int[] parents = new int[graphList.Count];
        float[] distances = new float[graphList.Count];
        bool[] visited = new bool[graphList.Count];

        for (int i = 0; i < graphList.Count; i++)
        {
            parents[i] = -1;
            visited[i] = false;
            distances[i] = float.MaxValue;
        }

        distances[source] = 0.0f;

        for (int i = 0; i < graphList.Count; i++)
        {
            int minIndex = MinDistance(distances, visited);
            visited[minIndex] = true;

            for (int j = 0; j < graphList[minIndex].connections.Count; j++)
            {
                if (!visited[graphList[minIndex].connections[j].id] && distances[minIndex] != float.MaxValue && 
                    distances[minIndex] + graphList[minIndex].connections[j].score < distances[graphList[minIndex].connections[j].id])
                {
                    distances[graphList[minIndex].connections[j].id] = distances[minIndex] + graphList[minIndex].connections[j].score;
                    parents[graphList[minIndex].connections[j].id] = minIndex;
                }
            }
        }

        if (test == true)
        {
            PrintDistances(distances, parents);
            PrintPath(destination, parents);
        }
    }

    public void PrintPath(int current, int[] parents)
    {
        if (current == -1)
        {
            return;
        }

        PrintPath(parents[current], parents);
        Debug.Log(current);
    }

    public void PrintDistances(float[] distances, int[] parents)
    {
        Debug.Log("Node Parent Distance");
        
        for (int i = 0; i < graphList.Count; i++)
        {
            Debug.Log(string.Format("{0} {1} {2}", graphList[i].id, parents[i], distances[i]));
        }


    }

    public void PrintGraph()
    {
        for (int i = 0; i < graphList.Count; i++)
        {
            Debug.Log(string.Format("{0} - {1} {2} {3}", graphList[i].id, graphList[i].name, graphList[i].position, graphList[i].floor));

            for (int j = 0; j < graphList[i].connections.Count; j++)
            {
                Debug.Log(string.Format("{0} - {1}", graphList[i].connections[j].id, graphList[i].connections[j].score));
            }
        }
    }

    public override void ConvertToRealBuilding() { }

    public override void UpdateGameObject(Vector2 position) { }

    public override void DeleteBuilding() { }
}
