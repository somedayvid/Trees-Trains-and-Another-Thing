using System;
using System.Collections.Generic;
using UnityEngine;
using Frame.Event;

public class ResultReceiver : MonoBehaviour, IEventReceiver<ClickEvent>
{
    [Header("File")]
    [SerializeField] private TextAsset connectionFile;
    [SerializeField] private TextAsset switchRuleFile;

    [Header("Rules Settings")]
    [SerializeField] private bool allowClickBlockedPath = false;

    private int _lastId = -1;
    private readonly List<int> _currentPath = new List<int>();

    private readonly HashSet<int> _startNodes = new HashSet<int>();
    private readonly HashSet<int> _endNodes = new HashSet<int>();
    private readonly Dictionary<int, HashSet<int>> _connections = new Dictionary<int, HashSet<int>>();

    private readonly Dictionary<(int, int), bool> _initialPathStates = new Dictionary<(int, int), bool>();
    private readonly Dictionary<(int, int), bool> _currentPathStates = new Dictionary<(int, int), bool>();

    private readonly Dictionary<int, List<(int, int)>> _switchRules = new Dictionary<int, List<(int, int)>>();

    private void Awake()
    {
        LoadConnections();
        LoadSwitchRules();
        ResetPathStates();
    }

    private void Start()
    {
        RefreshAllPathVisuals();
    }

    private void OnEnable() => EventBus.Subscribe<ClickEvent>(this);
    private void OnDisable() => EventBus.Unsubscribe<ClickEvent>(this);

    private void LoadConnections()
    {
        _startNodes.Clear();
        _endNodes.Clear();
        _connections.Clear();
        _initialPathStates.Clear();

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

            if (line.StartsWith("START", StringComparison.OrdinalIgnoreCase))
            {
                ParseNodeList(line, _startNodes);
                continue;
            }

            if (line.StartsWith("END", StringComparison.OrdinalIgnoreCase))
            {
                ParseNodeList(line, _endNodes);
                continue;
            }

            string[] stateSplit = line.Split(':');
            string pathPart = stateSplit[0].Trim();
            bool isOpen = stateSplit.Length < 2 || !stateSplit[1].Trim().Equals("close", StringComparison.OrdinalIgnoreCase);

            if (TryParsePath(pathPart, out int fromId, out int toId))
            {
                if (!_connections.ContainsKey(fromId))
                    _connections[fromId] = new HashSet<int>();

                _connections[fromId].Add(toId);
                _initialPathStates[(fromId, toId)] = isOpen;
            }
            else
            {
                Debug.LogWarning($"Connection format mistake: {line}");
            }
        }
    }

    private void LoadSwitchRules()
    {
        _switchRules.Clear();
        if (switchRuleFile == null) return;

        string[] lines = switchRuleFile.text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith("#")) continue;

            string[] parts = line.Split(':');
            if (parts.Length == 2 && int.TryParse(parts[0].Trim(), out int buttonId))
            {
                if (!_switchRules.ContainsKey(buttonId))
                    _switchRules[buttonId] = new List<(int, int)>();

                string[] targets = parts[1].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string target in targets)
                {
                    if (TryParsePath(target.Trim(), out int fromId, out int toId))
                    {
                        _switchRules[buttonId].Add((fromId, toId));
                    }
                }
            }
            else
            {
                Debug.LogWarning($"SwitchRule format mistake: {line}");
            }
        }
    }

    private void ParseNodeList(string line, HashSet<int> targetSet)
    {
        string[] parts = line.Split(':');
        if (parts.Length < 2) return;

        foreach (string token in parts[1].Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries))
        {
            if (int.TryParse(token.Trim(), out int nodeId))
                targetSet.Add(nodeId);
        }
    }

    private bool TryParsePath(string text, out int fromId, out int toId)
    {
        fromId = 0;
        toId = 0;
        string[] nums = text.Split(new[] { '-' }, StringSplitOptions.RemoveEmptyEntries);
        return nums.Length == 2 &&
               int.TryParse(nums[0].Trim(), out fromId) &&
               int.TryParse(nums[1].Trim(), out toId);
    }

    private void ResetPathStates()
    {
        _currentPathStates.Clear();
        foreach (var kvp in _initialPathStates)
        {
            _currentPathStates[kvp.Key] = kvp.Value;
        }
    }

    public void OnEvent(ClickEvent e)
    {
        int id = e.ButtonId;

        if (_currentPath.Count == 0)
        {
            if (!_startNodes.Contains(id)) return;
        }
        else
        {
            if (!IsConnected(_lastId, id)) return;
            if (!allowClickBlockedPath && !IsPathOpen(_lastId, id)) //block the path if it's closed and not allowed to click
            {
                Debug.Log($"Path blocked: {_lastId}-{id}");
                return;
            }
        }

        ApplySwitchRules(id);

        _currentPath.Add(id);
        _lastId = id;

        // refresh the visual representation of all paths based on the current state
        RefreshAllPathVisuals();

        // check if the current button is an end node, if so, trigger victory
        if (_endNodes.Contains(id))
        {
            OnVictory();
            return;
        }

        // check if there are any open outgoing paths from the current button, if not, reset the path
        if (!HasAnyOpenOutgoingPath(id))
        {
            Debug.Log("Dead end! Click a start button to restart.");
            _lastId = -1;
            _currentPath.Clear();
            ResetPathStates();
        }
    }

private void OnVictory()
{
    Debug.Log("Victory! You've reached an end node.");
    Invoke(nameof(ResetToStart), 1.0f); 
}

    public void ResetToStart()
    {
        _lastId = -1;
        _currentPath.Clear();
        ResetPathStates();
        RefreshAllPathVisuals();
    }

    private void RefreshAllPathVisuals()
    {
        EventBus.Publish(new ClearEvent());

        foreach (var kvp in _currentPathStates)
        {
            if (!kvp.Value)
            {
                EventBus.Publish(new PathConnectEvent(kvp.Key.Item1, kvp.Key.Item2, PathState.Close));
            }
        }

        for (int i = 0; i < _currentPath.Count - 1; i++)
        {
            EventBus.Publish(new PathConnectEvent(_currentPath[i], _currentPath[i + 1], PathState.Open));
        }
    }

    private void ApplySwitchRules(int buttonId)
    {
        if (!_switchRules.TryGetValue(buttonId, out var targets)) return;

        foreach (var path in targets)
        {
            if (_currentPathStates.TryGetValue(path, out bool currentOpen))
            {
                _currentPathStates[path] = !currentOpen;
            }
        }
    }

    private bool HasAnyOpenOutgoingPath(int fromId)
    {
        if (!_connections.TryGetValue(fromId, out var targets)) return false;

        foreach (int toId in targets)
        {
            if (IsPathOpen(fromId, toId)) return true;
        }
        return false;
    }

    private bool IsPathOpen(int fromId, int toId)
    {
        return _currentPathStates.TryGetValue((fromId, toId), out bool isOpen) && isOpen;
    }

    private bool IsConnected(int fromId, int toId)
    {
        return _connections.TryGetValue(fromId, out var targets) && targets.Contains(toId);
    }
}