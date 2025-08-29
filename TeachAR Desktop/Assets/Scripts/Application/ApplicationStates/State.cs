using System.Collections.Generic;

public abstract class State : IListener<IEvent>
{
    private List<IPublisher<IEvent>> publishers = new List<IPublisher<IEvent>>();
    public string stateName;
    private State childState;
    private List<State> states = new List<State>();

    protected abstract void OnEntry();
    protected abstract void OnExit();

    private void OnExitChildren(State state)
    {
        if (state != null)
        {
            OnExitChildren(state.childState);

            state.childState = null;

            state.OnExitAndLog();
        }
    }

    public void ChangeChildState(State state)
    {
        if (!states.Contains(state))
        {
            LogMessage.LogError("State '" + state.stateName + "' is not a child state of state '" + stateName + "'.");
            return;
        }

        OnExitChildren(childState);
        childState = state;

        childState.OnEntryAndLog();
    }

    protected void RestartState()
    {
        OnExitAndLog();
        OnEntryAndLog();
    }

    protected void AddPublisher(IPublisher<IEvent> publisher)
    {
        publishers.Add(publisher);
    }

    protected void AddState(State state)
    {
        states.Add(state);
    }

    protected void OnEntryAndLog()
    {
        LogMessage.LogDebug("Application entered the '" + stateName + "' state.");

        publishers.ForEach(publisher => publisher.AddListener(this));

        OnEntry();
    }

    private void OnExitAndLog()
    {
        LogMessage.LogDebug("Application exited the '" + stateName + "' state.");

        publishers.ForEach(publisher => publisher.RemoveListener(this));

        OnExit();
    }

    public void OnEvent(IEvent iEvent)
    {
        // This is a dummy function: OnEvent had to be implemented from its interface in order
        // for the abstract class 'State' to be recognized as an 'Listener<IEvent>' so we can
        // use 'publisher.AddListener(this)' and 'publisher.RemoveListener(this)'
        throw new System.NotImplementedException();
    }
}
