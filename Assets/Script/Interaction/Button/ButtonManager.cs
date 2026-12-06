using Frame.Event;
using UnityEngine;

public class ButtonManager : MonoBehaviour, IEventReceiver<ClickEvent>
{
    public ButtonProperties[] buttons;

    private void OnEnable() => EventBus.Subscribe(this);
    private void OnDisable() => EventBus.Unsubscribe(this);

    public void OnEvent(ClickEvent e)
    {
        switch (e.ButtonId)
        {
            case 1:

                break;
            case 2:
                break;
            
        }
    }
}