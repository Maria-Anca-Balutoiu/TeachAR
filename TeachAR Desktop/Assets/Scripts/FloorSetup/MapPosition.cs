using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;

public class MapPosition : MonoBehaviour
{
    private bool dragging = false;
    private float distance = 0;

    void OnMouseEnter()
    {
        
    }

    void OnMouseExit()
    {
        
    }

    void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject() == false && ApplicationManager.Instance.junctionCurr == null &&
            ApplicationManager.Instance.wallCurr == null && ApplicationManager.Instance.doorCurr == null &&
            ApplicationManager.Instance.windowCurr == null && ApplicationManager.Instance.itemCurr == null &&
            ApplicationManager.Instance.edgeCurr == null)
        {
            distance = Vector3.Distance(transform.position, Camera.main.transform.position);
            dragging = true;
        }
    }

    void OnMouseUp()
    {
        dragging = false;
    }

    void Update()
    {
        if (dragging == true && FloorList.Instance.edit != -1)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            Vector3 rayPoint = ray.GetPoint(distance);
            transform.position = new Vector3(rayPoint.x, 0, rayPoint.z);
            FloorList.Instance.floors[FloorList.Instance.edit].editPanel.transform.Find("Position").gameObject.GetComponent<TMP_Text>().text = 
                "Position x: " + transform.position.x.ToString("0.00") + " Position y: " + transform.position.z.ToString("0.00");
            FloorList.Instance.floors[FloorList.Instance.edit].mapPosition = transform.position;
        }

        if (FloorList.Instance.edit != -1)
        {
            float widthValue, heightValue;

            if (float.TryParse(FloorList.Instance.floors[FloorList.Instance.edit].editPanel.transform.Find("ScaleX").gameObject.GetComponent<TMP_InputField>().text, out widthValue) &&
                float.TryParse(FloorList.Instance.floors[FloorList.Instance.edit].editPanel.transform.Find("ScaleY").gameObject.GetComponent<TMP_InputField>().text, out heightValue))
            {
                transform.localScale = new Vector3(widthValue, 1, heightValue);
                FloorList.Instance.floors[FloorList.Instance.edit].dimensionWidth = widthValue;
                FloorList.Instance.floors[FloorList.Instance.edit].dimensionHeight = heightValue;
            }

            if (EventSystem.current.currentSelectedGameObject == null ||
                (EventSystem.current.currentSelectedGameObject.GetComponent<TMP_InputField>() == null &&
                EventSystem.current.currentSelectedGameObject.GetComponent<InputField>() == null))
            {
                if (Input.GetKeyDown(KeyCode.R))
                {
                    transform.Rotate(0, 90, 0);
                    int angle = int.Parse(FloorList.Instance.floors[FloorList.Instance.edit].editPanel.transform.Find("Rotation").gameObject.GetComponent<TMP_Text>().text.Split(' ')[1]);
                    angle += 90;

                    if (angle == 360)
                    {
                        angle = 0;
                    }

                    FloorList.Instance.floors[FloorList.Instance.edit].editPanel.transform.Find("Rotation").gameObject.GetComponent<TMP_Text>().text = "Rotation: " + angle.ToString() + " degrees";
                    FloorList.Instance.floors[FloorList.Instance.edit].mapRotation = transform.localRotation;
                }
            }
        }
    }
}
