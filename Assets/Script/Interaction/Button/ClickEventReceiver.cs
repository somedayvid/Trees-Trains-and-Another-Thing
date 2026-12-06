using UnityEngine;
using Frame.Event;

// 把 SquareClickEvent 换成你实际定义的事件名
public class TestReceiver : MonoBehaviour, IEventReceiver<ClickEvent>
{
    private void OnEnable()
    {
        EventBus.Subscribe(this);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe(this);
    }

    public void OnEvent(ClickEvent e)
    {
        Debug.Log("收到点击事件了！");
    }
}