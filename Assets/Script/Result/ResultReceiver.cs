using System;
using System.Collections.Generic;
using UnityEngine;
using Frame.Event;

public class ResultReceiver : MonoBehaviour, IEventReceiver<ClickEvent>
{
    [SerializeField] private TextAsset connectionFile;

    private int _step = 0;
    private int _lastId = -1;
    private readonly List<int> _currentPath = new List<int>();
    private readonly Dictionary<int, HashSet<int>> _connections = new Dictionary<int, HashSet<int>>();

    private void Awake()
    {
        LoadConnections();
    }

    private void OnEnable() => EventBus.Subscribe<ClickEvent>(this);
    private void OnDisable() => EventBus.Unsubscribe<ClickEvent>(this);

    private void LoadConnections()
    {
        _connections.Clear();
        if (connectionFile == null)
        {
            Debug.LogError("ResultReceiver miss connectionFile reference.");
            return;
        }

        string[] lines = connectionFile.text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();

            if (string.IsNullOrEmpty(line) || line.StartsWith("#")) continue;

            string[] parts = line.Split(new[] { '-', ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 2 &&
                int.TryParse(parts[0].Trim(), out int fromId) &&
                int.TryParse(parts[1].Trim(), out int toId))
            {
                if (!_connections.ContainsKey(fromId))
                {
                    _connections[fromId] = new HashSet<int>();
                }
                _connections[fromId].Add(toId);
            }
            else
            {
                Debug.LogWarning($"Mistake about {line}");
            }
        }
    }

    public void OnEvent(ClickEvent e)
    {
        int id = e.ButtonId;

        if (!IsValidForCurrentStep(id)) return;

        if (_step > 0 && !IsConnected(_lastId, id)) return;

        if (_step == 0)
        {
            EventBus.Publish(new ClearEvent());
        }
        else
        {
            EventBus.Publish(new PathConnectEvent(_lastId, id));
        }

        _currentPath.Add(id);
        _lastId = id;
        _step++;

        if (_step == 3)
        {
            CheckResult();
            _step = 0;
            _lastId = -1;
            _currentPath.Clear();
        }
    }

    private bool IsValidForCurrentStep(int id)
    {
        return _step switch
        {
            0 => id == 1 || id == 2,
            1 => id == 3 || id == 4,
            2 => id == 5 || id == 6,
            _ => false
        };
    }

    private bool IsConnected(int fromId, int toId)
    {
        return _connections.TryGetValue(fromId, out var targets) && targets.Contains(toId);
    }

    private void CheckResult()
    {
        string result = string.Join("", _currentPath);
        Debug.Log($"This turn: {result}");
    }
}