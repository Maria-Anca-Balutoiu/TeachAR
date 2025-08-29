using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using SimpleFileBrowser;
using System;
using UnityEngine.Networking;
using UnityEngine.Video;
using Dummiesman;
using MongoDB.Bson;
using System.IO;

public class FloorList : MonoBehaviour
{
    public GameObject canvasFloorList;
    public GameObject floorView;
    public GameObject floorEdit;
    public GameObject interestPointPanel;
    public GameObject stairsPanel;
    public GameObject elevatorsPanel;
    public GameObject doorsPanel;
    public GameObject windowsPanel;
    public GameObject canvasWindowsList;
    public GameObject canvasInterestPointList;
    public GameObject canvasStairsList;
    public GameObject canvasElevatorsList;
    public GameObject canvasDoorsList;
    public GameObject ground;
    public GameObject tempBars;
    public GameObject objectMenu;
    public GameObject interestsMenu;
    public GameObject stairsMenu;
    public GameObject elevatorMenu;
    public GameObject doorMenu;
    public GameObject windowMenu;
    public GameObject infoPointMenu;
    public GameObject imagePrefab;
    public GameObject imagePanel;
    public GameObject model3DPanel;

    public Camera camera3DModel;

    public static FloorList Instance;

    public List<Floor> floors = new List<Floor>();

    /* Current floor index */
    public int edit;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    /* === OK === */
    void Start()
    {
        /* Hide floor UI settings */
        tempBars.SetActive(false);
        objectMenu.SetActive(false);

        /* No floor selected */
        edit = -1;
    }

