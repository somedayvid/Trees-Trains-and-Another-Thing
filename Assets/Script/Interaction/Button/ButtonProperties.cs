using Frame.Event;
using UnityEngine;
using UnityEngine.EventSystems;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class ButtonProperties : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private int ButtonId;
    public string stationName;
    private GUIStyle _guiStyle;

    public void OnPointerClick(PointerEventData eventData)
    {
        EventBus.Publish(new ClickEvent(ButtonId));
        AudioManager.Get()?.PlayAudioBit("click");
        Debug.Log("Click! ButtonId: " + ButtonId);
    }

    public void changeButtonId(int newId) => ButtonId = newId;
    public int GetButtonId() => ButtonId;

    private void OnGUI()
    {
        if (Camera.main == null) return;

        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);
        if (screenPos.z < 0) return;

        if (_guiStyle == null)
        {
            _guiStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 24,
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold
            };
            _guiStyle.normal.textColor = Color.black; 
        }

        Rect rect = new Rect(screenPos.x - 25, Screen.height - screenPos.y - 25, 50, 50);
        GUI.Label(rect, ButtonId.ToString(), _guiStyle);
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        var style = new GUIStyle
        {
            fontSize = 20,
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        style.normal.textColor = Color.black;
        Handles.Label(transform.position, ButtonId.ToString(), style);
    }
#endif
}