using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IListener<in T>
{
    public void OnEvent(T iEvent);
}
