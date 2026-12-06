using Frame.Event;

public readonly struct SceneLoadEvent : IEvent
{
    public readonly SceneId TargetScene;

    public SceneLoadEvent(SceneId targetScene)
    {
        TargetScene = targetScene;
    }
}