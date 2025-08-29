using System.Diagnostics;
using UnityEngine;
public class Publisher<T> : IPublisher<T>
{
    private static Publisher<T> instance = null;

    public static Publisher<T> Instance { get { if (instance == null) { instance = new Publisher<T>(); } return instance; } }

    private Publisher() { }

    private IListener<T> listener = null;

    public void AddListener(IListener<T> listener)
    {
        this.listener = listener;
    }

    public void RemoveListener(IListener<T> listener)
    {
        this.listener = null;
    }

    public void NotifyListener(T iEvent)
    {
        if (listener != null)
        {
            listener.OnEvent(iEvent);
        }
    }
}