using System;
using System.Collections.Generic;
using UnityEngine;
public class LevelGraphData
{
    public HashSet<int> StartNodes { get; } = new HashSet<int>();
    public HashSet<int> EndNodes { get; } = new HashSet<int>();
    public Dictionary<int, HashSet<int>> Connections { get; } = new Dictionary<int, HashSet<int>>();
    public Dictionary<(int, int), bool> InitialPathStates { get; } = new Dictionary<(int, int), bool>();
    public Dictionary<int, List<(int, int)>> SwitchRules { get; } = new Dictionary<int, List<(int, int)>>();

    public static LevelGraphData Load(TextAsset connectionFile, TextAsset switchRuleFile)
    {
        var data = new LevelGraphData();
        data.ParseConnections(connectionFile);
        data.ParseSwitchRules(switchRuleFile);
        return data;
    }

    public bool IsConnected(int fromId, int toId)
    {
        return Connections.TryGetValue(fromId, out var targets) && targets.Contains(toId);
    }

    private void ParseConnections(TextAsset connectionFile)
    {
        if (connectionFile == null)
        {
            Debug.LogError("LevelGraphData: missing connectionFile reference.");
            return;
        }

        string[] lines = connectionFile.text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith("#")) continue;

            if (line.StartsWith("START", StringComparison.OrdinalIgnoreCase))
            {
                ParseNodeList(line, StartNodes);
                continue;
            }

            if (line.StartsWith("END", StringComparison.OrdinalIgnoreCase))
            {
                ParseNodeList(line, EndNodes);
                continue;
            }

            string[] stateSplit = line.Split(':');
            string pathPart = stateSplit[0].Trim();
            bool isOpen = stateSplit.Length < 2 || !stateSplit[1].Trim().Equals("close", StringComparison.OrdinalIgnoreCase);

            if (TryParsePath(pathPart, out int fromId, out int toId))
            {
                if (!Connections.ContainsKey(fromId))
                    Connections[fromId] = new HashSet<int>();

                Connections[fromId].Add(toId);
                InitialPathStates[(fromId, toId)] = isOpen;
            }
            else
            {
                Debug.LogWarning($"Connection format mistake: {line}");
            }
        }
    }

    private void ParseSwitchRules(TextAsset switchRuleFile)
    {
        if (switchRuleFile == null) return;

        string[] lines = switchRuleFile.text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith("#")) continue;

            string[] parts = line.Split(':');
            if (parts.Length == 2 && int.TryParse(parts[0].Trim(), out int buttonId))
            {
                if (!SwitchRules.ContainsKey(buttonId))
                    SwitchRules[buttonId] = new List<(int, int)>();

                string[] targets = parts[1].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string target in targets)
                {
                    if (TryParsePath(target.Trim(), out int fromId, out int toId))
                    {
                        SwitchRules[buttonId].Add((fromId, toId));
                    }
                }
            }
            else
            {
                Debug.LogWarning($"SwitchRule format mistake: {line}");
            }
        }
    }

    private static void ParseNodeList(string line, HashSet<int> targetSet)
    {
        string[] parts = line.Split(':');
        if (parts.Length < 2) return;

        foreach (string token in parts[1].Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries))
        {
            if (int.TryParse(token.Trim(), out int nodeId))
                targetSet.Add(nodeId);
        }
    }

    private static bool TryParsePath(string text, out int fromId, out int toId)
    {
        fromId = 0;
        toId = 0;
        string[] nums = text.Split(new[] { '-' }, StringSplitOptions.RemoveEmptyEntries);
        return nums.Length == 2 &&
               int.TryParse(nums[0].Trim(), out fromId) &&
               int.TryParse(nums[1].Trim(), out toId);
    }
}