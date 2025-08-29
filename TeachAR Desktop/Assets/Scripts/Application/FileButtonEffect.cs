using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FileButtonEffect : MonoBehaviour
{
	void Update()
	{
		if (EventSystem.current.currentSelectedGameObject == gameObject)
		{
			transform.GetChild(0).GetComponent<Text>().color = new Color(1, 1, 1);
		}
		else
		{
			transform.GetChild(0).GetComponent<Text>().color = new Color(0, 0, 0);
		}
	}
}
