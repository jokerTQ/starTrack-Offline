using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Design;
using Game.Player.Expedition;
using TitanUtil;

namespace Game.Player.Dungeon
{
	public class InstanceListHolder
	{
		public static readonly InstanceListData EMPTY = new InstanceListData();

		public static readonly List<InstanceListData> EMPTY_LIST = new List<InstanceListData>();

		private Dictionary<int, List<InstanceListData>> _cache;

		private Dictionary<int, Dictionary<int, int>> _lookUp;

		private Queue<InstanceListData> _newEnabledQueue;

		public int SelectInstance { get; set; }

		public int SelectSection { get; set; }

		public InstanceListHolder()
		{
			SelectSection = 0;
			SelectInstance = 0;
			_cache = new Dictionary<int, List<InstanceListData>>();
			_lookUp = new Dictionary<int, Dictionary<int, int>>();
			_newEnabledQueue = new Queue<InstanceListData>();
		}

		public void AccessList(int instance_id, string json_str)
		{
			List<InstanceListData> obj = null;
			JsonSerializationUtil.DeserializeObject(json_str, ref obj);
			if (obj != null)
			{
				for (int i = 0; i < obj.Count; i++)
				{
					obj[i].InstanceId = instance_id;
				}
			}
			if (HasList(instance_id) && obj != null)
			{
				_cache.Remove(instance_id);
				_lookUp.Remove(instance_id);
			}
			if (obj == null)
			{
				return;
			}
			_cache.Add(instance_id, obj);
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			for (int j = 0; j < obj.Count; j++)
			{
				InstanceListData instanceListData = obj[j];
				if (dictionary.ContainsKey(instanceListData.SectionId))
				{
					Log.Warn("Instance list has the same key: {0}", instanceListData.SectionId);
				}
				else
				{
					dictionary.Add(instanceListData.SectionId, j);
				}
			}
			_lookUp.Add(instance_id, dictionary);
		}

		public bool CheckHasNewEnabledSection()
		{
			return _newEnabledQueue.Count > 0;
		}

		public InstanceListData DeQueueNewEnableData()
		{
			return _newEnabledQueue.Dequeue();
		}

		public InstanceListData GetSection(int instanceId, int sectionId)
		{
			Dictionary<int, int> value = null;
			int value2 = -1;
			if (_lookUp.TryGetValue(instanceId, out value) && value.TryGetValue(sectionId, out value2))
			{
				return _cache[instanceId][value2];
			}
			return EMPTY;
		}

		public List<InstanceListData> GetSections(int instance_id = -1)
		{
			int num = instance_id;
			if (num == -1)
			{
				num = SelectInstance;
			}
			if (!HasList(num))
			{
				return EMPTY_LIST;
			}
			return _cache[num];
		}

		public bool HasAnyNewSection(int instanceId)
		{
			List<InstanceListData> sections = GetSections(instanceId);
			for (int i = 0; i < sections.Count; i++)
			{
				if (sections[i].IsNew && sections[i].Enable)
				{
					return true;
				}
			}
			return false;
		}

		public bool HasEnableSection(int instanceId)
		{
			List<InstanceListData> sections = GetSections(instanceId);
			for (int i = 0; i < sections.Count; i++)
			{
				if (sections[i].Enable)
				{
					return true;
				}
			}
			return false;
		}

		public bool HasList(int instance_id = -1)
		{
			int num = instance_id;
			switch (num)
			{
			case 0:
				return false;
			case -1:
				num = SelectInstance;
				break;
			}
			return _cache.ContainsKey(num);
		}

		public void UpdateInstanceData(int instance_id, string json)
		{
			InstanceListData obj = null;
			JsonSerializationUtil.DeserializeObject(json, ref obj);
			if (obj != null)
			{
				obj.InstanceId = instance_id;
				InstanceListData section = GetSection(instance_id, obj.SectionId);
				string score = section.Score;
				section.Update(obj);
				CheckAndAddToNewEnableList(section);
				if (score != "S" && obj.Score == "S")
				{
					SingletonBase<PlayerExpedition>.Instance.UpdatePermitData(obj.SectionId);
				}
				PlayerDungeon.Dispatch(6, new PlayerDungeonEvent(new InstanceDataUpdateEvent(instance_id, obj)));
			}
		}

		private void CheckAndAddToNewEnableList(InstanceListData origin)
		{
			if (origin.HasFlag(InstanceDataUpdatedFlag.Enable) && origin.Enable && origin.IsNew)
			{
				PlayerDungeon.Dispatch(35, new PlayerDungeonEvent(new NewSectionEnableEvent(origin.SectionId)));
				if (SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignDgnSectionForm>().GetRow(origin.SectionId).EnableTip)
				{
					_newEnabledQueue.Enqueue(origin);
				}
			}
		}
	}
}
