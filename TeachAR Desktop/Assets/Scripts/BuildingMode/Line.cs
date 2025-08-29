using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Line
{
	public GameObject gameObject;
	public float a;
	public float b;
	public float c;
	public Vector2 start;
	public Vector2 end;

	public Line(Vector2 start, Vector2 end)
	{
		this.start = start;
		this.end = end;

		gameObject = GameObject.Instantiate(ApplicationManager.Instance.linePrefab, ApplicationManager.Instance.buildingsContainer.transform);
		UpdateGameObject(start, end);
		gameObject.transform.GetChild(0).GetComponent<MeshRenderer>().enabled = false;
	}

	public Line(float a, float b, float c)
	{
		this.a = a;
		this.b = b;
		this.c = c;
	}

	public void UpdateGameObject(Vector2 start, Vector2 end)
	{
		this.a = end.y - start.y;
		this.b = start.x - end.x;
		this.c = end.x * start.y - end.y * start.x;

		Vector2 midpoint = (start + end) / 2;

		gameObject.transform.position = new Vector3(midpoint.x, 0.001f, midpoint.y);
		gameObject.transform.LookAt(new Vector3(start.x, 0.001f, start.y));
	}

	public static Line GetPerpendicularToLineThroughPoint(Line l, Vector2 p)
	{
		return new Line(-l.b, l.a, l.b * p.x - l.a * p.y);
	}

	public static Vector3 GetLinesIntersection(Line l, Line k)
	{
		float num2 = l.b * l.a * k.b - k.a * l.b * l.b;

		if (num2 > 0.0001f || num2 < -0.0001f)
		{
			return new Vector3((l.c * k.b - k.c * l.b) / (k.a * l.b - l.a * k.b), 2.001f, (l.c * k.a * l.b - l.a * l.b * k.c) / num2);
		}
		else
		{
			return new Vector3((l.c * k.b - k.c * l.b) / (k.a * l.b - l.a * k.b), 2.001f, (l.c * k.a * l.b - l.a * l.b * k.c) / 0.0001f);
		}
	}
}
