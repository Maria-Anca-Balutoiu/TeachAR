using Dummiesman;
using System.IO;
using UnityEngine;

public class ObjFromFile : MonoBehaviour
{
    public GameObject infoPoint;
    string objPath = string.Empty;
    string error = string.Empty;
    GameObject loadedObject;

    void OnGUI() {
        objPath = GUI.TextField(new Rect(0, 0, 256, 32), objPath);

        GUI.Label(new Rect(0, 0, 256, 32), "Obj Path:");
        if(GUI.Button(new Rect(256, 32, 64, 32), "Load File"))
        {
            //file path
            if (!File.Exists(objPath))
            {
                error = "File doesn't exist.";
            }else{
                if(loadedObject != null)            
                    Destroy(loadedObject);
                loadedObject = new OBJLoader().Load(objPath, "");
                
                if (loadedObject.transform.childCount > 0)
                {
                    foreach (Transform child in loadedObject.transform)
                    {
                        ScaleToFit(child);
                    }
                }
                loadedObject.transform.SetParent(infoPoint.transform.GetChild(4).GetChild(1));
                loadedObject.transform.localScale = new Vector3(1, 1, 1);
                loadedObject.transform.localPosition = new Vector3(0, 0, 0);
                Debug.Log(loadedObject.transform.GetChild(0).localScale);
                error = string.Empty;
            }
        }

        if(!string.IsNullOrWhiteSpace(error))
        {
            GUI.color = Color.red;
            GUI.Box(new Rect(0, 64, 256 + 64, 32), error);
            GUI.color = Color.white;
        }
    }

    void ScaleToFit(Transform child)
    {
        // get the size of the child object
        if (child.GetComponent<Renderer>())
        {
            Debug.Log("once");
            Vector3 childSize = child.GetComponent<Renderer>().bounds.size;

            // get the size of the container
            Vector3 containerSize = infoPoint.transform.GetChild(4).GetChild(1).transform.localScale * infoPoint.transform.GetChild(4).transform.localScale.x * infoPoint.transform.localScale.x;
            Debug.Log(containerSize);
            // if the child object is larger than the container, scale it down
            if (childSize.x > containerSize.x || childSize.y > containerSize.y || childSize.z > containerSize.z)
            {
                // scale the child object down to fit within the container
                child.localScale = new Vector3(
                    Mathf.Min(childSize.x / containerSize.x, containerSize.x / 20),
                    Mathf.Min(childSize.y / containerSize.y, containerSize.x / 20),
                    Mathf.Min(childSize.z / containerSize.z, containerSize.x / 20)
                );
            }

            // move the child object to the completeNode object
            //child.SetParent(infoPoint.transform.GetChild(4).GetChild(1).transform, true);

            // set the position of the child object to the center of the container
            //child.position = infoPoint.transform.GetChild(4).GetChild(1).transform.position + containerSize / 2;

            // set the position of the child object to the center
            //child.transform.localPosition = new Vector3(0, 0, 0);
        }
    }
}
