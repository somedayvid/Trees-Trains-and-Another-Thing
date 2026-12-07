using System.Collections.Generic;
using UnityEngine;
using Frame.Event;
using System.Collections;

public class PuzzleController : MonoBehaviour, IEventReceiver<ClickEvent>
{
    public int level;
    public GameObject canvas;
    public GameObject scene;
    [Header("Config Files")]
    [SerializeField] private TextAsset connectionFile;
    [SerializeField] private TextAsset switchRuleFile;

    [Header("Rules Settings")]
    [SerializeField] private bool allowClickBlockedPath = false;
    [SerializeField] private float victoryResetDelay = 1.0f;

    private LevelGraphData _graph;
    private int _lastId = -1;
    private bool _isWaitingReset = false;

    private readonly List<int> _currentPath = new List<int>();
    private readonly Dictionary<(int, int), bool> _currentPathStates = new Dictionary<(int, int), bool>();

    private void Awake()
    {
        _graph = LevelGraphData.Load(connectionFile, switchRuleFile);
        ResetPathStates();
    }

    private void Start()
    {
        RefreshAllPathVisuals();
    }

    private void OnEnable() => EventBus.Subscribe<ClickEvent>(this);
    private void OnDisable() => EventBus.Unsubscribe<ClickEvent>(this);

    public void OnEvent(ClickEvent e)
    {
        if (_isWaitingReset) return;

        int id = e.ButtonId;

        if (_currentPath.Count == 0)
        {
            if (!_graph.StartNodes.Contains(id)) return;
        }
        else
        {
            if (!_graph.IsConnected(_lastId, id)) return;
            if (!allowClickBlockedPath && !IsPathOpen(_lastId, id))
            {
                Debug.Log($"Path blocked: {_lastId}-{id}");
                return;
            }
        }

        ApplySwitchRules(id);
        _currentPath.Add(id);
        _lastId = id;

        RefreshAllPathVisuals();

        if (_graph.EndNodes.Contains(id))
        {
            OnVictory();
            return;
        }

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
        Debug.Log($"Victory! Path: {string.Join(" -> ", _currentPath)}");
        _isWaitingReset = true;
        Invoke(nameof(ResetToStart), victoryResetDelay);
        scene.transform.position = new Vector3(0,0, -15);
        CutSceneManager csm = FindFirstObjectByType<CutSceneManager>();
        canvas.SetActive(false);
        csm.NextLevel(level);
    }

    public void ResetToStart()
    {
        CancelInvoke(nameof(ResetToStart));
        _isWaitingReset = false;
        _lastId = -1;
        _currentPath.Clear();
        ResetPathStates();
        RefreshAllPathVisuals();
    }

    private void ResetPathStates()
    {
        _currentPathStates.Clear();
        foreach (var kvp in _graph.InitialPathStates)
        {
            _currentPathStates[kvp.Key] = kvp.Value;
        }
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
        if (!_graph.SwitchRules.TryGetValue(buttonId, out var targets)) return;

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
        if (!_graph.Connections.TryGetValue(fromId, out var targets)) return false;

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
}