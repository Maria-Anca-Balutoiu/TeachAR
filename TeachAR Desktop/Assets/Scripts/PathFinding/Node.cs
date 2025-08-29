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
    public List<Connection> connections = new List<Connection>();

    //private static Node instance = null;

    //public static Node Instance { get { if (instance == null) { instance = new Node(); } return instance; } }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
