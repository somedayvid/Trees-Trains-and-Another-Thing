using Frame.Event;
using UnityEngine;
using UnityEngine.EventSystems;


public class ButtonProperties : MonoBehaviour,IPointerClickHandler
{
    [SerializeField]
    private int ButtonId; 
    
    void Start()
    {
        
    }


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
