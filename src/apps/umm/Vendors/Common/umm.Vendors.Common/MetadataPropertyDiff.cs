using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;

namespace umm.Vendors.Common;

public static class MetadataPropertyDiff
{
    public static ImmutableArray<MetadataPropertyChange> DiffJsonNodes<T>(T oldItem, T newItem, JsonTypeInfo<T> jsonTypeInfo)
    {
        ImmutableArray<MetadataPropertyChange>.Builder builder = ImmutableArray.CreateBuilder<MetadataPropertyChange>();
        JsonNode? oldNode = JsonSerializer.SerializeToNode(oldItem, jsonTypeInfo);
        JsonNode? newNode = JsonSerializer.SerializeToNode(newItem, jsonTypeInfo);
        DiffJsonNodes(oldNode, newNode, builder);
        return builder.ToImmutable();
    }

    private static void DiffJsonNodes(JsonNode? oldNode, JsonNode? newNode, ICollection<MetadataPropertyChange> changes)
    {
        string path;
        if (oldNode is not null)
        {
            path = oldNode.GetPath();
            if (newNode is null)
            {
                changes.Add(new(path, ConvertToString(oldNode), null));
                return;
            }
        }
        else if (newNode is not null)
        {
            path = newNode.GetPath();
            if (oldNode is null)
            {
                changes.Add(new(path, null, ConvertToString(newNode)));
                return;
            }
        }
        else
        {
            return;
        }
        JsonValueKind oldValueKind = oldNode.GetValueKind();
        JsonValueKind newValueKind = newNode.GetValueKind();
        if (oldValueKind is JsonValueKind.True or JsonValueKind.False && newValueKind is JsonValueKind.True or JsonValueKind.False)
        {
            bool oldValue = oldNode.GetValue<bool>();
            bool newValue = newNode.GetValue<bool>();
            if (oldValue != newValue)
            {
                changes.Add(new(path, ConvertToString(oldNode), ConvertToString(newNode)));
            }
        }
        else if (oldValueKind != newValueKind)
        {
            changes.Add(new($"{path}({nameof(JsonValueKind)})", oldValueKind.ToString(), newValueKind.ToString()));
        }
        else if (oldValueKind == JsonValueKind.String)
        {
            string oldValue = oldNode.GetValue<string>();
            string newValue = newNode.GetValue<string>();
            if (oldValue != newValue)
            {
                changes.Add(new(path, ConvertToString(oldNode), ConvertToString(newNode)));
            }
        }
        else if (oldValueKind == JsonValueKind.Number)
        {
            double oldValue = oldNode.GetValue<double>();
            double newValue = newNode.GetValue<double>();
            if (oldValue != newValue)
            {
                changes.Add(new(path, ConvertToString(oldNode), ConvertToString(newNode)));
            }
        }
        else if (oldValueKind == JsonValueKind.Array)
        {
            JsonArray oldArray = oldNode.AsArray();
            JsonArray newArray = newNode.AsArray();
            for (int i = 0; i < Math.Max(oldArray.Count, newArray.Count); i++)
            {
                JsonNode? oldArrayNode = i < oldArray.Count ? oldArray[i] : null;
                JsonNode? newArrayNode = i < newArray.Count ? newArray[i] : null;
                DiffJsonNodes(oldArrayNode, newArrayNode, changes);
            }
        }
        else if (oldValueKind == JsonValueKind.Object)
        {
            JsonObject oldObject = oldNode.AsObject();
            JsonObject newObject = newNode.AsObject();
            SortedSet<string> allPropertyNames = [.. oldObject.Concat(newObject).Select(kvp => kvp.Key)];
            foreach (string propertyName in allPropertyNames)
            {
                JsonNode? oldObjectNode = oldObject[propertyName];
                JsonNode? newObjectNode = newObject[propertyName];
                DiffJsonNodes(oldObjectNode, newObjectNode, changes);
            }
        }
        else
        {
            throw new InvalidOperationException($"Unhandled {nameof(JsonValueKind)} {oldValueKind}");
        }
    }

    private static string? ConvertToString(JsonNode jsonNode) => jsonNode.GetValueKind() switch
    {
        JsonValueKind.Undefined => null,
        JsonValueKind.Object => jsonNode.ToJsonString(),
        JsonValueKind.Array => jsonNode.ToJsonString(),
        JsonValueKind.String => jsonNode.GetValue<string>(),
        JsonValueKind.Number => jsonNode.ToJsonString(),
        JsonValueKind.True => true.ToString(),
        JsonValueKind.False => false.ToString(),
        JsonValueKind.Null => null,
        _ => jsonNode.ToJsonString(),
    };
}
