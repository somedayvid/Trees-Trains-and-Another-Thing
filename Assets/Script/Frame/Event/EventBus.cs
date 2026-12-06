using UnityEngine;
using Frame.Event;
using System;
using System.Collections.Generic;

public static class EventBus
{

    private static readonly Dictionary<Type, List<object>> EventDict = new Dictionary<Type, List<object>>();

    public static void Subscribe<TEvent>(IEventReceiver<TEvent> receiver) where TEvent : IEvent
        {
            Type    eventType = typeof(TEvent);
             if (!EventDict.TryGetValue(eventType, out var receivers))
            {
                EventDict[eventType] = new List<object>();
            }
            EventDict[eventType].Add(receiver);
        }

    public static void Unsubscribe<TEvent>(IEventReceiver<TEvent> receiver) where TEvent : IEvent
        {
            Type eventType = typeof(TEvent);
            if (EventDict.TryGetValue(eventType, out var receivers))
            {
                receivers.Remove(receiver);
                if (receivers.Count == 0)
                {
                    EventDict.Remove(eventType);
                }
            }
        }

    public static void Publish<TEvent>(TEvent e) where TEvent : IEvent
        {
            Type eventType = typeof(TEvent);
            if (EventDict.TryGetValue(eventType, out var receivers))
            {
                for (int i = receivers.Count - 1; i >= 0; i--)
                {
                    var receiver = receivers[i];
                    if(receiver is UnityEngine.Object unityObject && unityObject == null)
                    {
                        receivers.Remove(receiver);
                        continue;
                    }
                    if (receiver is IEventReceiver<TEvent> typedReceiver)
                    {
                        typedReceiver.OnEvent(e);
                    }
                }
            }
            if(receivers.Count == 0)
            {
                EventDict.Remove(eventType);
            }
        }
}