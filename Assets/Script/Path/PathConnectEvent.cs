using Frame.Event;


public readonly struct PathConnectEvent : IEvent
{
    public readonly int FromId;
    public readonly int ToId;
    public readonly PathState State;

    public PathConnectEvent(int fromId, int toId, PathState state)
    {
        FromId = fromId;
        ToId = toId;
        State = state;
    }
}