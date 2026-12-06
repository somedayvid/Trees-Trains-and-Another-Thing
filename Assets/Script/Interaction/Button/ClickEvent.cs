using UnityEngine;
using Frame.Event;
public readonly struct ClickEvent : IEvent
{
    public readonly int ButtonId;
    
    public ClickEvent(int ButtonId)
    {
        this.ButtonId = ButtonId;
    }

}
