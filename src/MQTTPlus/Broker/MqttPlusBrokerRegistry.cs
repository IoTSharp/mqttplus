using System.Collections.Concurrent;
using MQTTPlus.Management;

namespace MQTTPlus.Broker;

public sealed record MqttPlusBrokerNode(
    string Id,
    string GroupId,
    int Weight,
    bool Enabled,
    string Kind);

public sealed class MqttPlusBrokerRegistry
{
    private readonly ConcurrentDictionary<string, MqttPlusBrokerNode> _nodes = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, Cursor> _cursors = new(StringComparer.Ordinal);

    private sealed class Cursor
    {
        public long Value;
    }

    public void Replace(IEnumerable<MqttPlusBrokerNode> nodes)
    {
        var snapshot = nodes
            .Where(node => !string.IsNullOrWhiteSpace(node.Id))
            .ToDictionary(node => node.Id, StringComparer.Ordinal);

        foreach (var existing in _nodes.Keys)
        {
            if (!snapshot.ContainsKey(existing))
            {
                _nodes.TryRemove(existing, out _);
            }
        }

        foreach (var node in snapshot.Values)
        {
            _nodes[node.Id] = node;
        }
    }

    public IReadOnlyList<MqttPlusBrokerNode> GetAll()
    {
        return _nodes.Values
            .OrderBy(node => node.GroupId, StringComparer.Ordinal)
            .ThenBy(node => node.Id, StringComparer.Ordinal)
            .ToArray();
    }

    public MqttPlusBrokerNode? Select(string groupId)
    {
        var candidates = _nodes.Values
            .Where(node => node.Enabled &&
                           string.Equals(node.GroupId, groupId, StringComparison.Ordinal) &&
                           node.Weight > 0)
            .OrderBy(node => node.Id, StringComparer.Ordinal)
            .ToArray();

        if (candidates.Length == 0)
        {
            return null;
        }

        var totalWeight = candidates.Sum(node => node.Weight);
        var cursorState = _cursors.GetOrAdd(groupId, _ => new Cursor());
        var cursor = (int)(Math.Abs(Interlocked.Increment(ref cursorState.Value) - 1) % totalWeight);

        foreach (var candidate in candidates)
        {
            if (cursor < candidate.Weight)
            {
                return candidate;
            }

            cursor -= candidate.Weight;
        }

        return candidates[^1];
    }
}
