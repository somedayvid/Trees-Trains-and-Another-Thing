using Frame.Event;
using UnityEngine;

public class ButtonManager : MonoBehaviour, IEventReceiver<ClickEvent>
{
    // 在 Inspector 里把 6 个 Button 拖进来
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
                buttons[2].changeButtonId(buttons[2].GetButtonId() + 2);
                break;
            
        }
    }
}