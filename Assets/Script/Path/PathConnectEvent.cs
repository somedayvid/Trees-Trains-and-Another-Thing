using Frame.Event;

public readonly struct PathConnectEvent : IEvent
{
    public readonly int FromId;
    public readonly int ToId;

    public PathConnectEvent(int fromId, int toId)
    {
        FromId = fromId;
        ToId = toId;
    }

}