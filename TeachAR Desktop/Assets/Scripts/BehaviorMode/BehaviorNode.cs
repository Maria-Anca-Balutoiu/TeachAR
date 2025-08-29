using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BehaviorNode
{
    public int id;
    public bool isValid;
    public Sprite sprite;
    public BehaviorRole behaviorRole;
    public BehaviorNodeType type;
    public Vector2 position;
    public GameObject gameObject;
    public BehaviorTransition transitionOut;
    public BehaviorTransition transitionTrueOut;
    public BehaviorTransition transitionFalseOut;
    public List<BehaviorTransition> transitionsIn;
    public int activityDuration;
    public ItemCategory itemTarget;

    public BehaviorNode(BehaviorRole behaviorRole, BehaviorNodeType type, Vector2 position)
    {
        this.sprite = ApplicationManager.Instance.behaviorNodeSprites[type];
        this.behaviorRole = behaviorRole;
        this.activityDuration = 60;
        this.itemTarget = null;
        this.type = type;
        this.position = position;
        transitionsIn = new List<BehaviorTransition>();

        behaviorRole.behaviorNodes.Add(this);

        gameObject = GameObject.Instantiate(ApplicationManager.Instance.behaviorNodePrefab, ApplicationManager.Instance.defineBehaviorPanel.transform);
        gameObject.GetComponent<BehaviorNodeReference>().behaviorNode = this;
        gameObject.transform.position = position;

        UpdateSprite(sprite);
        UpdateValidity();
    }

    public void UpdateGameObject(Vector2 position)
    {
        this.position = position;

        gameObject.transform.position = position;

        if(transitionOut != null) transitionOut.UpdateGameObject();
        if (transitionTrueOut != null) transitionTrueOut.UpdateGameObject();
        if (transitionFalseOut != null) transitionFalseOut.UpdateGameObject();

        foreach (BehaviorTransition transition in transitionsIn)
        {
            transition.UpdateGameObject();
        }
    }

    public void UpdateSprite(Sprite sprite)
    {
        this.sprite = sprite;
        gameObject.transform.GetChild(0).GetComponent<Image>().sprite = sprite;
    }

    public void UpdateValidity()
    {
        if(type == BehaviorNodeType.START_NODE)
        {
            isValid = (transitionsIn.Count == 0 && transitionOut != null);

            gameObject.GetComponent<BehaviorNodeReference>().nodeWarning.SetActive(!isValid);
        }
        else if(type == BehaviorNodeType.STOP_NODE)
        {
            isValid = (transitionOut == null);

            gameObject.GetComponent<BehaviorNodeReference>().nodeWarning.SetActive(!isValid);
        }
        else if (type == BehaviorNodeType.ACTIVITY_NODE)
        {
            isValid = (transitionsIn.Count > 0 && transitionOut != null && activityDuration >= 0 && itemTarget != null);

            gameObject.GetComponent<BehaviorNodeReference>().nodeWarning.SetActive(!isValid);
        }
        else if (type == BehaviorNodeType.DECISION_NODE)
        {
            isValid = (transitionsIn.Count > 0 && transitionTrueOut != null && transitionFalseOut != null);

            gameObject.GetComponent<BehaviorNodeReference>().nodeWarning.SetActive(!isValid);
        }
    }
}
