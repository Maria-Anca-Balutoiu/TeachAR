using UnityEngine;
using UnityEngine.UI;

public class BehaviorTransition
{
    public BehaviorTransitionType type;
    public BehaviorNode fromNode;
    public BehaviorNode toNode;
    public GameObject gameObject;

    public BehaviorTransition(BehaviorRole behaviorRole, BehaviorTransitionType type, BehaviorNode fromNode, BehaviorNode toNode)
    {
        this.type = type;
        this.fromNode = fromNode;
        this.toNode = toNode;

        AddTransitionsToNodes();

        behaviorRole.behaviorTransitions.Add(this);

        gameObject = GameObject.Instantiate(ApplicationManager.Instance.behaviorTransitionPrefab, ApplicationManager.Instance.defineBehaviorPanel.transform);
        gameObject.GetComponent<BehaviorTransitionReference>().behaviorTransition = this;
        gameObject.transform.GetChild(0).GetComponent<Image>().sprite = ApplicationManager.Instance.behaviorTransitionHeadSprites[type];
        gameObject.transform.GetChild(1).GetComponent<Image>().sprite = ApplicationManager.Instance.behaviorTransitionTailSprites[type];

        UpdateGameObject();
    }

    public void UpdateGameObject()
    {
        float transitionImageScaleFactor = 100f;
        float distance = Vector2.Distance(fromNode.position, toNode.position) - 60f;
        gameObject.transform.GetChild(0).localPosition = new Vector2(0.5f * distance, 0f);
        gameObject.transform.GetChild(1).localScale = new Vector2(distance / transitionImageScaleFactor, 0.15f);
        gameObject.transform.position = (fromNode.position + toNode.position) / 2;
        gameObject.transform.rotation = Quaternion.AngleAxis(Mathf.Rad2Deg * Mathf.Atan2(toNode.position.y - fromNode.position.y, toNode.position.x - fromNode.position.x), Vector3.forward);
    }

    public void DeleteTransition()
    {
        RemoveTransitionsFromNodes();

        ApplicationManager.Instance.behaviorRoleCurr.behaviorTransitions.Remove(this);

        GameObject.Destroy(gameObject);
    }

    public void AddTransitionsToNodes()
    {
        if (type == BehaviorTransitionType.ACTIVITY_TRANSITION) fromNode.transitionOut = this;
        else if (type == BehaviorTransitionType.DECISION_TRANSITION_TRUE) fromNode.transitionTrueOut = this;
        else if (type == BehaviorTransitionType.DECISION_TRANSITION_FALSE) fromNode.transitionFalseOut = this;

        fromNode.UpdateValidity();
        toNode.UpdateValidity();

        toNode.transitionsIn.Add(this);
    }

    public void RemoveTransitionsFromNodes()
    {
        if (type == BehaviorTransitionType.ACTIVITY_TRANSITION) fromNode.transitionOut = null;
        else if (type == BehaviorTransitionType.DECISION_TRANSITION_TRUE) fromNode.transitionTrueOut = null;
        else if (type == BehaviorTransitionType.DECISION_TRANSITION_FALSE) fromNode.transitionFalseOut = null;

        fromNode.UpdateValidity();
        toNode.UpdateValidity();

        toNode.transitionsIn.Remove(this);
    }
}
