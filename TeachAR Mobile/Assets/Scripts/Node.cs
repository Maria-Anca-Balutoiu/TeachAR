using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Node
{
    public class Connection
    {
        public int id;
        public float score;
    }

    public int id;
    public string name;
    public Vector2 position;
    public int floor;
    public float length;
    public GameObject mesh;
    public List<Connection> connections = new List<Connection>();
}