    /* === OK === */
    public void ResetMap(int previous, int current)
    {
        /* If no floor was previously selected */
        if (previous == -1)
        {
            previous = current;
        }

        /* Delete interest points list */
        for (int i = 0; i < interestsMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").childCount; i++)
        {
            Destroy(interestsMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").GetChild(i).gameObject);
        }

        /* Delete stairs list */
        for (int i = 0; i < stairsMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").childCount; i++)
        {
            Destroy(stairsMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").GetChild(i).gameObject);
        }

        /* Delete elevator list */
        for (int i = 0; i < elevatorMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").childCount; i++)
        {
            Destroy(elevatorMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").GetChild(i).gameObject);
        }

        /* Delete door list */
        for (int i = 0; i < doorMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").childCount; i++)
        {
            Destroy(doorMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").GetChild(i).gameObject);
        }

        /* Delete window list */
        for (int i = 0; i < windowMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").childCount; i++)
        {
            Destroy(windowMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").GetChild(i).gameObject);
        }

        /* Save previous map. Reset data */
        int id = 0;

        floors[previous].dimensionWidth = ground.transform.localScale.x;
        floors[previous].dimensionHeight = ground.transform.localScale.z;
        floors[previous].mapPosition = ground.transform.position;
        floors[previous].mapRotation = ground.transform.rotation;
        floors[previous].junctions.Clear();
        floors[previous].walls.Clear();
        floors[previous].doors.Clear();
        floors[previous].windows.Clear();
        floors[previous].lines.Clear();
        floors[previous].edges.Clear();

        foreach (ItemCategory itemCategory in floors[previous].items)
        {
            itemCategory.items.Clear();
        }

        floors[previous].items.Clear();

        ApplicationManager.Instance.stairsCount = 0;
        ApplicationManager.Instance.elevatorCount = 0;
        ApplicationManager.Instance.interestPointCount = 0;
        ApplicationManager.Instance.controlPointCount = 0;

        /* Save junctions */
        foreach (Junction junction in ApplicationManager.Instance.junctions)
        {
            junction.id = id;
            id++;
            floors[previous].junctions.Add(junction);
        }

        /* Save walls */
        foreach (Wall wall in ApplicationManager.Instance.walls)
        {
            floors[previous].walls.Add(wall);

            foreach (Junction junction in floors[previous].junctions)
            {
                if (floors[previous].walls[floors[previous].walls.Count - 1].junctionTwo.position == junction.position)
                {
                    floors[previous].walls[floors[previous].walls.Count - 1].junctionTwo.id = junction.id;
                }
            }
        }

        /* Save windows */
        foreach (Window window in ApplicationManager.Instance.windows)
        {
            floors[previous].windows.Add(window);
        }

        /* Save doors */
        foreach (Door door in ApplicationManager.Instance.doors)
        {
            floors[previous].doors.Add(door);
        }

        /* Save lines */
        foreach (Line line in ApplicationManager.Instance.lines)
        {
            floors[previous].lines.Add(line);
        }

        /* Save items */
        foreach (ItemCategory itemCategory in ApplicationManager.Instance.itemCategories)
        {
            if (itemCategory.items.Count != 0)
            {
                ItemCategory newItem = new ItemCategory(itemCategory.itemCategoryName, itemCategory.spriteId, itemCategory._id);

                foreach (Item item in itemCategory.items)
                {
                    newItem.items.Add(item);
                }

                floors[previous].items.Add(newItem);
            }
        }

        /* Save graph edges */
        foreach (Edge edge in ApplicationManager.Instance.edges)
        {
            floors[previous].edges.Add(edge);
        }

        /* Delete previous windows */
        foreach (Window window in ApplicationManager.Instance.windows)
        {
            GameObject.Destroy(window.gameObject);
        }

        ApplicationManager.Instance.windows.Clear();

        /* Delete previous doors */
        foreach (Door door in ApplicationManager.Instance.doors)
        {
            GameObject.Destroy(door.gameObject);
        }

        ApplicationManager.Instance.doors.Clear();

        /* Delete previous walls */
        foreach (Wall wall in ApplicationManager.Instance.walls)
        {
            GameObject.Destroy(wall.gameObject);
        }

        ApplicationManager.Instance.walls.Clear();

        /* Delete previous junctions */
        foreach (Junction junction in ApplicationManager.Instance.junctions)
        {
            GameObject.Destroy(junction.gameObject);
        }

        ApplicationManager.Instance.junctions.Clear();

        /* Delete previous graph lines */
        foreach (Line line in ApplicationManager.Instance.lines)
        {
            GameObject.Destroy(line.gameObject);
        }

        ApplicationManager.Instance.lines.Clear();

        /* Delete previous items */
        foreach (ItemCategory itemCategory in ApplicationManager.Instance.itemCategories)
        {
            foreach (Item item in itemCategory.items)
            {
                GameObject.Destroy(item.gameObject);
            }

            itemCategory.items.Clear();
        }

        /* Delete previous graph edges */
        foreach (Edge edge in ApplicationManager.Instance.edges)
        {
            GameObject.Destroy(edge.gameObject);
        }

        ApplicationManager.Instance.edges.Clear();

        /* Load new map junctions */
        for (int i = 0; i < floors[current].junctions.Count; i++)
        {
            new Junction(floors[current].junctions[i].position, floors[current].junctions[i].rotationAngle, floors[current].junctions[i]._id, true, floors[current].junctions[i].isLink);
        }

        /* Load new map walls */
        for (int i = 0; i < floors[current].walls.Count; i++)
        {
            new Wall(ApplicationManager.Instance.junctions[floors[current].walls[i].junctionOne.id], ApplicationManager.Instance.junctions[floors[current].walls[i].junctionTwo.id], floors[current].walls[i]._id, true);
        }

        /* Load new map doors */
        for (int i = 0; i < floors[current].doors.Count; i++)
        {
            new Door(floors[current].doors[i].position, floors[current].doors[i].rotationAngle, floors[current].doors[i].width, 
                floors[current].level.ToString(), true, floors[current].doors[i].info.title, floors[current].doors[i].info.description, 
                floors[current].doors[i].info.audio, floors[current].doors[i].info.images, floors[current].doors[i].info.video, 
                floors[current].doors[i].info.obj, floors[current].doors[i].info.mtl, floors[current].doors[i].info.pngInfo, floors[current].doors[i].info.png,
                floors[current].doors[i]._id);
    }

        /* Load new map windows */
        for (int i = 0; i < floors[current].windows.Count; i++)
        {
            new Window(floors[current].windows[i].position, floors[current].windows[i].rotationAngle, floors[current].windows[i].width, floors[current].windows[i]._id, true);
        }

        /* Load new map items */
        for (int i = 0; i < floors[current].items.Count; i++)
{
            ItemCategory newItem = new ItemCategory(floors[current].items[i].itemCategoryName, null, floors[current].items[i].spriteId, floors[current].items[i]._id);

            foreach (Item item in floors[current].items[i].items)
            {
                new Item(newItem, item.position, item.rotation, item.width, item.length, item.connectionFloor, item.label, item.floor, item.connectionName, true,
                    item.info.title, item.info.description, item.info.audio, item.info.images, item.info.video, item.info.obj, item.info.mtl, item.info.pngInfo, item.info.png, item._id, false);
            }
        }

        /* Load new map graph edges */
        for (int i = 0; i < floors[current].edges.Count; i++)
        {
            if (floors[current].edges[i].floorOne != floors[current].edges[i].floorTwo)
            {
                ApplicationManager.Instance.edges.Add(new Edge(floors[current].edges[i].positionOne, floors[current].edges[i].positionTwo, floors[current].edges[i].nameOne, floors[current].edges[i].nameTwo, 
                    floors[current].edges[i].floorOne, floors[current].edges[i].floorTwo, floors[current].edges[i]._id, false));
            }
            else
            {
                new Edge(floors[current].edges[i].positionOne, floors[current].edges[i].positionTwo, floors[current].edges[i].nameOne, floors[current].edges[i].nameTwo, floors[current].edges[i].floorOne, 
                    floors[current].edges[i].floorTwo, floors[current].edges[i]._id, true);
            }
        }

        /* Reset ground map */
        ground.transform.localScale = new Vector3(floors[current].dimensionWidth, 1, floors[current].dimensionHeight);
        ground.transform.position = floors[current].mapPosition;
        ground.transform.rotation = floors[current].mapRotation;

        /* Rebuild graph */
        ApplicationManager.Instance.graph.CreateGraph();
    }

    /* === OK === */
    public void EditLevel(int position)
    {
        /* If this is not the first floor */
        if (edit != -1)
        {
            /* If all graph components from the current floor are connected, then the UI can be updated and the current floor can become not editable */
            if (ApplicationManager.Instance.graph.ConnectedComponents() == 0 || ApplicationManager.Instance.graph.ConnectedComponents() == 1)
            {
                if (ApplicationManager.Instance.load == true)
                {
                    floors[edit].editPanel.transform.Find("Rotation").gameObject.GetComponent<TMP_Text>().text = "Rotation: " + floors[edit].mapRotation.eulerAngles.y.ToString();
                    floors[edit].editPanel.transform.Find("Position").gameObject.GetComponent<TMP_Text>().text = "Position x: " + floors[edit].mapPosition.x.ToString("0.00") + " Position y: " + floors[edit].mapPosition.y.ToString("0.00");
                    floors[edit].editPanel.transform.Find("ScaleX").gameObject.GetComponent<TMP_InputField>().text = floors[edit].dimensionWidth.ToString();
                    floors[edit].editPanel.transform.Find("ScaleY").gameObject.GetComponent<TMP_InputField>().text = floors[edit].dimensionHeight.ToString();
                }

                string rotation = floors[edit].editPanel.transform.Find("Rotation").gameObject.GetComponent<TMP_Text>().text;
                string position2D = floors[edit].editPanel.transform.Find("Position").gameObject.GetComponent<TMP_Text>().text;
                string scaleX = floors[edit].editPanel.transform.Find("ScaleX").gameObject.GetComponent<TMP_InputField>().text;
                string scaleY = floors[edit].editPanel.transform.Find("ScaleY").gameObject.GetComponent<TMP_InputField>().text;
                floors[edit].editPanel.SetActive(false);
                floors[edit].viewPanel.SetActive(true);
                floors[edit].viewPanel.transform.Find("Rotation").gameObject.GetComponent<TMP_Text>().text = rotation;
                floors[edit].viewPanel.transform.Find("Position").gameObject.GetComponent<TMP_Text>().text = position2D;
                floors[edit].viewPanel.transform.Find("Scale").gameObject.GetComponent<TMP_Text>().text = "Scale x: " + scaleX + " Scale y: " + scaleY;

                if (floors[edit].editPanel.transform.Find("FloorNumberField").gameObject.GetComponent<TMP_InputField>().text == "")
                {
                    floors[edit].viewPanel.transform.Find("FloorNumberLabel").gameObject.GetComponent<TMP_Text>().text = "Floor number: " + floors[edit].editPanel.transform.Find("FloorNumberField").gameObject.GetComponent<TMP_InputField>().placeholder.GetComponent<TMP_Text>().text;
                    floors[edit].editPanel.transform.Find("FloorNumberField").gameObject.GetComponent<TMP_InputField>().text = floors[edit].editPanel.transform.Find("FloorNumberField").gameObject.GetComponent<TMP_InputField>().placeholder.GetComponent<TMP_Text>().text;
                }
                else
                {
                    floors[edit].viewPanel.transform.Find("FloorNumberLabel").gameObject.GetComponent<TMP_Text>().text = "Floor number: " + floors[edit].editPanel.transform.Find("FloorNumberField").gameObject.GetComponent<TMP_InputField>().text;
                }

                if (floors[edit].editPanel.transform.Find("FloorHeightField").gameObject.GetComponent<TMP_InputField>().text == "")
                {
                    floors[edit].viewPanel.transform.Find("FloorHeightLabel").gameObject.GetComponent<TMP_Text>().text = "Floor height: 2.5m";
                    floors[edit].editPanel.transform.Find("FloorHeightField").gameObject.GetComponent<TMP_InputField>().text = "2.5";
                }
                else
                {
                    floors[edit].viewPanel.transform.Find("FloorHeightLabel").gameObject.GetComponent<TMP_Text>().text = "Floor height: " + floors[edit].editPanel.transform.Find("FloorHeightField").gameObject.GetComponent<TMP_InputField>().text + "m";
                }
            }
        }

        /* If all graph components from the current floor are connected, then a new floor can be selected */
        if (ApplicationManager.Instance.graph.ConnectedComponents() == 0 || ApplicationManager.Instance.graph.ConnectedComponents() == 1)
        {
            /* Update UI */
            floors[position].editPanel.SetActive(true);
            floors[position].viewPanel.SetActive(false);
            floors[position].editPanel.transform.Find("Rotation").gameObject.GetComponent<TMP_Text>().text = "Rotation: " + floors[position].mapRotation.eulerAngles.y.ToString();
            floors[position].editPanel.transform.Find("Position").gameObject.GetComponent<TMP_Text>().text = "Position x: " + floors[position].mapPosition.x.ToString("0.00") + " Position y: " + floors[position].mapPosition.y.ToString("0.00");
            floors[position].editPanel.transform.Find("ScaleX").gameObject.GetComponent<TMP_InputField>().text = floors[position].dimensionWidth.ToString();
            floors[position].editPanel.transform.Find("ScaleY").gameObject.GetComponent<TMP_InputField>().text = floors[position].dimensionHeight.ToString();

            /* Update map */
            Renderer renderer = ground.GetComponent<Renderer>();

            if (floors[position].map.width != 1 && floors[position].map.height != 1)
            {
                renderer.material.SetTexture("_MainTex", floors[position].map);
            }
            else
            {
                renderer.material.mainTexture = null;
            }

            /* Update the current and previous floors index */
            int previous = edit;
            edit = position;

            /* Redraw map */
            ResetMap(previous, edit);
        }
        else
        {
            /* Display error message to connect all the nodes from the graph */
            ApplicationManager.Instance.StartCoroutine(ApplicationManager.Instance.Error("Please connect all items!"));
        }
    }

    /* === OK === */
    public void AddLevel()
    {
        /* Display floor settings UI */
        if (floors.Count == 0)
        {
            tempBars.SetActive(true);
            objectMenu.SetActive(true);
        }

        /* If a previous floor was already selected, make it not editable and update UI values */
        if (edit != -1)
        {
            /* If it is at load, the connected components are checked at the end; otherwise a new floor can be added only when all graph nodes are connected */
            if (ApplicationManager.Instance.load == true || ApplicationManager.Instance.graph.ConnectedComponents() == 0 || ApplicationManager.Instance.graph.ConnectedComponents() == 1)
            {
                /* Update UI interface. Current floor becomes not editable */
                floors[edit].editPanel.SetActive(false);
                floors[edit].viewPanel.SetActive(true);

                /* Update current floor values */
                if (floors[edit].editPanel.transform.Find("FloorNumberField").gameObject.GetComponent<TMP_InputField>().text == "")
                {
                    floors[edit].viewPanel.transform.Find("FloorNumberLabel").gameObject.GetComponent<TMP_Text>().text = "Floor number: " + (floors.Count - 1).ToString();
                }
                else
                {
                    floors[edit].viewPanel.transform.Find("FloorNumberLabel").gameObject.GetComponent<TMP_Text>().text = "Floor number: " + floors[edit].editPanel.transform.Find("FloorNumberField").gameObject.GetComponent<TMP_InputField>().text;
                }

                if (floors[edit].editPanel.transform.Find("FloorHeightField").gameObject.GetComponent<TMP_InputField>().text == "")
                {
                    floors[edit].viewPanel.transform.Find("FloorHeightLabel").gameObject.GetComponent<TMP_Text>().text = "Floor Height: 2.5m";
                }
                else
                {
                    floors[edit].viewPanel.transform.Find("FloorHeightLabel").gameObject.GetComponent<TMP_Text>().text = "Floor Height: " + floors[edit].editPanel.transform.Find("FloorHeightField").gameObject.GetComponent<TMP_InputField>().text + "m";
                }

                if (floors[edit].editPanel.transform.Find("ScaleX").gameObject.GetComponent<TMP_InputField>().text == "")
                {
                    floors[edit].viewPanel.transform.Find("Scale").gameObject.GetComponent<TMP_Text>().text = "Scale x: 1.00 ";
                }
                else
                {
                    floors[edit].viewPanel.transform.Find("Scale").gameObject.GetComponent<TMP_Text>().text = "Scale x: " + floors[edit].editPanel.transform.Find("ScaleX").gameObject.GetComponent<TMP_InputField>().text + " ";
                }

                if (floors[edit].editPanel.transform.Find("ScaleY").gameObject.GetComponent<TMP_InputField>().text == "")
                {
                    floors[edit].viewPanel.transform.Find("Scale").gameObject.GetComponent<TMP_Text>().text += "Scale y: 1.00";
                }
                else
                {
                    floors[edit].viewPanel.transform.Find("Scale").gameObject.GetComponent<TMP_Text>().text += "Scale y: " + floors[edit].editPanel.transform.Find("ScaleY").gameObject.GetComponent<TMP_InputField>().text;
                }
            }
        }

        /* If this is the first added floor or a new floor is loaded from a file or the graph is connected */
        if (ApplicationManager.Instance.load == true || floors.Count == 0 || (ApplicationManager.Instance.graph.ConnectedComponents() == 0 || ApplicationManager.Instance.graph.ConnectedComponents() == 1))
        {
            /* Create new floor */
            Floor floor = new Floor();
            floor.level = floors.Count;
            floor.height = 2.5f;
            floor.edit = true;
            floor.map = new Texture2D(1, 1);
            floor.dimensionWidth = 1.0f;
            floor.dimensionHeight = 1.0f;
            floor.mapPosition = new Vector3(0, 0, 0);
            floor.mapRotation = new Quaternion(0, 0, 0, 1);

            floor.junctions = new List<Junction>();
            floor.walls = new List<Wall>();
            floor.doors = new List<Door>();
            floor.windows = new List<Window>();
            floor.lines = new List<Line>();
            floor.items = new List<ItemCategory>();

            /* Reset ground map */
            Renderer renderer = ground.GetComponent<Renderer>();
            renderer.material.mainTexture = null;

            /* Position UI panels */
            if (floors.Count == 0)
            {
                floor.anchor = new Vector3(175, -80, 0);
            }
            else
            {
                floor.anchor = new Vector3(175, floors.Last().anchor.y - 120, 0);
            }

            /* Create edit panel for the new floor */
            GameObject editFloorPanel = Instantiate(floorEdit, new Vector3(0, 0, 0), Quaternion.identity);
            editFloorPanel.transform.SetParent(canvasFloorList.transform, false);
            editFloorPanel.GetComponent<RectTransform>().anchoredPosition = floor.anchor;
            editFloorPanel.transform.Find("UploadMapButton").gameObject.GetComponent<Button>().onClick.AddListener(delegate { UploadMap(); });
            editFloorPanel.transform.Find("DeleteButton").gameObject.GetComponent<Button>().onClick.AddListener(delegate { DeleteFloor(); });
            int entry = floors.Count;
            editFloorPanel.transform.Find("FloorNumberField").gameObject.GetComponent<TMP_InputField>().placeholder.GetComponent<TMP_Text>().text = floor.level.ToString();
            editFloorPanel.transform.Find("ScaleX").gameObject.GetComponent<TMP_InputField>().text = floor.dimensionWidth.ToString();
            editFloorPanel.transform.Find("ScaleY").gameObject.GetComponent<TMP_InputField>().text = floor.dimensionHeight.ToString();
            editFloorPanel.transform.Find("FloorNumberField").gameObject.GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
            {
                UpdateLevel(entry, editFloorPanel.transform.Find("FloorNumberField").gameObject.GetComponent<TMP_InputField>());
            });
            editFloorPanel.transform.Find("FloorHeightField").gameObject.GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
            {
                UpdateHeight(entry, editFloorPanel.transform.Find("FloorHeightField").gameObject.GetComponent<TMP_InputField>());
            });
            editFloorPanel.transform.Find("ScaleX").gameObject.GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
            {
                UpdateScaleX(entry, editFloorPanel.transform.Find("ScaleX").gameObject.GetComponent<TMP_InputField>());
            });
            editFloorPanel.transform.Find("ScaleY").gameObject.GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
            {
                UpdateScaleY(entry, editFloorPanel.transform.Find("ScaleY").gameObject.GetComponent<TMP_InputField>());
            });

            /* Create view panel for the new floor */
            GameObject viewFloorPanel = Instantiate(floorView, new Vector3(0, 0, 0), Quaternion.identity);
            viewFloorPanel.transform.SetParent(canvasFloorList.transform, false);
            viewFloorPanel.GetComponent<RectTransform>().anchoredPosition = floor.anchor;
            int position = floors.Count;
            viewFloorPanel.transform.Find("EditFloorButton").gameObject.GetComponent<Button>().onClick.AddListener(delegate { EditLevel(position); });
                viewFloorPanel.transform.Find("FloorNumberLabel").gameObject.GetComponent<TMP_Text>().text = "Floor number: 0";
            viewFloorPanel.transform.Find("FloorHeightLabel").gameObject.GetComponent<TMP_Text>().text = "Floor Height: 2.5m";

            /* Update UI and add the new floor */
            floor.editPanel = editFloorPanel;
            floor.viewPanel = viewFloorPanel;
            floor.viewPanel.SetActive(false);
            floor.editPanel.SetActive(true);
            floors.Add(floor);

            if (ApplicationManager.Instance.load == false)
            {
                int elevators = 0;

                for (int i = 0; i < ApplicationManager.Instance.itemCategories.Count; i++)
                {
                    if (ApplicationManager.Instance.itemCategories[i].itemCategoryName == "Elevator")
                    {
                        for (int j = 0; j < ApplicationManager.Instance.itemCategories[i].items.Count; j++)
                        {
                            elevators += 1;
                            AddElevator("Elevator " + elevators.ToString(), elevators, int.Parse(ApplicationManager.Instance.itemCategories[i].items[j].floor),
                                ApplicationManager.Instance.itemCategories[i].items[j].position, ApplicationManager.Instance.itemCategories[i].items[j].rotation,
                                ApplicationManager.Instance.itemCategories[i].items[j].width.ToString());
                        }
                    }
                }
            }

            /* Update the current and previous floors index */
            int previous = edit;
            edit = floors.Count - 1;

            /* Redraw map */
            ResetMap(previous, edit);
        }
        else
        {
            /* If loading from database the input is correct; so no connected components check necessary */
            if (floors.Count != 0)
            {
                ApplicationManager.Instance.StartCoroutine(ApplicationManager.Instance.Error("Please connect all items!"));
            }
        }
    }

    public void ResetGroundFloor()
    {
        if (floors.Count > 0)
        {
            edit = 0;

            /* Load new map junctions */
            for (int i = 0; i < floors[edit].junctions.Count; i++)
            {
                new Junction(floors[edit].junctions[i].position, floors[edit].junctions[i].rotationAngle, floors[edit].junctions[i]._id, true, floors[edit].junctions[i].isLink);
            }

            /* Load new map walls */
            for (int i = 0; i < floors[edit].walls.Count; i++)
            {
                new Wall(ApplicationManager.Instance.junctions[floors[edit].walls[i].junctionOne.id], ApplicationManager.Instance.junctions[floors[edit].walls[i].junctionTwo.id], floors[edit].walls[i]._id, true);
            }

            /* Load new map doors */
            for (int i = 0; i < floors[edit].doors.Count; i++)
            {
                new Door(floors[edit].doors[i].position, floors[edit].doors[i].rotationAngle, floors[edit].doors[i].width, 
                    floors[edit].level.ToString(), true, floors[edit].doors[i].info.title, floors[edit].doors[i].info.description, 
                    floors[edit].doors[i].info.audio, floors[edit].doors[i].info.images, floors[edit].doors[i].info.video, 
                    floors[edit].doors[i].info.obj, floors[edit].doors[i].info.mtl, floors[edit].doors[i].info.pngInfo, 
                    floors[edit].doors[i].info.png, floors[edit].doors[i]._id);
            }

            /* Load new map windows */
            for (int i = 0; i < floors[edit].windows.Count; i++)
            {
                new Window(floors[edit].windows[i].position, floors[edit].windows[i].rotationAngle, floors[edit].windows[i].width, floors[edit].windows[i]._id, true);
            }

            /* Load new map items */
            for (int i = 0; i < floors[edit].items.Count; i++)
            {
                ItemCategory newItem = new ItemCategory(floors[edit].items[i].itemCategoryName, null, floors[edit].items[i].spriteId, floors[edit].items[i]._id);

                foreach (Item item in floors[edit].items[i].items)
                {
                    new Item(newItem, item.position, item.rotation, item.width, item.length, item.connectionFloor, item.label, item.floor, item.connectionName, true,
                        item.info.title, item.info.description, item.info.audio, item.info.images, item.info.video, item.info.obj, item.info.mtl, item.info.pngInfo, item.info.png, item._id, false);
                }
            }

            /* Load new map graph edges */
            for (int i = 0; i < floors[edit].edges.Count; i++)
            {
                if (floors[edit].edges[i].floorOne != floors[edit].edges[i].floorTwo)
                {
                    ApplicationManager.Instance.edges.Add(new Edge(floors[edit].edges[i].positionOne, floors[edit].edges[i].positionTwo, floors[edit].edges[i].nameOne, floors[edit].edges[i].nameTwo, 
                        floors[edit].edges[i].floorOne, floors[edit].edges[i].floorTwo, floors[edit].edges[i]._id, false));
                }
                else
                {
                    new Edge(floors[edit].edges[i].positionOne, floors[edit].edges[i].positionTwo, floors[edit].edges[i].nameOne, floors[edit].edges[i].nameTwo, floors[edit].edges[i].floorOne, 
                        floors[edit].edges[i].floorTwo, floors[edit].edges[i]._id, true);
                }
            }

            /* Reset ground map */
            ground.transform.localScale = new Vector3(floors[edit].dimensionWidth, 1, floors[edit].dimensionHeight);
            ground.transform.position = floors[edit].mapPosition;
            ground.transform.rotation = floors[edit].mapRotation;

            /* Update UI interface. Current floor becomes not editable */
            floors[edit].editPanel.SetActive(true);
            floors[edit].viewPanel.SetActive(false);

            floors[edit].editPanel.transform.Find("Rotation").gameObject.GetComponent<TMP_Text>().text = "Rotation: " + floors[edit].mapRotation.eulerAngles.y.ToString();
            floors[edit].editPanel.transform.Find("Position").gameObject.GetComponent<TMP_Text>().text = "Position x: " + floors[edit].mapPosition.x.ToString("0.00") + " Position y: " + floors[edit].mapPosition.y.ToString("0.00");
            floors[edit].editPanel.transform.Find("ScaleX").gameObject.GetComponent<TMP_InputField>().text = floors[edit].dimensionWidth.ToString();
            floors[edit].editPanel.transform.Find("ScaleY").gameObject.GetComponent<TMP_InputField>().text = floors[edit].dimensionHeight.ToString();
        }
        else
        {
            edit = -1;

            /* Reset ground map */
            ground.transform.localScale = new Vector3(1, 1, 1);
            ground.transform.position = new Vector3(0, 0, 0);
            ground.transform.rotation = new Quaternion(0, 0, 0, 1);
        }
    }

    public void DeleteFloor()
    {
        if (floors.Count == 1)
        {
            ResetMap(-1, 0);
        }
        else
        {
            ResetMap(edit, 0);
            ResetMap(0, edit);
        }

        /* Delete interest points list */
        for (int i = 0; i < interestsMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").childCount; i++)
        {
            Destroy(interestsMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").GetChild(i).gameObject);
        }

        /* Delete stairs list */
        for (int i = 0; i < stairsMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").childCount; i++)
        {
            Destroy(stairsMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").GetChild(i).gameObject);
        }

        /* Delete elevator list */
        for (int i = 0; i < elevatorMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").childCount; i++)
        {
            Destroy(elevatorMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").GetChild(i).gameObject);
        }

        /* Delete door list */
        for (int i = 0; i < doorMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").childCount; i++)
        {
            Destroy(doorMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").GetChild(i).gameObject);
        }

        /* Delete window list */
        for (int i = 0; i < windowMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").childCount; i++)
        {
            Destroy(windowMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").GetChild(i).gameObject);
        }

        //yield return StartCoroutine(http.Instance.DeleteFloor("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", floors[edit], false));

        floors[edit].items.Clear();
        floors[edit].junctions.Clear();
        floors[edit].walls.Clear();
        floors[edit].doors.Clear();
        floors[edit].windows.Clear();
        floors[edit].lines.Clear();
        floors[edit].edges.Clear();

        DestroyImmediate(floors[edit].editPanel);
        DestroyImmediate(floors[edit].viewPanel);

        ApplicationManager.Instance.stairsCount = 0;
        ApplicationManager.Instance.elevatorCount = 0;
        ApplicationManager.Instance.interestPointCount = 0;
        ApplicationManager.Instance.controlPointCount = 0;

        floors.RemoveAt(edit);
        //yield return StartCoroutine(http.Instance.UpdateBuilding("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne", http.Instance.currentBuildingId, name, false));

        Vector3 editAnchor = new Vector3(175, -80, 0);
        Vector3 viewAnchor = new Vector3(175, -80, 0);

        for (int i = 0; i < canvasFloorList.transform.childCount; i++)
        {
            int entry = i / 2;

            if (canvasFloorList.transform.GetChild(i).gameObject.name.Contains("FloorView"))
            {
                if (i / 2 != 0)
                {
                    viewAnchor = new Vector3(175, viewAnchor.y - 120, 0);
                }

                canvasFloorList.transform.GetChild(i).gameObject.GetComponent<RectTransform>().anchoredPosition = viewAnchor;
                canvasFloorList.transform.GetChild(i).Find("EditFloorButton").gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
                canvasFloorList.transform.GetChild(i).Find("EditFloorButton").gameObject.GetComponent<Button>().onClick.AddListener(delegate { EditLevel(entry); });
            }

            if (canvasFloorList.transform.GetChild(i).gameObject.name.Contains("FloorEdit"))
            {
                if (i / 2 != 0)
                {
                    editAnchor = new Vector3(175, editAnchor.y - 120, 0);
                }

                Transform currentFloor = canvasFloorList.transform.GetChild(i);
                currentFloor.gameObject.GetComponent<RectTransform>().anchoredPosition = editAnchor;
                currentFloor.Find("FloorNumberField").gameObject.GetComponent<TMP_InputField>().onEndEdit.RemoveAllListeners();
                currentFloor.Find("FloorNumberField").gameObject.GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
                {
                    UpdateLevel(entry, currentFloor.Find("FloorNumberField").gameObject.GetComponent<TMP_InputField>());
                });
                currentFloor.Find("FloorHeightField").gameObject.GetComponent<TMP_InputField>().onEndEdit.RemoveAllListeners();
                currentFloor.Find("FloorHeightField").gameObject.GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
                {
                    UpdateHeight(entry, currentFloor.Find("FloorHeightField").gameObject.GetComponent<TMP_InputField>());
                });
                currentFloor.Find("ScaleX").gameObject.GetComponent<TMP_InputField>().onEndEdit.RemoveAllListeners();
                currentFloor.Find("ScaleX").gameObject.GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
                {
                    UpdateScaleX(entry, currentFloor.Find("ScaleX").gameObject.GetComponent<TMP_InputField>());
                });
                currentFloor.Find("ScaleY").gameObject.GetComponent<TMP_InputField>().onEndEdit.RemoveAllListeners();
                currentFloor.Find("ScaleY").gameObject.GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
                {
                    UpdateScaleY(entry, currentFloor.Find("ScaleY").gameObject.GetComponent<TMP_InputField>());
                });
            }
        }

        /* Delete previous windows */
        foreach (Window window in ApplicationManager.Instance.windows)
        {
            GameObject.Destroy(window.gameObject);
        }

        ApplicationManager.Instance.windows.Clear();

        /* Delete previous doors */
        foreach (Door door in ApplicationManager.Instance.doors)
        {
            GameObject.Destroy(door.gameObject);
        }

        ApplicationManager.Instance.doors.Clear();

        /* Delete previous walls */
        foreach (Wall wall in ApplicationManager.Instance.walls)
        {
            GameObject.Destroy(wall.gameObject);
        }

        ApplicationManager.Instance.walls.Clear();

        /* Delete previous junctions */
        foreach (Junction junction in ApplicationManager.Instance.junctions)
        {
            GameObject.Destroy(junction.gameObject);
        }

        ApplicationManager.Instance.junctions.Clear();

        /* Delete previous graph lines */
        foreach (Line line in ApplicationManager.Instance.lines)
        {
            GameObject.Destroy(line.gameObject);
        }

        ApplicationManager.Instance.lines.Clear();

        /* Delete previous items */
        foreach (ItemCategory itemCategory in ApplicationManager.Instance.itemCategories)
        {
            foreach (Item item in itemCategory.items)
            {
                GameObject.Destroy(item.gameObject);
            }

            itemCategory.items.Clear();
        }

        /* Delete previous graph edges */
        foreach (Edge edge in ApplicationManager.Instance.edges)
        {
            GameObject.Destroy(edge.gameObject);
        }

        ApplicationManager.Instance.edges.Clear();

        ResetGroundFloor();

        /* Rebuild graph */
        ApplicationManager.Instance.graph.CreateGraph();
    }

    /* === OK === */
    public void UploadMap()
    {
        StartCoroutine(ShowMapLoadDialogCoroutine());
    }

    /* === OK === */
    IEnumerator ShowMapLoadDialogCoroutine()
    {
        /* File browser settings */
        FileBrowser.SetFilters(true, new FileBrowser.Filter("Images", ".jpg", ".png", ".bmp"));
        FileBrowser.SetDefaultFilter(".jpg");

        yield return FileBrowser.WaitForLoadDialog(FileBrowser.PickMode.FilesAndFolders, false, null, null, "Load Images", "Upload");

        if (FileBrowser.Success)
        {
            for (int i = 0; i < FileBrowser.Result.Length; i++)
            {
                floors[edit].map.LoadImage(FileBrowserHelpers.ReadBytesFromFile(FileBrowser.Result[i]));

                MeshFilter meshFilter = ground.GetComponent<MeshFilter>();
                Mesh mesh = meshFilter.mesh;

                Renderer renderer = ground.GetComponent<Renderer>();
                renderer.material.SetTexture("_MainTex", floors[edit].map);
            }
        }
    }

    public void AddInterestPoint()
    {
        int count = 0;
        int itemCatedoryIndex = 0;
        int itemIndex = 0;
        Vector3 anchor;

        for (int i = 0; i < ApplicationManager.Instance.itemCategories.Count; i++)
        {
            if (ApplicationManager.Instance.itemCategories[i].itemCategoryName == "Interest Point")
            {
                count += ApplicationManager.Instance.itemCategories[i].items.Count;
                itemCatedoryIndex = i;
                itemIndex = ApplicationManager.Instance.itemCategories[i].items.Count;
            }
        }

        if (count == 0)
        {
            anchor = new Vector3(90, -40, 0);
        }
        else
        {
            anchor = new Vector3(90, -40 - count * 65, 0);
        }

        GameObject interestPoint = Instantiate(interestPointPanel, new Vector3(0, 0, 0), Quaternion.identity);
        interestPoint.transform.SetParent(canvasInterestPointList.transform, false);
        interestPoint.GetComponent<RectTransform>().anchoredPosition = anchor;
        interestPoint.transform.Find("InterestPointTitle").gameObject.GetComponent<TMP_Text>().text = "Interest Point " + (count + 1).ToString();
        interestPoint.transform.Find("EditInfoButton").gameObject.GetComponent<Button>().onClick.AddListener(delegate { EditInfoPoint(count, itemCatedoryIndex, itemIndex, false); });
        interestPoint.SetActive(true);
    }

    public void UpdateInterestPointLabel(int index, TMP_InputField text)
    {
        for (int i = 0; i < ApplicationManager.Instance.itemCategories.Count; i++)
        {
            if (ApplicationManager.Instance.itemCategories[i].itemCategoryName == "Interest Point")
            {
                if (ApplicationManager.Instance.itemCategories[i].items.Count > index)
                {
                    ApplicationManager.Instance.itemCategories[i].items[index].label = text.text;
                }
                else
                {
                    index -= ApplicationManager.Instance.itemCategories[i].items.Count;
                }
            }
        }
    }

    public void AddStairs(string floor, string width, string length)
    {
        int count = 0;
        Vector3 anchor;

        for (int i = 0; i < ApplicationManager.Instance.itemCategories.Count; i++)
        {
            if (ApplicationManager.Instance.itemCategories[i].itemCategoryName == "Stairs")
            {
                count += ApplicationManager.Instance.itemCategories[i].items.Count;
            }
        }

        if (count == 0)
        {
            anchor = new Vector3(90, -50, 0);
        }
        else
        {
            anchor = new Vector3(90, -50 - count * 85, 0);
        }

        GameObject stairs = Instantiate(stairsPanel, new Vector3(0, 0, 0), Quaternion.identity);
        stairs.transform.SetParent(canvasStairsList.transform, false);
        stairs.GetComponent<RectTransform>().anchoredPosition = anchor;
        stairs.transform.Find("StairsTitle").gameObject.GetComponent<TMP_Text>().text = "Stairs " + (count + 1).ToString();
        stairs.transform.Find("FloorField").gameObject.GetComponent<TMP_InputField>().placeholder.GetComponent<TMP_Text>().text = floors[edit].level.ToString();
        stairs.transform.Find("FloorField").gameObject.GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate {
            UpdateStairsFloor(count, stairs.transform.Find("FloorField").gameObject.GetComponent<TMP_InputField>());
        });
        stairs.transform.Find("FloorField").gameObject.GetComponent<TMP_InputField>().text = floor;
        stairs.transform.Find("WidthField").gameObject.GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate {
            UpdateStairsWidth(count, stairs.transform.Find("WidthField").gameObject.GetComponent<TMP_InputField>());
        });
        stairs.transform.Find("WidthField").gameObject.GetComponent<TMP_InputField>().text = width;
        stairs.transform.Find("LengthField").gameObject.GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate {
            UpdateStairsHeight(count, stairs.transform.Find("LengthField").gameObject.GetComponent<TMP_InputField>());
        });
        stairs.transform.Find("LengthField").gameObject.GetComponent<TMP_InputField>().text = length;
        stairs.SetActive(true);
    }

    public void UpdateStairsFloor(int index, TMP_InputField text)
    {
        int value;

        if (int.TryParse(text.text, out value))
        {
            for (int i = 0; i < ApplicationManager.Instance.itemCategories.Count; i++)
            {
                if (ApplicationManager.Instance.itemCategories[i].itemCategoryName == "Stairs")
                {
                    if (ApplicationManager.Instance.itemCategories[i].items.Count > index)
                    {
                        int found = -1;

                        for (int j = 0; j < floors.Count; j++)
                        {
                            if (floors[j].level.ToString() == text.text)
                            {
                                found = j;
                                break;
                            }
                        }

                        if (found != -1)
                        {
                            if (text.text != floors[edit].level.ToString())
                            {
                                CreateConnection(index, found, floors[edit].level.ToString(), ApplicationManager.Instance.itemCategories[i].items[index].position, ApplicationManager.Instance.itemCategories[i].items[index].rotation,
                                    ApplicationManager.Instance.itemCategories[i].items[index].width, ApplicationManager.Instance.itemCategories[i].items[index].length, floors[edit].level, false);
                                ApplicationManager.Instance.itemCategories[i].items[index].connectionFloor = value;
                            }
                        }
                        else
                        {
                            text.text = "";
                        }
                    }
                    else
                    {
                        index -= ApplicationManager.Instance.itemCategories[i].items.Count;
                    }
                }
            }
        }
        else
        {
            for (int i = 0; i < ApplicationManager.Instance.itemCategories.Count; i++)
            {
                if (ApplicationManager.Instance.itemCategories[i].itemCategoryName == "Stairs")
                {
                    if (ApplicationManager.Instance.itemCategories[i].items.Count > index)
                    {
                        text.text = ApplicationManager.Instance.itemCategories[i].items[index].connectionFloor.ToString();           
                    }
                    else
                    {
                        index -= ApplicationManager.Instance.itemCategories[i].items.Count;
                    }
                }
            }
        }
    }

    public void CreateConnection(int current, int floor, String level, Vector2 position, Quaternion rotation, float width, float length, int connectionFloor, bool load)
    {
        string stairsName = "Stairs " + (current + 1).ToString();
        int newItemName = 1;

        foreach (ItemCategory category in floors[floor].items)
        {
            if (category.itemCategoryName == "Stairs")
            {
                newItemName += category.items.Count;
            }
        }

        if (load == false)
        {
            ItemCategory newItemCategory = new ItemCategory("Stairs", 1, "");
            Item newItem = new Item(newItemCategory, position, rotation, floors[floor].level.ToString(), stairsName, width, length, connectionFloor);
            newItemCategory.items.Add(newItem);
            floors[floor].items.Add(newItemCategory);
        }

        ApplicationManager.Instance.graph.AddNode(position, name, int.Parse(level));
        ApplicationManager.Instance.edges.Add(new Edge(position, position, stairsName, "Stairs " + newItemName.ToString(), int.Parse(level), floors[floor].level, "", false));
        ApplicationManager.Instance.graph.CreateGraph();
    }

    public void UpdateStairsWidth(int index, TMP_InputField text)
    {
        float value;

        if (float.TryParse(text.text, out value))
        {
            for (int i = 0; i < ApplicationManager.Instance.itemCategories.Count; i++)
            {
                if (ApplicationManager.Instance.itemCategories[i].itemCategoryName == "Stairs")
                {
                    if (ApplicationManager.Instance.itemCategories[i].items.Count > index)
                    {
                        ApplicationManager.Instance.itemCategories[i].items[index].width = value;
                        ApplicationManager.Instance.itemCategories[i].items[index].gameObject.transform.localScale = new Vector3(
                            ApplicationManager.Instance.itemCategories[i].items[index].gameObject.transform.localScale.x,
                            ApplicationManager.Instance.itemCategories[i].items[index].gameObject.transform.localScale.y,
                            value);

                        for (int j = 0; j < floors[ApplicationManager.Instance.itemCategories[i].items[index].connectionFloor].items.Count; j++)
                        {
                            if (floors[ApplicationManager.Instance.itemCategories[i].items[index].connectionFloor].items[j].itemCategoryName == "Stairs")
                            {
                                for (int k = 0; k < floors[ApplicationManager.Instance.itemCategories[i].items[index].connectionFloor].items[j].items.Count; k++)
                                {
                                    if (floors[ApplicationManager.Instance.itemCategories[i].items[index].connectionFloor].items[j].items[k].position == 
                                        ApplicationManager.Instance.itemCategories[i].items[index].position)
                                    {
                                        floors[ApplicationManager.Instance.itemCategories[i].items[index].connectionFloor].items[j].items[k].width = value;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        index -= ApplicationManager.Instance.itemCategories[i].items.Count;
                    }
                }
            }
        }
        else
        {
            for (int i = 0; i < ApplicationManager.Instance.itemCategories.Count; i++)
            {
                if (ApplicationManager.Instance.itemCategories[i].itemCategoryName == "Stairs")
                {
                    if (ApplicationManager.Instance.itemCategories[i].items.Count > index)
                    {
                        text.text = ApplicationManager.Instance.itemCategories[i].items[index].width.ToString();
                    }
                    else
                    {
                        index -= ApplicationManager.Instance.itemCategories[i].items.Count;
                    }
                }
            }
        }
    }

    public void UpdateStairsHeight(int index, TMP_InputField text)
    {
        float value;

        if (float.TryParse(text.text, out value))
        {
            for (int i = 0; i < ApplicationManager.Instance.itemCategories.Count; i++)
            {
                if (ApplicationManager.Instance.itemCategories[i].itemCategoryName == "Stairs")
                {
                    if (ApplicationManager.Instance.itemCategories[i].items.Count > index)
                    {
                        ApplicationManager.Instance.itemCategories[i].items[index].length = value;
                        ApplicationManager.Instance.itemCategories[i].items[index].gameObject.transform.localScale = new Vector3(value,
                            ApplicationManager.Instance.itemCategories[i].items[index].gameObject.transform.localScale.y,
                            ApplicationManager.Instance.itemCategories[i].items[index].gameObject.transform.localScale.z);

                        for (int j = 0; j < floors[ApplicationManager.Instance.itemCategories[i].items[index].connectionFloor].items.Count; j++)
                        {
                            if (floors[ApplicationManager.Instance.itemCategories[i].items[index].connectionFloor].items[j].itemCategoryName == "Stairs")
                            {
                                for (int k = 0; k < floors[ApplicationManager.Instance.itemCategories[i].items[index].connectionFloor].items[j].items.Count; k++)
                                {
                                    if (floors[ApplicationManager.Instance.itemCategories[i].items[index].connectionFloor].items[j].items[k].position ==
                                        ApplicationManager.Instance.itemCategories[i].items[index].position)
                                    {
                                        floors[ApplicationManager.Instance.itemCategories[i].items[index].connectionFloor].items[j].items[k].length = value;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        index -= ApplicationManager.Instance.itemCategories[i].items.Count;
                    }
                }
            }
        }
        else
        {
            for (int i = 0; i < ApplicationManager.Instance.itemCategories.Count; i++)
            {
                if (ApplicationManager.Instance.itemCategories[i].itemCategoryName == "Stairs")
                {
                    if (ApplicationManager.Instance.itemCategories[i].items.Count > index)
                    {
                        text.text = ApplicationManager.Instance.itemCategories[i].items[index].length.ToString();
                    }
                    else
                    {
                        index -= ApplicationManager.Instance.itemCategories[i].items.Count;
                    }
                }
            }
        }
    }

    public void AddElevator(string name, int count, int level, Vector2 position, Quaternion rotation, string width)
    {
        Vector3 anchor;
        // TODO sa verific cu ApplicationManager.Instance.items
        /* Add an elevator at the selected position on all existing floors */
        for (int i = 0; i < floors.Count; i++)
        {
            if (i != edit)
            {
                int elevators = 0;

                foreach (ItemCategory category in floors[i].items)
                {
                    if (category.itemCategoryName == "Elevator")
                    {
                        elevators += category.items.Count;
                    }
                }

                if (count > elevators)
                {
                    ItemCategory newItemCategory = new ItemCategory("Elevator", 1, "");
                    Item newItem = new Item(newItemCategory, position, rotation, floors[i].level.ToString(), name, 1, 1, 1);
                    newItemCategory.items.Add(newItem);
                    floors[i].items.Add(newItemCategory);
                }

                    ApplicationManager.Instance.graph.AddNode(position, name, level);
                    ApplicationManager.Instance.edges.Add(new Edge(position, position, name, name, level, floors[i].level, "", false));
                    ApplicationManager.Instance.graph.CreateGraph();
                //}
            }
        }

        ConnectElevators(name, position);

        if (count == 0)
        {
            anchor = new Vector3(90, -40, 0);
        }
        else
        {
            anchor = new Vector3(90, -40 - (count - 1) * 65, 0);
        }

        GameObject elevator = Instantiate(elevatorsPanel, new Vector3(0, 0, 0), Quaternion.identity);
        elevator.transform.SetParent(canvasElevatorsList.transform, false);
        elevator.GetComponent<RectTransform>().anchoredPosition = anchor;
        elevator.transform.Find("ElevatorTitle").gameObject.GetComponent<TMP_Text>().text = "Elevator " + count.ToString();
        elevator.transform.Find("WidthField").gameObject.GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
        {
            UpdateElevatorWidth(count - 1, elevator.transform.Find("WidthField").gameObject.GetComponent<TMP_InputField>());
        });
        elevator.transform.Find("WidthField").gameObject.GetComponent<TMP_InputField>().text = width;
        elevator.SetActive(true);   
    }

    public void ConnectElevators(string name, Vector3 position)
    {
        for (int i = 0; i < floors.Count; i++)
        {
            if (i != edit)
            {
                for (int j = 0; j < floors[i].items.Count; j++)
                {
                    if (floors[i].items[j].itemCategoryName == "Elevator")
                    {
                        for (int k = 0; k < floors[i].items[j].items.Count; k++)
                        {
                            for (int ii = 0; ii < floors.Count; ii++)
                            {
                                if (ii != edit && ii != i)
                                {
                                    for (int jj = 0; jj < floors[ii].items.Count; jj++)
                                    {
                                        if (floors[ii].items[jj].itemCategoryName == "Elevator")
                                        {
                                            for (int kk = 0; kk < floors[ii].items[jj].items.Count; kk++)
                                            {
                                                Edge edge1 = new Edge(position, position, name, name, floors[i].level, floors[ii].level, "", false);
                                                Edge edge2 = new Edge(position, position, name, name, floors[ii].level, floors[i].level, "", false);

                                                if (ApplicationManager.Instance.edges.Contains(edge1) == false &&
                                                    ApplicationManager.Instance.edges.Contains(edge2) == false)
                                                {
                                                    ApplicationManager.Instance.edges.Add(edge1);
                                                    ApplicationManager.Instance.graph.CreateGraph();
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        //for (int i = 0; i < ApplicationManager.Instance.itemCategories.Count; i++)
        //{
        //    if (ApplicationManager.Instance.itemCategories[i].itemCategoryName == "Elevator")
        //    {
        //        for (int j = 0; j < ApplicationManager.Instance.itemCategories[i].items.Count; j++)
        //        {
        //            for (int ii = 0; ii < floors.Count; ii++)
        //            {
        //                if (ii != edit)
        //                {
        //                    for (int jj = 0; jj < floors[ii].items.Count; jj++)
        //                    {
        //                        if (floors[ii].items[jj].itemCategoryName == "Elevator")
        //                        {
        //                            for (int kk = 0; kk < floors[ii].items[jj].items.Count; kk++)
        //                            {
        //                                Edge edge1 = new Edge(position, position, name, name, floors[edit].level, floors[ii].level, "", false);
        //                                Edge edge2 = new Edge(position, position, name, name, floors[ii].level, floors[edit].level, "", false);

        //                                if (ApplicationManager.Instance.edges.Contains(edge1) == false &&
        //                                    ApplicationManager.Instance.edges.Contains(edge2) == false)
        //                                {
        //                                    ApplicationManager.Instance.edges.Add(edge1);
        //                                    ApplicationManager.Instance.graph.CreateGraph();
        //                                }
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //            //if (i != )
        //        }
        //    }
        //}
    }

    public void UpdateElevatorWidth(int index, TMP_InputField text)
    {
        float value;

        if (float.TryParse(text.text, out value))
        {
            for (int i = 0; i < ApplicationManager.Instance.itemCategories.Count; i++)
            {
                if (ApplicationManager.Instance.itemCategories[i].itemCategoryName == "Elevator")
                {
                    if (ApplicationManager.Instance.itemCategories[i].items.Count > index)
                    {
                        ApplicationManager.Instance.itemCategories[i].items[index].width = value;
                        ApplicationManager.Instance.itemCategories[i].items[index].gameObject.transform.localScale = new Vector3(value, 2.0f, value);

                        for (int j = 0; j < floors.Count; j++)
                        {
                            for (int k = 0; k < floors[j].items.Count; k++)
                            {
                                if (floors[j].items[k].itemCategoryName == "Elevator")
                                {
                                    for (int ii = 0; ii < floors[j].items[k].items.Count; ii++)
                                    {
                                        if (floors[j].items[k].items[ii].position == ApplicationManager.Instance.itemCategories[i].items[index].position)
                                        {
                                            floors[j].items[k].items[ii].width = value;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        index -= ApplicationManager.Instance.itemCategories[i].items.Count;
                    }
                }
            }
        }
        else
        {
            for (int i = 0; i < ApplicationManager.Instance.itemCategories.Count; i++)
            {
                if (ApplicationManager.Instance.itemCategories[i].itemCategoryName == "Elevator")
                {
                    if (ApplicationManager.Instance.itemCategories[i].items.Count > index)
                    {
                        text.text = ApplicationManager.Instance.itemCategories[i].items[index].width.ToString();
                    }
                    else
                    {
                        index -= ApplicationManager.Instance.itemCategories[i].items.Count;
                    }
                }
            }
        }
    }

    /* === OK === */
    public void AddDoor(string width, GameObject model3D)
    {
        Vector3 anchor;

        if (ApplicationManager.Instance.doors.Count == 0)
        {
            anchor = new Vector3(90, -40, 0);
        }
        else
        {
            anchor = new Vector3(90, -40 - ApplicationManager.Instance.doors.Count * 65, 0);
        }

        int count = ApplicationManager.Instance.doors.Count;
        GameObject door = Instantiate(doorsPanel, new Vector3(0, 0, 0), Quaternion.identity);
        door.transform.SetParent(canvasDoorsList.transform, false);
        door.GetComponent<RectTransform>().anchoredPosition = anchor;
        door.transform.Find("DoorTitle").gameObject.GetComponent<TMP_Text>().text = "Door " + (count + 1).ToString();
        door.transform.Find("WidthField").gameObject.GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
        {
            UpdateDoorWidth(count, door.transform.Find("WidthField").gameObject.GetComponent<TMP_InputField>(), model3D);
        });
        door.transform.Find("WidthField").gameObject.GetComponent<TMP_InputField>().text = width;
        door.transform.Find("EditInfoButton").gameObject.GetComponent<Button>().onClick.AddListener(delegate { EditInfoPoint(count, 0, 0, true); });
        door.SetActive(true);
    }

    void CreateImage(int index, int itemCatedoryIndex, int itemIndex, bool door, int currentImage, byte[] file)
    {
        Vector3 anchor = new Vector3(0, 0, 0);

        if (currentImage == 0)
        {
            anchor = new Vector3(-650, 0, 0);
        }
        else
        {
            anchor = new Vector3(-650 + currentImage * 55, 0, 0);
        }

        Texture2D tex = new Texture2D(1, 1);
        tex.LoadImage(file);
        GameObject newImage = Instantiate(imagePrefab, new Vector3(0, 0, 0), Quaternion.identity);
        newImage.transform.SetParent(imagePanel.transform, false);
        newImage.GetComponent<RectTransform>().anchoredPosition = anchor;
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(tex.width / 2, tex.height / 2));
        newImage.GetComponent<Image>().overrideSprite = sprite;
        newImage.SetActive(true);
        newImage.transform.Find("DeleteImageButton").gameObject.GetComponent<Button>().onClick.AddListener(delegate {
            DeleteImage(newImage, currentImage, index, itemCatedoryIndex, itemIndex, true, door);
        });
    }

    IEnumerator Create3DModelImage(int index, int itemCatedoryIndex, int itemIndex, int currentImage, bool door)
    {
        Vector3 anchor = new Vector3(0, 0, 0);

        if (currentImage == 0)
        {
            anchor = new Vector3(-650, 0, 0);
        }
        else
        {
            anchor = new Vector3(-650 + currentImage * 60, 0, 0);
        }

        GameObject loadedObj = new GameObject();

        if (door == true)
        {
            if (ApplicationManager.Instance.doors[index].info.mtl[ApplicationManager.Instance.doors[index].info.mtl.Count - 1] != "")
            {
                loadedObj = new OBJLoader().Load(ApplicationManager.Instance.doors[index].info.obj[ApplicationManager.Instance.doors[index].info.obj.Count - 1], ApplicationManager.Instance.doors[index].info.mtl[ApplicationManager.Instance.doors[index].info.mtl.Count - 1],
                    ApplicationManager.Instance.doors[index].info.png[0][0].TrimEnd('\\').Remove(ApplicationManager.Instance.doors[index].info.png[0][0].LastIndexOf('\\') + 1));
            }
            else
            {
                loadedObj = new OBJLoader().Load(ApplicationManager.Instance.doors[index].info.obj[ApplicationManager.Instance.doors[index].info.obj.Count - 1],
                    ApplicationManager.Instance.doors[index].info.png[0][0].TrimEnd('\\').Remove(ApplicationManager.Instance.doors[index].info.png[0][0].LastIndexOf('\\') + 1));
            }
        }
        else
        {
            if (ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.mtl[ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.mtl.Count - 1] != "")
            {
                loadedObj = new OBJLoader().Load(ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.obj[ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.obj.Count - 1], 
                    ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.mtl[ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.mtl.Count - 1],
                    ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.png[0][0].TrimEnd('\\').Remove(ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.png[0][0].LastIndexOf('\\') + 1));
            }
            else
            {
                loadedObj = new OBJLoader().Load(ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.obj[ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.obj.Count - 1],
                    ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.png[0][0].TrimEnd('\\').Remove(ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.png[0][0].LastIndexOf('\\') + 1));
            }
        }

        loadedObj.transform.position = new Vector3(0, 10000, 0);
        camera3DModel.gameObject.SetActive(true);

        yield return new WaitForEndOfFrame();

        RenderTexture currentRenderTexture = RenderTexture.active;
        RenderTexture.active = camera3DModel.targetTexture;
        Texture2D tex = new Texture2D(camera3DModel.targetTexture.width, camera3DModel.targetTexture.height);
        tex.ReadPixels(new Rect(0, 0, camera3DModel.targetTexture.width, camera3DModel.targetTexture.height), 0, 0);
        tex.Apply();
        RenderTexture.active = currentRenderTexture;
        camera3DModel.gameObject.SetActive(false);
        Destroy(loadedObj);

        GameObject newImage = Instantiate(imagePrefab, new Vector3(0, 0, 0), Quaternion.identity);
        newImage.transform.SetParent(model3DPanel.transform, false);
        newImage.GetComponent<RectTransform>().anchoredPosition = anchor;
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(tex.width / 2, tex.height / 2));
        newImage.GetComponent<Image>().overrideSprite = sprite;
        newImage.SetActive(true);
        newImage.transform.Find("DeleteImageButton").gameObject.GetComponent<Button>().onClick.AddListener(delegate {
            DeleteImage(newImage, currentImage, index, itemCatedoryIndex, itemIndex, false, door);
        });
    }

    IEnumerator ShowAudioLoadDialogCoroutine(TMP_Text fileName, AudioSource audio, int index, int itemCatedoryIndex, int itemIndex, bool door)
    {
        FileBrowser.SetFilters(true, new FileBrowser.Filter("Audio", ".mp3", ".mp4"));
        FileBrowser.SetDefaultFilter(".mp3");

        yield return FileBrowser.WaitForLoadDialog(FileBrowser.PickMode.FilesAndFolders, false, null, null, "Load Audio", "Upload");

        if (FileBrowser.Success)
        {
            for (int i = 0; i < FileBrowser.Result.Length; i++)
            {
                UnityWebRequest webRequest = UnityWebRequestMultimedia.GetAudioClip(FileBrowser.Result[i], AudioType.MPEG);

                yield return webRequest.SendWebRequest();

                if (webRequest.result == UnityWebRequest.Result.ConnectionError)
                {
                    Debug.Log(webRequest.error);
                }
                else
                {
                    if (door == true)
                    {
                        ApplicationManager.Instance.doors[index].info.audio = FileBrowser.Result[i];
                    }
                    else
                    {
                        ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.audio = FileBrowser.Result[i];
                    }

                    fileName.text = FileBrowser.Result[i].Split("\\")[FileBrowser.Result[i].Split("\\").Length - 1];
                    AudioClip clip = DownloadHandlerAudioClip.GetContent(webRequest);
                    clip.name = fileName.text;
                    audio.clip = clip;
                }
            }
        }
    }

    IEnumerator ShowImageLoadDialogCoroutine(int index, int itemCatedoryIndex, int itemIndex, bool door)
    {
        FileBrowser.SetFilters(true, new FileBrowser.Filter("Images", ".jpg", ".png", ".bmp"));
        FileBrowser.SetDefaultFilter(".jpg");

        yield return FileBrowser.WaitForLoadDialog(FileBrowser.PickMode.FilesAndFolders, false, null, null, "Load Images", "Upload");

        if (FileBrowser.Success)
        {
            for (int i = 0; i < FileBrowser.Result.Length; i++)
            {
                byte[] byteArray = FileBrowserHelpers.ReadBytesFromFile(FileBrowser.Result[i]);

                if (door == true)
                {
                    CreateImage(index, itemCatedoryIndex, itemIndex, door, ApplicationManager.Instance.doors[index].info.images.Count, byteArray);
                    ApplicationManager.Instance.doors[index].info.images.Add(FileBrowser.Result[i]);
                    ApplicationManager.Instance.doors[index].info.imageIds.Add("");
                }
                else
                {
                    CreateImage(index, itemCatedoryIndex, itemIndex, door, ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.images.Count, byteArray);
                    ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.images.Add(FileBrowser.Result[i]);
                    ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.imageIds.Add("");
                }
            }
        }
    }

    IEnumerator ShowVideoLoadDialogCoroutine(TMP_Text fileName, VideoPlayer video, GameObject projection, int index, int itemCatedoryIndex, int itemIndex, bool door)
    {
        FileBrowser.SetFilters(true, new FileBrowser.Filter("Video", ".mp3", ".mp4", ".mkv"));
        FileBrowser.SetDefaultFilter(".mp4");

        yield return FileBrowser.WaitForLoadDialog(FileBrowser.PickMode.FilesAndFolders, false, null, null, "Load Video", "Upload");

        if (FileBrowser.Success)
        {
            for (int i = 0; i < FileBrowser.Result.Length; i++)
            {
                UnityWebRequest webRequest = UnityWebRequestMultimedia.GetAudioClip(FileBrowser.Result[i], AudioType.MPEG);

                yield return webRequest.SendWebRequest();

                if (webRequest.result == UnityWebRequest.Result.ConnectionError)
                {
                    Debug.Log(webRequest.error);
                }
                else
                {
                    if (door == true)
                    {
                        ApplicationManager.Instance.doors[index].info.video = FileBrowser.Result[i];
                    }
                    else
                    {
                        ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.video = FileBrowser.Result[i];
                    }

                    projection.SetActive(true);
                    fileName.text = FileBrowser.Result[i].Split("\\")[FileBrowser.Result[i].Split("\\").Length - 1];
                    video.source = VideoSource.Url;
                    video.url = FileBrowser.Result[i];
                }
            }
        }
    }

    IEnumerator Show3DModelLoadDialogCoroutine(int index, int itemCatedoryIndex, int itemIndex, bool door)
    {
        FileBrowser.SetFilters(true, new FileBrowser.Filter("Images", ".mtl", ".obj", ".png"));
        FileBrowser.SetDefaultFilter(".obj");

        yield return FileBrowser.WaitForLoadDialog(FileBrowser.PickMode.FilesAndFolders, true, null, null, "Load 3D Models", "Upload");

        if (FileBrowser.Success)
        {
            if (door == true)
            {
                List<string> png = new List<string>();
                List<string> pngIds = new List<string>();

                for (int i = 0; i < FileBrowser.Result.Length; i++)
                {
                    if (FileBrowser.Result[i].Split(".")[FileBrowser.Result[i].Split(".").Length - 1] == "obj")
                    {
                        ApplicationManager.Instance.doors[index].info.obj.Add(FileBrowser.Result[i]);
                        ApplicationManager.Instance.doors[index].info.objIds.Add("");
                    }

                    if (FileBrowser.Result[i].Split(".")[FileBrowser.Result[i].Split(".").Length - 1] == "mtl")
                    {
                        ApplicationManager.Instance.doors[index].info.mtl.Add(FileBrowser.Result[i]);
                        ApplicationManager.Instance.doors[index].info.mtlIds.Add("");
                    }

                    if (FileBrowser.Result[i].Split(".")[FileBrowser.Result[i].Split(".").Length - 1] == "png")
                    {
                        png.Add(FileBrowser.Result[i]);
                        pngIds.Add("");
                    }
                }

                if (ApplicationManager.Instance.doors[index].info.mtl.Count < ApplicationManager.Instance.doors[index].info.obj.Count)
                {
                    ApplicationManager.Instance.doors[index].info.mtl.Add("");
                    ApplicationManager.Instance.doors[index].info.mtlIds.Add("");
                }

                ApplicationManager.Instance.doors[index].info.png.Add(png);
                ApplicationManager.Instance.doors[index].info.pngIds.Add(pngIds);
                ApplicationManager.Instance.doors[index].info.pngInfo.Add("");
                ApplicationManager.Instance.doors[index].info.pngInfoIds.Add("");
                StartCoroutine(Create3DModelImage(index, itemCatedoryIndex, itemIndex, ApplicationManager.Instance.doors[index].info.obj.Count - 1, door));
            }
            else
            {
                List<string> png = new List<string>();
                List<string> pngIds = new List<string>();

                for (int i = 0; i < FileBrowser.Result.Length; i++)
                {
                    if (FileBrowser.Result[i].Split(".")[FileBrowser.Result[i].Split(".").Length - 1] == "obj")
                    {
                        ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.obj.Add(FileBrowser.Result[i]);
                        ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.objIds.Add("");
                    }

                    if (FileBrowser.Result[i].Split(".")[FileBrowser.Result[i].Split(".").Length - 1] == "mtl")
                    {
                        ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.mtl.Add(FileBrowser.Result[i]);
                        ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.mtlIds.Add("");
                    }

                    if (FileBrowser.Result[i].Split(".")[FileBrowser.Result[i].Split(".").Length - 1] == "png")
                    {
                        png.Add(FileBrowser.Result[i]);
                        pngIds.Add("");
                    }
                }

                if (ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.mtl.Count < ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.obj.Count)
                {
                    ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.mtl.Add("");
                    ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.mtlIds.Add("");
                }

                ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.png.Add(png);
                ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.pngIds.Add(pngIds);
                ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.pngInfo.Add("");
                ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.pngInfoIds.Add("");
                StartCoroutine(Create3DModelImage(index, itemCatedoryIndex, itemIndex, ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.obj.Count - 1, door));
            }
        }
    }

    public IEnumerator ResetAudioButtons(GameObject play, GameObject stop, AudioSource audio)
    {
        while (audio.isPlaying)
        {
            yield return null;
        }

        play.SetActive(true);
        stop.SetActive(false);
    }

    public IEnumerator ResetVideoButtons(GameObject play, GameObject stop, VideoPlayer video)
    {
        yield return new WaitForSeconds(0.1f);

        while (video.isPlaying)
        {
            yield return null;
        }

        play.SetActive(true);
        stop.SetActive(false);
    }

    public IEnumerator LoadAudio(AudioSource audio, int count, int itemCatedoryIndex, int itemIndex, bool door)
    {
        string path = "";

        if (door == true)
        {
            path = ApplicationManager.Instance.doors[count].info.audio;
        }
        else
        {
            path = ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.audio;
        }

        UnityWebRequest webRequest = UnityWebRequestMultimedia.GetAudioClip(path, AudioType.MPEG);

        yield return webRequest.SendWebRequest();

        if (webRequest.result == UnityWebRequest.Result.ConnectionError)
        {
            Debug.Log(webRequest.error);
        }
        else
        {
            AudioClip clip = DownloadHandlerAudioClip.GetContent(webRequest);
            clip.name = path.Split("\\")[path.Split("\\").Length - 1];
            audio.clip = clip;
        }
    }

    public IEnumerator LoadVideo(VideoPlayer video, GameObject projection, int index, int itemCatedoryIndex, int itemIndex, bool door)
    {
        string path = "";

        if (door == true)
        {
            path = ApplicationManager.Instance.doors[index].info.video;
        }
        else
        {
            path = ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.video;
        }

        UnityWebRequest webRequest = UnityWebRequestMultimedia.GetAudioClip(path, AudioType.MPEG);

        yield return webRequest.SendWebRequest();

        if (webRequest.result == UnityWebRequest.Result.ConnectionError)
        {
            Debug.Log(webRequest.error);
        }
        else
        {
            projection.SetActive(true);
            video.gameObject.SetActive(true);
            video.source = VideoSource.Url;
            video.url = path;
        }
    }

    public void StopAudio(GameObject play, GameObject stop, AudioSource audio)
    {
        play.SetActive(true);
        stop.SetActive(false);
        audio.Stop();
    }

    public void StopVideo(GameObject play, GameObject stop, VideoPlayer video)
    {
        play.SetActive(true);
        stop.SetActive(false);
        video.Stop();
    }

    public void DeleteAudio(TMP_Text fileName, int index, int itemCatedoryIndex, int itemIndex, bool door)
    {
        fileName.text = "No audio file selected.";

        if (door == true)
        {
            ApplicationManager.Instance.doors[index].info.audio = "";
        }
        else
        {
            ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.audio = "";
        }
    }

    public void DeleteVideo(TMP_Text fileName, GameObject video, int index, int itemCatedoryIndex, int itemIndex, bool door)
    {
        fileName.text = "No video file selected.";
        video.SetActive(false);

        if (door == true)
        {
            ApplicationManager.Instance.doors[index].info.video = "";
        }
        else
        {
            ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.video = "";
        }
    }

    public void UpdateInterestPointTitle(TMP_InputField description, int index, int itemCatedoryIndex, int itemIndex, bool door)
    {
        if (door == true)
        {
            ApplicationManager.Instance.doors[index].info.title = description.text;
        }
        else
        {
            ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.title = description.text;
        }
    }

    public void UpdateInterestPointDescription(TMP_InputField description, int index, int itemCatedoryIndex, int itemIndex, bool door)
    {
        if (door == true)
        {
            ApplicationManager.Instance.doors[index].info.description = description.text;
        }
        else
        {
            ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.description = description.text;
        }
    }

    public void UploadAudio(TMP_Text fileName, AudioSource audio, int index, int itemCatedoryIndex, int itemIndex, bool door)
    {
        StartCoroutine(ShowAudioLoadDialogCoroutine(fileName, audio, index, itemCatedoryIndex, itemIndex, door));
    }

    public void PlayAudio(GameObject play, GameObject stop, AudioSource audio, int index, int itemCatedoryIndex, int itemIndex, bool door)
    {
        bool playable = false;

        if (door == true && ApplicationManager.Instance.doors[index].info.audio != "")
        {
            playable = true;
        }
        else
        {
            if (door == false && ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.audio != "")
            {
                playable = true;
            }
        }

        if (playable == true)
        {
            play.SetActive(false);
            stop.SetActive(true);
            audio.Play();
            StartCoroutine(ResetAudioButtons(play, stop, audio));
        }
    }

    public void UploadImage(int index, int itemCatedoryIndex, int itemIndex, bool door)
    {
        StartCoroutine(ShowImageLoadDialogCoroutine(index, itemCatedoryIndex, itemIndex, door));
    }

    public void DeleteImage(GameObject image, int count, int index, int itemCatedoryIndex, int itemIndex, bool photo, bool door)
    {
        int i = 0;

        if (door == true)
        {
            if (photo == true)
            {
                ApplicationManager.Instance.doors[index].info.images.RemoveAt(count);
                ApplicationManager.Instance.doors[index].info.imageIds.RemoveAt(count);
            }
            else
            {
                ApplicationManager.Instance.doors[index].info.obj.RemoveAt(count);
                ApplicationManager.Instance.doors[index].info.objIds.RemoveAt(count);
                ApplicationManager.Instance.doors[index].info.mtl.RemoveAt(count);
                ApplicationManager.Instance.doors[index].info.mtlIds.RemoveAt(count);

                for (i = 0; i < ApplicationManager.Instance.doors[index].info.png.Count; i++)
                {
                    ApplicationManager.Instance.doors[index].info.png[i].Clear();
                    ApplicationManager.Instance.doors[index].info.pngIds[i].Clear();
                }

                ApplicationManager.Instance.doors[index].info.png.RemoveAt(count);
                ApplicationManager.Instance.doors[index].info.pngIds.RemoveAt(count);
                ApplicationManager.Instance.doors[index].info.pngInfo.RemoveAt(count);
                ApplicationManager.Instance.doors[index].info.pngInfoIds.RemoveAt(count);
                i = 0;
            }
        }
        else
        {
            if (photo == true)
            {
                ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.images.RemoveAt(count);
                ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.imageIds.RemoveAt(count);
            }
            else
            {
                ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.obj.RemoveAt(count);
                ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.objIds.RemoveAt(count);
                ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.mtl.RemoveAt(count);
                ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.mtlIds.RemoveAt(count);

                for (i = 0; i < ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.png.Count; i++)
                {
                    ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.png[i].Clear();
                    ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.pngIds[i].Clear();
                }

                ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.png.RemoveAt(count);
                ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.pngIds.RemoveAt(count);
                ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.pngInfo.RemoveAt(count);
                ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.pngInfoIds.RemoveAt(count);
                i = 0;
            }
        }

        DestroyImmediate(image);

        foreach (RectTransform images in imagePanel.transform)
        {
            Vector3 anchor = new Vector3(0, 0, 0);

            if (i == 0)
            {
                anchor = new Vector3(-650, 0, 0);
            }
            else
            {
                anchor = new Vector3(-650 + i * 55, 0, 0);
            }

            images.gameObject.GetComponent<RectTransform>().anchoredPosition = anchor;
            i += 1;
        }
    }

    public void UploadVideo(TMP_Text fileName, VideoPlayer video, GameObject projection, int index, int itemCatedoryIndex, int itemIndex, bool door)
    {
        StartCoroutine(ShowVideoLoadDialogCoroutine(fileName, video, projection, index, itemCatedoryIndex, itemIndex, door));
    }

    public void PlayVideo(GameObject play, GameObject stop, VideoPlayer video, int index, int itemCatedoryIndex, int itemIndex, bool door)
    {
        if (door == true)
        {
            if (ApplicationManager.Instance.doors[index].info.video != "")
            {
                play.SetActive(false);
                stop.SetActive(true);
                video.gameObject.SetActive(true);
                video.Play();
                StartCoroutine(ResetVideoButtons(play, stop, video));
            }
        }
        else
        {
            if (ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.video != "")
            {
                play.SetActive(false);
                stop.SetActive(true);
                video.gameObject.SetActive(true);
                video.Play();
                StartCoroutine(ResetVideoButtons(play, stop, video));
            }
        }
    }

    public void Upload3DModel(int index, int itemCatedoryIndex, int itemIndex, bool door)
    {
        StartCoroutine(Show3DModelLoadDialogCoroutine(index, itemCatedoryIndex, itemIndex, door));
    }

    public void InfoPointSetTitle(int count, int itemCatedoryIndex, int itemIndex, bool door)
    {
        if (door == true)
        {
            infoPointMenu.transform.Find("InfoTitle").gameObject.GetComponent<Text>().text = "Door " + (count + 1).ToString();
            infoPointMenu.transform.Find("Title").gameObject.GetComponent<TMP_InputField>().text = ApplicationManager.Instance.doors[count].info.title;
        }
        else
        {
            infoPointMenu.transform.Find("InfoTitle").gameObject.GetComponent<Text>().text = "Interest Point " + (count + 1).ToString();
            infoPointMenu.transform.Find("Title").gameObject.GetComponent<TMP_InputField>().text = ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.title;
        }

        infoPointMenu.transform.Find("Title").gameObject.GetComponent<TMP_InputField>().onEndEdit.RemoveAllListeners();
        infoPointMenu.transform.Find("Title").gameObject.GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate {
            UpdateInterestPointTitle(infoPointMenu.transform.Find("Title").gameObject.GetComponent<TMP_InputField>(), count, itemCatedoryIndex, itemIndex, door);
        });
    }

    public void InfoPointSetDescription(int count, int itemCatedoryIndex, int itemIndex, bool door)
    {
        if (door == true)
        {
            infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("DescriptionField")
                .gameObject.GetComponent<TMP_InputField>().text = ApplicationManager.Instance.doors[count].info.description;
        }
        else
        {
            infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("DescriptionField")
                .gameObject.GetComponent<TMP_InputField>().text = ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.description;
        }

        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("DescriptionField")
            .gameObject.GetComponent<TMP_InputField>().onEndEdit.RemoveAllListeners();
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("DescriptionField")
            .gameObject.GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate {
                UpdateInterestPointDescription(
                infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("DescriptionField").gameObject.GetComponent<TMP_InputField>(), count, itemCatedoryIndex, itemIndex, door);
            });
    }

    IEnumerator LoadAudioClipFromMP3Data(byte[] mp3Data, AudioSource audioSource)
    {
        // Convert byte[] to a temporary file URL
        string tempFilePath = System.IO.Path.Combine(Application.temporaryCachePath, "tempAudio.mp3");
        System.IO.File.WriteAllBytes(tempFilePath, mp3Data);
        string fileUrl = "file://" + tempFilePath;

        // Load the AudioClip using UnityWebRequest
        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(fileUrl, AudioType.MPEG))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Failed to load AudioClip: " + www.error);
            }
            else
            {
                AudioClip audioClip = DownloadHandlerAudioClip.GetContent(www);

                // Play the loaded AudioClip
                audioSource.clip = audioClip;
            }
        }

        // Optionally delete the temporary file after loading
        System.IO.File.Delete(tempFilePath);
    }

    IEnumerator LoadVideoClipFromMP3Data(byte[] videoData, VideoPlayer videoPlayer, GameObject projection)
    {
        // Convert byte[] to a temporary file URL
        string tempFilePath = System.IO.Path.Combine(Application.temporaryCachePath, "tempVideo.mp4");
        System.IO.File.WriteAllBytes(tempFilePath, videoData);
        string fileUrl = "file://" + tempFilePath;

        // Set up the VideoPlayer to use the temporary file
        videoPlayer.gameObject.SetActive(true);
        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = fileUrl;

        // Prepare the VideoPlayer
        videoPlayer.Prepare();

        // Wait until the video is fully prepared
        while (!videoPlayer.isPrepared)
        {
            yield return null;
        }

        // Debug logs to check video properties
        Debug.Log($"Video Length: {videoPlayer.length} seconds");
        Debug.Log($"Video Frame Count: {videoPlayer.frameCount}");
        Debug.Log($"Video Frame Rate: {videoPlayer.frameRate}");

        // Activate the projection object if needed
        projection.SetActive(true);

        // Subscribe to VideoPlayer events
        videoPlayer.loopPointReached += OnVideoEnd;

        // Play the video
        //videoPlayer.Play();

        // Monitor playback to ensure the video continues playing
        while (videoPlayer.isPlaying)
        {
            Debug.Log($"Playing video at time: {videoPlayer.time}");
            yield return null; // Continue while video is playing
        }

        Debug.Log("Video has finished playing.");

        // Clean up the temporary file after playback
        try
        {
            if (System.IO.File.Exists(tempFilePath))
            {
                System.IO.File.Delete(tempFilePath);
            }
        }
        catch (System.IO.IOException ioEx)
        {
            Debug.LogError("Failed to delete temporary file: " + ioEx.Message);
        }
    }

    private void OnVideoEnd(VideoPlayer vp)
    {
        Debug.Log("Video has reached the end.");
        // Additional logic to handle the end of the video
    }

    IEnumerator Load3DModelFromData(int index, int itemCatedoryIndex, int itemIndex, int currentImage, bool door, byte[] mtlData, byte[] objData, List<byte[]> pngData, List<string> pngNames)
    {
        for (int i = 0; i < pngData.Count; i++)
        {
            string tempFilePath = System.IO.Path.Combine(Application.temporaryCachePath, pngNames[i]);
            System.IO.File.WriteAllBytes(tempFilePath, pngData[i]);
        }

        Vector3 anchor = new Vector3(0, 0, 0);

        if (currentImage == 0)
        {
            anchor = new Vector3(-650, 0, 0);
        }
        else
        {
            anchor = new Vector3(-650 + currentImage * 60, 0, 0);
        }

        GameObject loadedObj = new GameObject();

        if (door == true)
        {
            if (ApplicationManager.Instance.doors[index].info.mtl[ApplicationManager.Instance.doors[index].info.mtl.Count - 1] != "")
            {
                loadedObj = new OBJLoader().Load(new MemoryStream(objData), new MemoryStream(mtlData), Application.temporaryCachePath);
            }
            else
            {
                loadedObj = new OBJLoader().Load(new MemoryStream(objData), Application.temporaryCachePath);
            }
        }
        else
        {
            if (ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.mtl[ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.mtl.Count - 1] != "")
            {
                loadedObj = new OBJLoader().Load(new MemoryStream(objData), new MemoryStream(mtlData), Application.temporaryCachePath);
            }
            else
            {
                loadedObj = new OBJLoader().Load(new MemoryStream(objData), Application.temporaryCachePath);
            }
        }

        loadedObj.transform.position = new Vector3(0, 10000, 0);
        camera3DModel.gameObject.SetActive(true);

        yield return new WaitForEndOfFrame();

        RenderTexture currentRenderTexture = RenderTexture.active;
        RenderTexture.active = camera3DModel.targetTexture;
        Texture2D tex = new Texture2D(camera3DModel.targetTexture.width, camera3DModel.targetTexture.height);
        tex.ReadPixels(new Rect(0, 0, camera3DModel.targetTexture.width, camera3DModel.targetTexture.height), 0, 0);
        tex.Apply();
        RenderTexture.active = currentRenderTexture;
        camera3DModel.gameObject.SetActive(false);
        Destroy(loadedObj);

        GameObject newImage = Instantiate(imagePrefab, new Vector3(0, 0, 0), Quaternion.identity);
        newImage.transform.SetParent(model3DPanel.transform, false);
        newImage.GetComponent<RectTransform>().anchoredPosition = anchor;
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(tex.width / 2, tex.height / 2));
        newImage.GetComponent<Image>().overrideSprite = sprite;
        newImage.SetActive(true);
        newImage.transform.Find("DeleteImageButton").gameObject.GetComponent<Button>().onClick.AddListener(delegate {
            DeleteImage(newImage, currentImage, index, itemCatedoryIndex, itemIndex, false, door);
        });

        for (int i = 0; i < pngData.Count; i++)
        {
            string tempFilePath = System.IO.Path.Combine(Application.temporaryCachePath, pngNames[i]);
            System.IO.File.Delete(tempFilePath);
        }
    }

    public async void InfoPointSetAudio(int count, int itemCatedoryIndex, int itemIndex, bool door)
    {
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("UploadAudioButton")
            .gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("UploadAudioButton")
            .gameObject.GetComponent<Button>().onClick.AddListener(delegate
            {
                UploadAudio(infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("AudioFileName").gameObject.GetComponent<TMP_Text>(),
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("AudioSource").gameObject.GetComponent<AudioSource>(),
                    count, itemCatedoryIndex, itemIndex, door);
            });

        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("PlayAudioButton")
            .gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("PlayAudioButton")
            .gameObject.GetComponent<Button>().onClick.AddListener(delegate {
                PlayAudio(infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("PlayAudioButton").gameObject,
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("StopAudioButton").gameObject,
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("AudioSource").gameObject.GetComponent<AudioSource>(), 
                    count, itemCatedoryIndex, itemIndex, door);
            });

        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("StopAudioButton")
            .gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("StopAudioButton")
            .gameObject.GetComponent<Button>().onClick.AddListener(delegate {
                StopAudio(infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("PlayAudioButton").gameObject,
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("StopAudioButton").gameObject,
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("AudioSource").gameObject.GetComponent<AudioSource>());
            });

        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("DeleteAudioButton")
            .gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("DeleteAudioButton")
            .gameObject.GetComponent<Button>().onClick.AddListener(delegate {
                DeleteAudio(infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("AudioFileName").gameObject.GetComponent<TMP_Text>(), 
                    count, itemCatedoryIndex, itemIndex, door);
            });

        if (door == true)
        {
            ObjectId value;

            if (ObjectId.TryParse(ApplicationManager.Instance.doors[count].info.audio, out value))
            {
                // Start the download process
                byte[] byteArray = await http.Instance.fileUploader.DownloadFileInChunksAsync(ApplicationManager.Instance.doors[count].info.audio);
                //byte[] byteArray = http.Instance.GetFile(ApplicationManager.Instance.doors[count].info.audio, count);
                infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("AudioFileName").gameObject.GetComponent<TMP_Text>().text =
                    //http.Instance.GetFileName(ApplicationManager.Instance.doors[count].info.audio, count);
                    await http.Instance.fileUploader.GetFileNameAsync(ApplicationManager.Instance.doors[count].info.audio);
                StartCoroutine(LoadAudioClipFromMP3Data(byteArray, infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("AudioSource").gameObject.GetComponent<AudioSource>()));
            }
            else
            {
                if (ApplicationManager.Instance.doors[count].info.audio != "")
                {
                    StartCoroutine(LoadAudio(infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("AudioSource").gameObject.GetComponent<AudioSource>(),
                        count, itemCatedoryIndex, itemIndex, door));
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("AudioFileName").GetComponent<TMP_Text>().text =
                        ApplicationManager.Instance.doors[count].info.audio.Split("\\")[ApplicationManager.Instance.doors[count].info.audio.Split("\\").Length - 1];
                }
                else
                {
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("AudioFileName").GetComponent<TMP_Text>().text = "No audio file selected.";
                }
            }
        }
        else
        {
            ObjectId value;

            if (ObjectId.TryParse(ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.audio, out value))
            {
                byte[] byteArray = await http.Instance.fileUploader.DownloadFileInChunksAsync(ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.audio);
                infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("AudioFileName").gameObject.GetComponent<TMP_Text>().text =
                    await http.Instance.fileUploader.GetFileNameAsync(ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.audio);
                StartCoroutine(LoadAudioClipFromMP3Data(byteArray, infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("AudioSource").gameObject.GetComponent<AudioSource>()));
            }
            else
            {
                if (ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.audio != "")
                {
                    StartCoroutine(LoadAudio(infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("AudioSource").gameObject.GetComponent<AudioSource>(),
                        count, itemCatedoryIndex, itemIndex, door));
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("AudioFileName").GetComponent<TMP_Text>().text =
                        ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.audio.Split("\\")[ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.audio.Split("\\").Length - 1];
                }
                else
                {
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("AudioFileName").GetComponent<TMP_Text>().text = "No audio file selected.";
                }
            }
        }
    }

    public async void InfoPointSetImages(int count, int itemCatedoryIndex, int itemIndex, bool door)
    {
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("UploadImageButton")
            .gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("UploadImageButton")
            .gameObject.GetComponent<Button>().onClick.AddListener(delegate { UploadImage(count, itemCatedoryIndex, itemIndex, door); });

        if (door == true)
        {
            for (int i = 0; i < ApplicationManager.Instance.doors[count].info.images.Count; i++)
            {
                ObjectId value;

                if (ObjectId.TryParse(ApplicationManager.Instance.doors[count].info.images[i], out value))
                {
                    byte[] byteArray = await http.Instance.fileUploader.DownloadFileInChunksAsync(ApplicationManager.Instance.doors[count].info.images[i]);
                    //ApplicationManager.Instance.doors[count].info.images[i]
                    CreateImage(count, itemCatedoryIndex, itemIndex, door, i, byteArray);
                }
                else
                {
                    byte[] byteArray = FileBrowserHelpers.ReadBytesFromFile(ApplicationManager.Instance.doors[count].info.images[i]);
                    CreateImage(count, itemCatedoryIndex, itemIndex, door, i, byteArray);
                }
            }
        }
        else
        {
            for (int i = 0; i < ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.images.Count; i++)
            {
                ObjectId value;

                if (ObjectId.TryParse(ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.images[i], out value))
                {
                    byte[] byteArray = await http.Instance.fileUploader.DownloadFileInChunksAsync(ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.images[i]);
                    CreateImage(count, itemCatedoryIndex, itemIndex, door, i, byteArray);
                }
                else
                {
                    byte[] byteArray = FileBrowserHelpers.ReadBytesFromFile(ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.images[i]);
                    CreateImage(count, itemCatedoryIndex, itemIndex, door, i, byteArray);
                }
            }
        }
    }

    public async void InfoPointSetVideo(int count, int itemCatedoryIndex, int itemIndex, bool door)
    {
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("UploadVideoButton")
            .gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("UploadVideoButton")
            .gameObject.GetComponent<Button>().onClick.AddListener(delegate
            {
                UploadVideo(infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("VideoFileName").gameObject.GetComponent<TMP_Text>(),
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("VideoPlayer").gameObject.GetComponent<VideoPlayer>(),
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("RawImage").gameObject, count, itemCatedoryIndex, itemIndex, door);
            });

        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("PlayVideoButton")
            .gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("PlayVideoButton")
            .gameObject.GetComponent<Button>().onClick.AddListener(delegate
            {
                PlayVideo(infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("PlayVideoButton").gameObject,
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("StopVideoButton").gameObject,
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("VideoPlayer").gameObject.GetComponent<VideoPlayer>(), 
                    count, itemCatedoryIndex, itemIndex, door);
            });

        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("StopVideoButton")
            .gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("StopVideoButton")
            .gameObject.GetComponent<Button>().onClick.AddListener(delegate
            {
                StopVideo(infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("PlayVideoButton").gameObject,
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("StopVideoButton").gameObject,
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("VideoPlayer").gameObject.GetComponent<VideoPlayer>());
            });

        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("DeleteVideoButton")
            .gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("DeleteVideoButton")
            .gameObject.GetComponent<Button>().onClick.AddListener(delegate
            {
                DeleteVideo(infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("VideoFileName").gameObject.GetComponent<TMP_Text>(),
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("RawImage").gameObject,
                    count, itemCatedoryIndex, itemIndex, door);
            });

        if (door == true)
        {
            ObjectId value;

            if (ObjectId.TryParse(ApplicationManager.Instance.doors[count].info.video, out value))
            {
                byte[] byteArray = await http.Instance.fileUploader.DownloadFileInChunksAsync(ApplicationManager.Instance.doors[count].info.video);

                StartCoroutine(LoadVideoClipFromMP3Data(byteArray, infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("VideoPlayer").gameObject.GetComponent<VideoPlayer>(),
                        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("RawImage").gameObject));
                infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("VideoFileName").gameObject.GetComponent<TMP_Text>().text =
                    await http.Instance.fileUploader.GetFileNameAsync(ApplicationManager.Instance.doors[count].info.video);
                infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("RawImage").gameObject.SetActive(true);
            }
            else
            {
                if (ApplicationManager.Instance.doors[count].info.video != "")
                {
                    StartCoroutine(LoadVideo(infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("VideoPlayer").gameObject.GetComponent<VideoPlayer>(),
                        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("RawImage").gameObject,
                        count, itemCatedoryIndex, itemIndex, door));
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("VideoFileName").GetComponent<TMP_Text>().text =
                        ApplicationManager.Instance.doors[count].info.video.Split("\\")[ApplicationManager.Instance.doors[count].info.video.Split("\\").Length - 1];
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("RawImage").gameObject.SetActive(true);
                }
                else
                {
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("VideoFileName").GetComponent<TMP_Text>().text = "No video file selected.";
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("RawImage").gameObject.SetActive(false);
                }
            }
        }
        else
        {
            ObjectId value;

            if (ObjectId.TryParse(ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.video, out value))
            {
                // Start the download process
                byte[] byteArray = await http.Instance.fileUploader.DownloadFileInChunksAsync(ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.video);
                StartCoroutine(LoadVideoClipFromMP3Data(byteArray, infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("VideoPlayer").gameObject.GetComponent<VideoPlayer>(),
                        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("RawImage").gameObject));
                infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("VideoFileName").gameObject.GetComponent<TMP_Text>().text =
                    await http.Instance.fileUploader.GetFileNameAsync(ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.video);
                infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("RawImage").gameObject.SetActive(true);
            }
            else
            {
                if (ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.video != "")
                {
                    StartCoroutine(LoadVideo(infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("VideoPlayer").gameObject.GetComponent<VideoPlayer>(),
                        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("RawImage").gameObject,
                        count, itemCatedoryIndex, itemIndex, door));
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("VideoFileName").GetComponent<TMP_Text>().text =
                        ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.video.Split("\\")[ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.video.Split("\\").Length - 1];
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("RawImage").gameObject.SetActive(true);
                }
                else
                {
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("VideoFileName").GetComponent<TMP_Text>().text = "No video file selected.";
                    infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("RawImage").gameObject.SetActive(false);
                }
            }
        }
    }

    public async void InfoPointSet3DModel(int count, int itemCatedoryIndex, int itemIndex, bool door)
    {
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Upload3DModelButton")
            .gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Upload3DModelButton")
            .gameObject.GetComponent<Button>().onClick.AddListener(delegate { Upload3DModel(count, itemCatedoryIndex, itemIndex, door); });

        if (door == true)
        {
            for (int i = 0; i < ApplicationManager.Instance.doors[count].info.obj.Count; i++)
            {
                ObjectId value;

                if (ObjectId.TryParse(ApplicationManager.Instance.doors[count].info.obj[i], out value))
                {
                    //// Start the download process
                    byte[] objArray = await http.Instance.fileUploader.DownloadFileInChunksAsync(ApplicationManager.Instance.doors[count].info.obj[i]);
                    byte[] mtlArray = await http.Instance.fileUploader.DownloadFileInChunksAsync(ApplicationManager.Instance.doors[count].info.mtl[i]);
                    List<byte[]> pngArray = new List<byte[]>();
                    List<string> pngNames = new List<string>();

                    for (int j = 0; j < ApplicationManager.Instance.doors[count].info.png[i].Count; j++)
                    {
                        pngArray.Add(await http.Instance.fileUploader.DownloadFileInChunksAsync(ApplicationManager.Instance.doors[count].info.png[i][j]));
                        pngNames.Add(await http.Instance.fileUploader.GetFileNameAsync(ApplicationManager.Instance.doors[count].info.png[i][j]));
                    }

                    StartCoroutine(Load3DModelFromData(count, itemCatedoryIndex, itemIndex, i, door, mtlArray, objArray, pngArray, pngNames));
                    ////byte[] byteArray = http.Instance.GetFile(ApplicationManager.Instance.doors[count].info.video, count);
                    //StartCoroutine(LoadVideoClipFromMP3Data(byteArray, infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("VideoPlayer").gameObject.GetComponent<VideoPlayer>(),
                    //        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("RawImage").gameObject));
                }
                else
                {
                    StartCoroutine(Create3DModelImage(count, itemCatedoryIndex, itemIndex, i, door));
                }
            }
        }
        else
        {
            for (int i = 0; i < ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.obj.Count; i++)
            {
                ObjectId value;

                if (ObjectId.TryParse(ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.obj[i], out value))
                {
                    //// Start the download process
                    byte[] objArray = await http.Instance.fileUploader.DownloadFileInChunksAsync(ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.obj[i]);
                    byte[] mtlArray = await http.Instance.fileUploader.DownloadFileInChunksAsync(ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.mtl[i]);
                    List<byte[]> pngArray = new List<byte[]>();
                    List<string> pngNames = new List<string>();

                    for (int j = 0; j < ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.png[i].Count; j++)
                    {
                        pngArray.Add(await http.Instance.fileUploader.DownloadFileInChunksAsync(ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.png[i][j]));
                        pngNames.Add(await http.Instance.fileUploader.GetFileNameAsync(ApplicationManager.Instance.itemCategories[itemCatedoryIndex].items[itemIndex].info.png[i][j]));
                    }

                    StartCoroutine(Load3DModelFromData(count, itemCatedoryIndex, itemIndex, i, door, mtlArray, objArray, pngArray, pngNames));
                }
                else
                {
                    StartCoroutine(Create3DModelImage(count, itemCatedoryIndex, itemIndex, i, door));
                }
            }
        }
    }

    public void EditInfoPoint(int count, int itemCatedoryIndex, int itemIndex, bool door)
    {
        infoPointMenu.SetActive(true);
        InfoPointSetTitle(count, itemCatedoryIndex, itemIndex, door);
        InfoPointSetDescription(count, itemCatedoryIndex, itemIndex, door);
        InfoPointSetAudio(count, itemCatedoryIndex, itemIndex, door);
        InfoPointSetImages(count, itemCatedoryIndex, itemIndex, door);
        InfoPointSetVideo(count, itemCatedoryIndex, itemIndex, door);
        InfoPointSet3DModel(count, itemCatedoryIndex, itemIndex, door);
    }

    public void SaveInfoPoint()
    {
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("PlayAudioButton").gameObject.SetActive(true);
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("StopAudioButton").gameObject.SetActive(false);
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("AudioFile").Find("AudioSource").gameObject.GetComponent<AudioSource>().Stop();
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("VideoPlayer").gameObject.GetComponent<VideoPlayer>().Stop();
        infoPointMenu.transform.Find("FloorsScrollView").Find("InfoEdit").Find("Video").Find("VideoPlayer").gameObject.SetActive(false);

        foreach (RectTransform images in imagePanel.transform)
        {
            Destroy(images.gameObject);
        }

        foreach (RectTransform models in model3DPanel.transform)
        {
            Destroy(models.gameObject);
        }

        infoPointMenu.SetActive(false);
    }

    /* === OK === */
    public void UpdateDoorWidth(int index, TMP_InputField text, GameObject model3D)
    {
        float value;

        if (float.TryParse(text.text, out value))
        {
            /* Remove junctions and walls which need to be updated */
            Vector3 positionOne = model3D.transform.position - (model3D.transform.forward * (model3D.transform.localScale.z + Constant.BUILDING_WIDTH) / 2);
            Vector3 positionTwo = model3D.transform.position + (model3D.transform.forward * (model3D.transform.localScale.z + Constant.BUILDING_WIDTH) / 2);
            float rotationAngleOne = -1.0f;
            float rotationAngleTwo = -1.0f;

            /* Find, save the relevant data and remove the two junctions neighbouring the door */
            for (int i = 0; i < ApplicationManager.Instance.junctions.Count; i++)
            {
                if (ApplicationManager.Instance.junctions[i].position == new Vector2(positionOne.x, positionOne.z) ||
                    ApplicationManager.Instance.junctions[i].position == new Vector2(positionTwo.x, positionTwo.z))
                {
                    if (rotationAngleOne == -1.0f)
                    {
                        rotationAngleOne = ApplicationManager.Instance.junctions[i].rotationAngle;
                        Destroy(ApplicationManager.Instance.junctions[i].gameObject);
                        ApplicationManager.Instance.junctions.RemoveAt(i);
                        i -= 1;
                    }
                    else
                    {
                        rotationAngleTwo = ApplicationManager.Instance.junctions[i].rotationAngle;
                        Destroy(ApplicationManager.Instance.junctions[i].gameObject);
                        ApplicationManager.Instance.junctions.RemoveAt(i);
                        i -= 1;
                    }
                }
            }

            Junction junctionOne = new Junction();
            Junction junctionTwo = new Junction();
            Junction newJunctionOne;
            Junction newJunctionTwo;

            /* Find, save the relevant data and remove the two walls neighbouring the door */
            for (int i = 0; i < ApplicationManager.Instance.walls.Count; i++)
            {
                /* Check if the wall has the first junction among the two removed ones */
                if (ApplicationManager.Instance.walls[i].junctionOne.position == new Vector2(positionOne.x, positionOne.z) ||
                    ApplicationManager.Instance.walls[i].junctionOne.position == new Vector2(positionTwo.x, positionTwo.z))
                {
                    /* Remove the lines */
                    for (int j = 0; j < ApplicationManager.Instance.lines.Count; j++)
                    {
                        if (ApplicationManager.Instance.walls[i].line == ApplicationManager.Instance.lines[j])
                        {
                            Destroy(ApplicationManager.Instance.lines[j].gameObject);
                            ApplicationManager.Instance.lines.RemoveAt(j);
                            j -= 1;
                            break;
                        }
                    }

                    /* Find the other junction from the wall */
                    if (ApplicationManager.Instance.walls[i].junctionOne.position == new Vector2(positionOne.x, positionOne.z))
                    {
                        for (int j = 0; j < ApplicationManager.Instance.junctions.Count; j++)
                        {
                            if (ApplicationManager.Instance.junctions[j].position == ApplicationManager.Instance.walls[i].junctionTwo.position)
                            {
                                junctionOne = ApplicationManager.Instance.junctions[j];
                                break;
                            }
                        }
                    }
                    else
                    {
                        for (int j = 0; j < ApplicationManager.Instance.junctions.Count; j++)
                        {
                            if (ApplicationManager.Instance.junctions[j].position == ApplicationManager.Instance.walls[i].junctionTwo.position)
                            {
                                junctionTwo = ApplicationManager.Instance.junctions[j];
                                break;
                            }
                        }
                    }

                    /* Destroy the wall */
                    Destroy(ApplicationManager.Instance.walls[i].gameObject);
                    ApplicationManager.Instance.walls.RemoveAt(i);
                    i -= 1;
                }
                else
                {
                    /* Check if the wall has the second junction among the two removed ones */
                    if (ApplicationManager.Instance.walls[i].junctionTwo.position == new Vector2(positionOne.x, positionOne.z) ||
                        ApplicationManager.Instance.walls[i].junctionTwo.position == new Vector2(positionTwo.x, positionTwo.z))
                    {
                        /* Remove the lines */
                        for (int j = 0; j < ApplicationManager.Instance.lines.Count; j++)
                        {
                            if (ApplicationManager.Instance.walls[i].line == ApplicationManager.Instance.lines[j])
                            {
                                Destroy(ApplicationManager.Instance.lines[j].gameObject);
                                ApplicationManager.Instance.lines.RemoveAt(j);
                                j -= 1;
                                break;
                            }
                        }

                        /* Find the other junction from the wall */
                        if (ApplicationManager.Instance.walls[i].junctionTwo.position == new Vector2(positionOne.x, positionOne.z))
                        {
                            for (int j = 0; j < ApplicationManager.Instance.junctions.Count; j++)
                            {
                                if (ApplicationManager.Instance.junctions[j].position == ApplicationManager.Instance.walls[i].junctionOne.position)
                                {
                                    junctionOne = ApplicationManager.Instance.junctions[j];
                                    break;
                                }
                            }
                        }
                        else
                        {
                            for (int j = 0; j < ApplicationManager.Instance.junctions.Count; j++)
                            {
                                if (ApplicationManager.Instance.junctions[j].position == ApplicationManager.Instance.walls[i].junctionOne.position)
                                {
                                    junctionTwo = ApplicationManager.Instance.junctions[j];
                                    break;
                                }
                            }
                        }

                        /* Destroy the wall */
                        Destroy(ApplicationManager.Instance.walls[i].gameObject);
                        ApplicationManager.Instance.walls.RemoveAt(i);
                        i -= 1;
                    }
                }
            }

            /* Update door width */
            ApplicationManager.Instance.doors[index].width = value;
            model3D.transform.localScale = new Vector3(model3D.transform.localScale.x, model3D.transform.localScale.y, value);

            /* Replace the removed walls and junctions with the new ones */
            positionOne = model3D.transform.position - (model3D.transform.forward * (model3D.transform.localScale.z + Constant.BUILDING_WIDTH) / 2);
            positionTwo = model3D.transform.position + (model3D.transform.forward * (model3D.transform.localScale.z + Constant.BUILDING_WIDTH) / 2);

            newJunctionOne = new Junction(new Vector2(positionOne.x, positionOne.z), rotationAngleOne, "", true, true);
            newJunctionTwo = new Junction(new Vector2(positionTwo.x, positionTwo.z), rotationAngleTwo, "", true, true);

            new Wall(junctionOne, newJunctionOne, "", true);
            new Wall(junctionTwo, newJunctionTwo, "", true);
        }
        else
        {
            /* If an invalid value was typed in, the width of the door will not change */
            text.text = ApplicationManager.Instance.doors[index].width.ToString();
        }
    }

    /* === OK === */
    public void AddWindow(string width, GameObject model3D)
    {
        Vector3 anchor;

        if (ApplicationManager.Instance.windows.Count == 0)
        {
            anchor = new Vector3(90, -40, 0);
        }
        else
        {
            anchor = new Vector3(90, -40 - ApplicationManager.Instance.windows.Count * 65, 0);
        }

        int count = ApplicationManager.Instance.windows.Count;
        GameObject window = Instantiate(windowsPanel, new Vector3(0, 0, 0), Quaternion.identity);
        window.transform.SetParent(canvasWindowsList.transform, false);
        window.GetComponent<RectTransform>().anchoredPosition = anchor;
        window.transform.Find("WindowTitle").gameObject.GetComponent<TMP_Text>().text = "Window " + (count + 1).ToString();
        window.transform.Find("WidthField").gameObject.GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate {
            UpdateWindowWidth(count, window.transform.Find("WidthField").gameObject.GetComponent<TMP_InputField>(), model3D);
        });
        window.transform.Find("WidthField").gameObject.GetComponent<TMP_InputField>().text = width;
        window.SetActive(true);
    }

    /* === OK === */
    public void UpdateWindowWidth(int index, TMP_InputField text, GameObject model3D)
    {
        float value;

        if (float.TryParse(text.text, out value))
        {
            /* Remove junctions and walls which need to be updated */
            Vector3 positionOne = model3D.transform.position - (model3D.transform.forward * (model3D.transform.localScale.z + Constant.BUILDING_WIDTH) / 2);
            Vector3 positionTwo = model3D.transform.position + (model3D.transform.forward * (model3D.transform.localScale.z + Constant.BUILDING_WIDTH) / 2);
            float rotationAngleOne = -1.0f;
            float rotationAngleTwo = -1.0f;

            /* Find, save the relevant data and remove the two junctions neighbouring the window */
            for (int i = 0; i < ApplicationManager.Instance.junctions.Count; i++)
            {
                if (ApplicationManager.Instance.junctions[i].position == new Vector2(positionOne.x, positionOne.z) ||
                    ApplicationManager.Instance.junctions[i].position == new Vector2(positionTwo.x, positionTwo.z))
                {
                    if (rotationAngleOne == -1.0f)
                    {
                        rotationAngleOne = ApplicationManager.Instance.junctions[i].rotationAngle;
                        Destroy(ApplicationManager.Instance.junctions[i].gameObject);
                        ApplicationManager.Instance.junctions.RemoveAt(i);
                        i -= 1;
                    }
                    else
                    {
                        rotationAngleTwo = ApplicationManager.Instance.junctions[i].rotationAngle;
                        Destroy(ApplicationManager.Instance.junctions[i].gameObject);
                        ApplicationManager.Instance.junctions.RemoveAt(i);
                        i -= 1;
                    }
                }
            }

            Junction junctionOne = new Junction();
            Junction junctionTwo = new Junction();
            Junction newJunctionOne;
            Junction newJunctionTwo;

            /* Find, save the relevant data and remove the two walls neighbouring the window */
            for (int i = 0; i < ApplicationManager.Instance.walls.Count; i++)
            {
                /* Check if the wall has the first junction among the two removed ones */
                if (ApplicationManager.Instance.walls[i].junctionOne.position == new Vector2(positionOne.x, positionOne.z) ||
                    ApplicationManager.Instance.walls[i].junctionOne.position == new Vector2(positionTwo.x, positionTwo.z))
                {
                    /* Remove the lines */
                    for (int j = 0; j < ApplicationManager.Instance.lines.Count; j++)
                    {
                        if (ApplicationManager.Instance.walls[i].line == ApplicationManager.Instance.lines[j])
                        {
                            Destroy(ApplicationManager.Instance.lines[j].gameObject);
                            ApplicationManager.Instance.lines.RemoveAt(j);
                            j -= 1;
                            break;
                        }
                    }

                    /* Find the other junction from the wall */
                    if (ApplicationManager.Instance.walls[i].junctionOne.position == new Vector2(positionOne.x, positionOne.z))
                    {
                        for (int j = 0; j < ApplicationManager.Instance.junctions.Count; j++)
                        {
                            if (ApplicationManager.Instance.junctions[j].position == ApplicationManager.Instance.walls[i].junctionTwo.position)
                            {
                                junctionOne = ApplicationManager.Instance.junctions[j];
                                break;
                            }
                        }
                    }
                    else
                    {
                        for (int j = 0; j < ApplicationManager.Instance.junctions.Count; j++)
                        {
                            if (ApplicationManager.Instance.junctions[j].position == ApplicationManager.Instance.walls[i].junctionTwo.position)
                            {
                                junctionTwo = ApplicationManager.Instance.junctions[j];
                                break;
                            }
                        }
                    }

                    /* Destroy the wall */
                    Destroy(ApplicationManager.Instance.walls[i].gameObject);
                    ApplicationManager.Instance.walls.RemoveAt(i);
                    i -= 1;
                }
                else
                {
                    /* Check if the wall has the second junction among the two removed ones */
                    if (ApplicationManager.Instance.walls[i].junctionTwo.position == new Vector2(positionOne.x, positionOne.z) ||
                        ApplicationManager.Instance.walls[i].junctionTwo.position == new Vector2(positionTwo.x, positionTwo.z))
                    {
                        /* Remove the lines */
                        for (int j = 0; j < ApplicationManager.Instance.lines.Count; j++)
                        {
                            if (ApplicationManager.Instance.walls[i].line == ApplicationManager.Instance.lines[j])
                            {
                                Destroy(ApplicationManager.Instance.lines[j].gameObject);
                                ApplicationManager.Instance.lines.RemoveAt(j);
                                j -= 1;
                                break;
                            }
                        }

                        /* Find the other junction from the wall */
                        if (ApplicationManager.Instance.walls[i].junctionTwo.position == new Vector2(positionOne.x, positionOne.z))
                        {
                            for (int j = 0; j < ApplicationManager.Instance.junctions.Count; j++)
                            {
                                if (ApplicationManager.Instance.junctions[j].position == ApplicationManager.Instance.walls[i].junctionOne.position)
                                {
                                    junctionOne = ApplicationManager.Instance.junctions[j];
                                    break;
                                }
                            }
                        }
                        else
                        {
                            for (int j = 0; j < ApplicationManager.Instance.junctions.Count; j++)
                            {
                                if (ApplicationManager.Instance.junctions[j].position == ApplicationManager.Instance.walls[i].junctionOne.position)
                                {
                                    junctionTwo = ApplicationManager.Instance.junctions[j];
                                    break;
                                }
                            }
                        }

                        /* Destroy the wall */
                        Destroy(ApplicationManager.Instance.walls[i].gameObject);
                        ApplicationManager.Instance.walls.RemoveAt(i);
                        i -= 1;
                    }
                }
            }

            /* Update window width */
            ApplicationManager.Instance.windows[index].width = value;
            model3D.transform.localScale = new Vector3(model3D.transform.localScale.x, model3D.transform.localScale.y, value);

            /* Replace the removed walls and junctions with the new ones */
            positionOne = model3D.transform.position - (model3D.transform.forward * (model3D.transform.localScale.z + Constant.BUILDING_WIDTH) / 2);
            positionTwo = model3D.transform.position + (model3D.transform.forward * (model3D.transform.localScale.z + Constant.BUILDING_WIDTH) / 2);

            newJunctionOne = new Junction(new Vector2(positionOne.x, positionOne.z), rotationAngleOne, "", true, true);
            newJunctionTwo = new Junction(new Vector2(positionTwo.x, positionTwo.z), rotationAngleTwo, "", true, true);

            new Wall(junctionOne, newJunctionOne, "", true);
            new Wall(junctionTwo, newJunctionTwo, "", true);
        }
        else
        {
            /* If an invalid value was typed in, the width of the window will not change */
            text.text = ApplicationManager.Instance.windows[index].width.ToString();
        }
    }

    /* TODO Delete */
    public void DeleteFloor(int entry)
    {

    }

    /* === OK === */
    public void UpdateScaleX(int index, TMP_InputField text)
    {
        float value;

        if (float.TryParse(text.text, out value))
        {
            floors[index].dimensionWidth = float.Parse(text.text);
        }
        else
        {
            text.text = floors[index].dimensionWidth.ToString();
        }
    }

    /* === OK === */
    public void UpdateScaleY(int index, TMP_InputField text)
    {
        float value;

        if (float.TryParse(text.text, out value))
        {
            floors[index].dimensionHeight = float.Parse(text.text);
        }
        else
        {
            text.text = floors[index].dimensionHeight.ToString();
        }
    }

    /* === OK === */
    public void UpdateLevel(int index, TMP_InputField text)
    {
        for (int i = 0; i < ApplicationManager.Instance.itemCategories.Count; i++)
        {
            if (ApplicationManager.Instance.itemCategories[i].itemCategoryName == "Stairs")
            {
                for (int j = 0; j < ApplicationManager.Instance.itemCategories[i].items.Count; j++)
                {
                    if (ApplicationManager.Instance.itemCategories[i].items[j].floor == floors[index].level.ToString())
                    {
                        ApplicationManager.Instance.itemCategories[i].items[j].floor = text.text;
                        canvasStairsList.transform.GetChild(j).transform.Find("FloorField").gameObject.GetComponent<TMP_InputField>().placeholder.GetComponent<TMP_Text>().text = text.text;
                        canvasStairsList.transform.GetChild(j).transform.Find("FloorField").gameObject.GetComponent<TMP_InputField>().text = text.text;
                    }
                }
            }
        }

        /* Update the floor level */
        int level = 0;

        if (int.TryParse(text.text, out level))
        {
            floors[index].level = level;
        }
        else
        {
            text.text = floors[index].level.ToString();
        }    

        for (int i = 0; i < ApplicationManager.Instance.graph.graphList.Count; i++)
        {
            if (ApplicationManager.Instance.graph.graphList[i].floor != floors[index].level)
            {
                ApplicationManager.Instance.graph.graphList[i].floor = floors[index].level;
            }
        }
    }

    /* === OK === */
    public void UpdateHeight(int index, TMP_InputField text)
    {
        float height = 0;

        if (float.TryParse(text.text, out height))
        {
            floors[index].height = height;
        }
        else
        {
            text.text = floors[index].height.ToString();
        }
    }

    public void ClearFloors()
    {
        /* Delete interest points list */
        for (int i = 0; i < interestsMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").childCount; i++)
        {
            Destroy(interestsMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").GetChild(i).gameObject);
        }

        for (int i = 0; i < canvasInterestPointList.transform.childCount; i++)
        {
            Destroy(canvasInterestPointList.transform.GetChild(i).gameObject);
        }

        /* Delete stairs list */
        for (int i = 0; i < stairsMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").childCount; i++)
        {
            Destroy(stairsMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").GetChild(i).gameObject);
        }

        for (int i = 0; i < canvasStairsList.transform.childCount; i++)
        {
            Destroy(canvasStairsList.transform.GetChild(i).gameObject);
        }

        /* Delete elevators list */
        for (int i = 0; i < elevatorMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").childCount; i++)
        {
            Destroy(elevatorMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").GetChild(i).gameObject);
        }

        for (int i = 0; i < canvasElevatorsList.transform.childCount; i++)
        {
            Destroy(canvasElevatorsList.transform.GetChild(i).gameObject);
        }

        /* Delete doors list */
        for (int i = 0; i < doorMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").childCount; i++)
        {
            Destroy(doorMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").GetChild(i).gameObject);
        }

        for (int i = 0; i < canvasDoorsList.transform.childCount; i++)
        {
            Destroy(canvasDoorsList.transform.GetChild(i).gameObject);
        }

        /* Delete windows list */
        for (int i = 0; i < windowMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").childCount; i++)
        {
            Destroy(windowMenu.transform.Find("ItemCategoriesScrollView").Find("Viewport").Find("Content").GetChild(i).gameObject);
        }

        for (int i = 0; i < canvasWindowsList.transform.childCount; i++)
        {
            Destroy(canvasWindowsList.transform.GetChild(i).gameObject);
        }

        for (int i = 0; i < floors.Count; i++)
        {
            /* Save previous map */
            floors[i].junctions.Clear();
            floors[i].walls.Clear();
            floors[i].doors.Clear();
            floors[i].windows.Clear();
            floors[i].lines.Clear();

            foreach (ItemCategory itemCategory in floors[i].items)
            {
                itemCategory.items.Clear();
            }

            floors[i].items.Clear();

            Destroy(floors[i].editPanel);
            Destroy(floors[i].viewPanel);

            ApplicationManager.Instance.stairsCount = 0;
            ApplicationManager.Instance.elevatorCount = 0;
            ApplicationManager.Instance.interestPointCount = 0;
            ApplicationManager.Instance.controlPointCount = 0;
        }

        floors.Clear();
        edit = -1;

        /* Delete previous map */
        foreach (Window window in ApplicationManager.Instance.windows)
        {
            GameObject.Destroy(window.gameObject);
        }

        ApplicationManager.Instance.windows.Clear();

        foreach (Door door in ApplicationManager.Instance.doors)
        {
            GameObject.Destroy(door.gameObject);
        }

        ApplicationManager.Instance.doors.Clear();

        foreach (Wall wall in ApplicationManager.Instance.walls)
        {
            GameObject.Destroy(wall.gameObject);
        }

        ApplicationManager.Instance.walls.Clear();

        foreach (Junction junction in ApplicationManager.Instance.junctions)
        {
            GameObject.Destroy(junction.gameObject);
        }

        ApplicationManager.Instance.junctions.Clear();

        foreach (Line line in ApplicationManager.Instance.lines)
        {
            GameObject.Destroy(line.gameObject);
        }

        ApplicationManager.Instance.lines.Clear();

        foreach (ItemCategory itemCategory in ApplicationManager.Instance.itemCategories)
        {
            foreach (Item item in itemCategory.items)
            {
                GameObject.Destroy(item.gameObject);
            }

            itemCategory.items.Clear();
        }

        ApplicationManager.Instance.itemCategories.Clear();
    }
}
