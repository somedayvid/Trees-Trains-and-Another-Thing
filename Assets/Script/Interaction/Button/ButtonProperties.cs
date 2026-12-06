using Frame.Event;
using UnityEngine;
using UnityEngine.EventSystems;


public class ButtonProperties : MonoBehaviour,IPointerClickHandler
{
    [SerializeField]
    private int ButtonId; // 按钮的唯一标识符
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }


    // Update is called once per frame
    void Update()
    {
        
    }

public void OnPointerClick(PointerEventData eventData)
    {
        EventBus.Publish(new ClickEvent(ButtonId));
        Debug.Log("Click! ButtonId: " + ButtonId);
    }

public void changeButtonId(int newId)
    {
        ButtonId = newId;
    }

public int GetButtonId()
    {
        return ButtonId;
    }
};
