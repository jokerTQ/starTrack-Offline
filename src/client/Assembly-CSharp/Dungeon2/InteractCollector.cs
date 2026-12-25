using System.Collections.Generic;

namespace Dungeon2
{
	public class InteractCollector
	{
		private FloorData _floorData;

		private Dictionary<int, List<InteractCollectorData>> _collections;

		public InteractCollector(FloorData floorData)
		{
			_floorData = floorData;
			Collect();
		}

		~InteractCollector()
		{
			if (_collections != null)
			{
				_collections.Clear();
				_collections = null;
			}
		}

		private void Collect()
		{
			if (_collections == null)
			{
				_collections = new Dictionary<int, List<InteractCollectorData>>();
			}
			using (Dictionary<int, FloorNodeData>.Enumerator enumerator = _floorData.Rooms.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					FloorNodeData value = enumerator.Current.Value;
					if (value.Room.Nodes == null)
					{
						continue;
					}
					using (Dictionary<string, NodeData>.Enumerator enumerator2 = value.Room.Nodes.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							NodeData value2 = enumerator2.Current.Value;
							if (value2.HasInteract())
							{
								if (!_collections.ContainsKey((int)value2.Interact.Kind))
								{
									_collections.Add((int)value2.Interact.Kind, new List<InteractCollectorData>());
								}
								InteractCollectorData item = default(InteractCollectorData);
								item.floorNodeId = enumerator.Current.Key;
								item.roomNodeData = enumerator2.Current.Value;
								item.rotate = (int)value.Rotate;
								_collections[(int)value2.Interact.Kind].Add(item);
							}
						}
					}
				}
			}
		}

		public Dictionary<int, List<InteractCollectorData>>.Enumerator GetCollectionsEnumerator()
		{
			return _collections.GetEnumerator();
		}

		public List<InteractCollectorData> GetKindList(InteractiveKind kind)
		{
			if (!_collections.ContainsKey((int)kind))
			{
				return new List<InteractCollectorData>();
			}
			return _collections[(int)kind];
		}

		public InteractCollectorData GetData(InteractiveKind kind, string uid)
		{
			List<InteractCollectorData> kindList = GetKindList(kind);
			for (int i = 0; i < kindList.Count; i++)
			{
				InteractCollectorData result = kindList[i];
				if (result.roomNodeData.Interact.Uid == uid)
				{
					return result;
				}
			}
			return default(InteractCollectorData);
		}
	}
}
