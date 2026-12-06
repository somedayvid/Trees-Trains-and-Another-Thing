using UnityEngine;
using Frame.Event;

[RequireComponent(typeof(SpriteRenderer))]
public class PathProperties : MonoBehaviour, IEventReceiver<ClearEvent>, IEventReceiver<PathConnectEvent>
{
    [Header("Start and End")]
    public int startButtonID;
    public int endButtonID;

    [Header("Colors")]
    [SerializeField] private Color inactiveColor = Color.gray;
    [SerializeField] private Color openColor = Color.green;
    [SerializeField] private Color closeColor = Color.red;

    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        SetState(PathState.Inactive);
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
        SetState(PathState.Inactive);
    }

    public void OnEvent(PathConnectEvent e)
    {
        if (startButtonID == e.FromId && endButtonID == e.ToId)
        {
            SetState(e.State);
        }
    }

    private void SetState(PathState state)
    {
        if (_spriteRenderer == null) return;

        _spriteRenderer.color = state switch
        {
            PathState.Open => openColor,
            PathState.Close => closeColor,
            _ => inactiveColor
        };
    }
}