using System.Collections.Generic;

namespace Dungeon2
{
	public class FloorData
	{
		public Dictionary<int, FloorNodeData> Rooms;

		public Dictionary<string, List<string>> Models;

		public int GenerateTime;

		public bool HasData()
		{
			return Rooms != null && Rooms.Count > 0;
		}

		public FloorNodeData GetNodeData(int nodeId)
		{
			if (Rooms == null)
			{
				Rooms = new Dictionary<int, FloorNodeData>();
			}
			if (!Rooms.ContainsKey(nodeId))
			{
				FloorNodeData value = new FloorNodeData();
				Rooms[nodeId] = value;
			}
			return Rooms[nodeId];
		}

		public void SetNodeData(int nodeId, FloorNodeData data)
		{
			if (Rooms == null)
			{
				Rooms = new Dictionary<int, FloorNodeData>();
			}
			Rooms[nodeId] = data;
		}

		public void RemoveNode(int nodeId)
		{
			if (Rooms != null && Rooms.ContainsKey(nodeId))
			{
				Rooms.Remove(nodeId);
			}
		}

		public void AddModel(string modelType, string skin)
		{
			if (Models == null)
			{
				Models = new Dictionary<string, List<string>>();
			}
			if (!Models.ContainsKey(modelType))
			{
				Models[modelType] = new List<string>();
			}
			if (!Models[modelType].Contains(skin))
			{
				Models[modelType].Add(skin);
			}
		}
	}
}
