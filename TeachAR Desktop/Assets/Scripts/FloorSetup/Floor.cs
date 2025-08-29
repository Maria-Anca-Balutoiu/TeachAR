using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class Floor : MonoBehaviour
{
    public string id;
    public int level { get; set; }
    public float height { get; set; }
    public float dimensionWidth { get; set; }
    public float dimensionHeight { get; set; }
    public Vector3 mapPosition { get; set; }
    public Quaternion mapRotation { get; set; }

    public Vector3 anchor { get; set; }
    public  Texture2D map { get; set; }

    public string mapPath { get; set; }


    public bool edit;

    public GameObject viewPanel;
    public GameObject editPanel;

    public List<Junction> junctions = new List<Junction>();
    public List<Wall> walls = new List<Wall>();
    public List<Door> doors = new List<Door>();
    public List<Window> windows = new List<Window>();
    public List<Line> lines = new List<Line>();
    public List<Edge> edges = new List<Edge>();
    public List<ItemCategory> items = new List<ItemCategory>();

    public Graph graph = new Graph();

    // Start is called before the first frame update
    void Start()
    {
        level = 0;
        height = 2.5f;
        anchor = new Vector3(125, -80, 0);
        map = null;
        dimensionWidth = 10.1f;
        dimensionHeight = 7.9f;
        mapPosition = new Vector3(0, 0, 0);
        mapRotation = new Quaternion(0, 0, 0, 1);
        mapPath = "";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
