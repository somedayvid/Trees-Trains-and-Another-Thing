using System;
using System.Collections.Generic;
using UnityEngine;
using Frame.Event;

public class ResultReceiver : MonoBehaviour, IEventReceiver<ClickEvent>
{
    [Header("configFile")]
    [SerializeField] private TextAsset connectionFile;
    [SerializeField] private TextAsset blockedRuleFile;

    [Header("rules")]
    [SerializeField] private bool allowClickBlockedPath = false;

    private int _step = 0;
    private int _lastId = -1;
    private readonly List<int> _currentPath = new List<int>();
    private readonly Dictionary<int, HashSet<int>> _connections = new Dictionary<int, HashSet<int>>();
    private readonly HashSet<string> _blockedSequences = new HashSet<string>();

    private void Awake()
    {
        LoadConnections();
        LoadBlockedRules();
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
                    _connections[fromId] = new HashSet<int>();

                _connections[fromId].Add(toId);
            }
            else
            {
                Debug.LogWarning($"Connection format mistake: {line}");
            }
        }
    }

    private void LoadBlockedRules()
    {
        _blockedSequences.Clear();
        if (blockedRuleFile == null) return;

        string[] lines = blockedRuleFile.text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith("#")) continue;

            _blockedSequences.Add(line);
        }
    }

    public void OnEvent(ClickEvent e)
    {
        int id = e.ButtonId;

        if (!IsValidForCurrentStep(id)) return;
        if (_step > 0 && !IsConnected(_lastId, id)) return;

        if (_step > 0 && !allowClickBlockedPath)
        {
            string nextSeq = $"{string.Join("-", _currentPath)}-{id}";
            if (_blockedSequences.Contains(nextSeq))
            {
                Debug.Log($"Path blocked: {nextSeq}");
                return;
            }
        }

        _currentPath.Add(id);
        _lastId = id;
        _step++;

        EventBus.Publish(new ClearEvent());
        HighlightConfirmedPaths();

        if (_step < 3)
        {
            HighlightOutgoingPaths(id);
        }
        else
        {
            CheckResult();
            _step = 0;
            _lastId = -1;
            _currentPath.Clear();
        }
    }

    private void HighlightConfirmedPaths()
    {
        for (int i = 0; i < _currentPath.Count - 1; i++)
        {
            string seq = string.Join("-", _currentPath.GetRange(0, i + 2));
            PathState state = _blockedSequences.Contains(seq) ? PathState.Close : PathState.Open;
            EventBus.Publish(new PathConnectEvent(_currentPath[i], _currentPath[i + 1], state));
        }
    }

    private void HighlightOutgoingPaths(int fromId)
    {
        if (!_connections.TryGetValue(fromId, out var targets)) return;

        string prefix = string.Join("-", _currentPath);
        foreach (int toId in targets)
        {
            string seq = $"{prefix}-{toId}";
            PathState state = _blockedSequences.Contains(seq) ? PathState.Close : PathState.Open;
            EventBus.Publish(new PathConnectEvent(fromId, toId, state));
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