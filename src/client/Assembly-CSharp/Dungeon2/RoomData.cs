using System;
using System.Collections.Generic;
using System.Text;

namespace Dungeon2
{
	public class RoomData : ICloneable
	{
		public string ModelName;

		public DungeonBuildType BuildType;

		public Dictionary<string, NodeData> Nodes;

		public bool HasData()
		{
			return !string.IsNullOrEmpty(ModelName);
		}

		public NodeData GetNodeData(int x, int y)
		{
			string key = $"$C{x}_{y}";
			return GetNodeData(key);
		}

		public NodeData GetNodeData(string key)
		{
			if (Nodes == null)
			{
				Nodes = new Dictionary<string, NodeData>();
			}
			if (!Nodes.ContainsKey(key))
			{
				NodeData nodeData = new NodeData();
				nodeData.Init(key);
				Nodes[key] = nodeData;
			}
			return Nodes[key];
		}

		public void SetNodeData(int x, int y, NodeData data)
		{
			string key = $"$C{x}_{y}";
			SetNodeData(key, data);
		}

		public void SetNodeData(string key, NodeData data)
		{
			if (Nodes == null)
			{
				Nodes = new Dictionary<string, NodeData>();
			}
			data.KeyName = key;
			Nodes[key] = data;
		}

		public void RemoveNode(string keyName)
		{
			if (Nodes != null && Nodes.ContainsKey(keyName))
			{
				Nodes.Remove(keyName);
			}
		}

		public void Init()
		{
			ModelName = string.Empty;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("ModelName=" + ModelName);
			stringBuilder.AppendLine("BuildType=" + (int)BuildType);
			if (Nodes != null)
			{
				using (Dictionary<string, NodeData>.Enumerator enumerator = Nodes.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						stringBuilder.AppendLine(enumerator.Current.Key + "=" + enumerator.Current.Value.ToString());
					}
				}
			}
			return stringBuilder.ToString();
		}

		public object Clone()
		{
			RoomData roomData = (RoomData)MemberwiseClone();
			if (Nodes != null)
			{
				roomData.Nodes = new Dictionary<string, NodeData>();
				List<string> list = new List<string>(Nodes.Keys);
				for (int i = 0; i < list.Count; i++)
				{
					roomData.Nodes[list[i]] = (NodeData)Nodes[list[i]].Clone();
				}
			}
			return roomData;
		}
	}
}
