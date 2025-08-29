using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.IO.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;

public class InfoLogger : MonoBehaviour
{
    private const float TimeStep = 1.0f;
    private float _timer = 0;
    public string fileStamp;
    private DateTime startTime;
    private DateTime currentTime;
    private TimeSpan deltaTime;
    public static InfoLogger Instance { get; private set; }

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

    // Start is called before the first frame update
    void Start()
    {
        fileStamp = DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss");
        startTime = DateTime.Now;
    }

    // Update is called once per frame
    void Update()
    {
        if (Building.Instance.mapSaved == true && Navigation.Instance.end == false)
        {
            currentTime = DateTime.Now;
            deltaTime = currentTime - startTime;

            _timer += Time.deltaTime;

            if (_timer >= TimeStep)
            {
                _timer = 0;
                Save(fileStamp, deltaTime.TotalMilliseconds.ToString());
            }
        }
    }

    void Save(string fileStamp, string timeStamp)
    {
        string fileName = Application.persistentDataPath + "/" + http.Instance.currentUser.buildings[0] + "_" + fileStamp + ".csv";

        if (!File.Exists(fileName))
        {
            using (StreamWriter sw = File.CreateText(fileName))
            {
                int backwards = 0;

                if (Math.Abs(Navigation.Instance.angle) > 135.0f && Math.Abs(Navigation.Instance.angle) <= 180.0f)
                {
                    backwards = 1;
                }

                string line = $"{timeStamp},{Building.Instance.currentFloor},";
                line += $"{UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.x},{UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.z},";
                line += $"{UserMovement.Instance.user.transform.rotation.x},{UserMovement.Instance.user.transform.rotation.y},{UserMovement.Instance.user.transform.rotation.z},{UserMovement.Instance.user.transform.rotation.w},";
                line += $"{Navigation.Instance.graph.graphList[Navigation.Instance.currentPosition].position.x},{Navigation.Instance.graph.graphList[Navigation.Instance.currentPosition].position.y},";
                line += $"{Navigation.Instance.graph.graphList[Navigation.Instance.targetId].position.x},{Navigation.Instance.graph.graphList[Navigation.Instance.targetId].position.y},";
                Vector2 closestPoint = GetClosestPointOnLineSegment(Navigation.Instance.graph.graphList[Navigation.Instance.currentPosition].position, Navigation.Instance.graph.graphList[Navigation.Instance.targetId].position, new Vector2(UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.x, UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.z));
                line += $"{closestPoint.x},{closestPoint.y}";
                line += $"{Navigation.Instance.angle},{backwards}";
                sw.WriteLine(line);
                sw.Flush();
                sw.Close();
            }
        }
        else
        {
            using (StreamWriter sw = File.AppendText(fileName))
            {
                int backwards = 0;

                if (Math.Abs(Navigation.Instance.angle) > 135.0f && Math.Abs(Navigation.Instance.angle) <= 180.0f)
                {
                    backwards = 1;
                }

                string line = $"{timeStamp},{Building.Instance.currentFloor},";
                line += $"{UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.x},{UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.z},";
                line += $"{UserMovement.Instance.user.transform.rotation.x},{UserMovement.Instance.user.transform.rotation.y},{UserMovement.Instance.user.transform.rotation.z},{UserMovement.Instance.user.transform.rotation.w},";
                line += $"{Navigation.Instance.graph.graphList[Navigation.Instance.currentPosition].position.x},{Navigation.Instance.graph.graphList[Navigation.Instance.currentPosition].position.y},";
                line += $"{Navigation.Instance.graph.graphList[Navigation.Instance.targetId].position.x},{Navigation.Instance.graph.graphList[Navigation.Instance.targetId].position.y},";
                Vector2 closestPoint = GetClosestPointOnLineSegment(Navigation.Instance.graph.graphList[Navigation.Instance.currentPosition].position, Navigation.Instance.graph.graphList[Navigation.Instance.targetId].position, new Vector2(UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.x, UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.z));
                line += $"{closestPoint.x},{closestPoint.y},";
                line += $"{Navigation.Instance.angle},{backwards}";
                sw.WriteLine(line);
                sw.Flush();
                sw.Close();
            }
        }
    }

    Vector2 GetClosestPointOnLineSegment(Vector2 point1, Vector2 point2, Vector2 cameraPos)
    {
        Vector2 line = point2 - point1;
        Vector2 toCamera = cameraPos - point1;

        float lengthSquared = line.sqrMagnitude;
        if (lengthSquared == 0f)
            return point1; // point1 and point2 are the same

        // Project vector toCamera onto the line (normalized)
        float t = Vector3.Dot(toCamera, line) / lengthSquared;

        // Clamp t to the [0,1] range to restrict to segment
        t = Mathf.Clamp01(t);

        return point1 + t * line;
    }
}
