using UnityEngine;
using Frame.Event;

[RequireComponent(typeof(SpriteRenderer))]
public class PathProperties : MonoBehaviour, IEventReceiver<ClearEvent>, IEventReceiver<PathConnectEvent>
{
    [Header("Start and End")]
    public int startButtonID;
    public int endButtonID;

    [Header("Colors")]
    public Color closedColor = Color.gray; 
    public Color showColor = Color.green;  

    private SpriteRenderer _spriteRenderer;
    private bool _isshow = false;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateVisual();
    }

    private void OnEnable()
    {
        EventBus.Subscribe<ClearEvent>(this);
        EventBus.Subscribe<PathConnectEvent>(this);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<ClearEvent>(this);
        EventBus.Unsubscribe<PathConnectEvent>(this);
    }

    public void OnEvent(ClearEvent e)
    {
        _isshow = false;
        UpdateVisual();
    }

    public void OnEvent(PathConnectEvent e)
    {
        if (e.FromId == startButtonID && e.ToId == endButtonID)
        {
            _isshow = true;
            UpdateVisual();
        }
    }

    private void UpdateVisual()
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = _isshow ? showColor : closedColor;
        }
    }
}