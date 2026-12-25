using System.Collections.Generic;
using Game.Core.Common;
using UnityEngine;

namespace Dungeon2
{
	public class InteractCtrler
	{
		private Dictionary<int, Dictionary<string, DungeonInteract>> _interactMaps2 = new Dictionary<int, Dictionary<string, DungeonInteract>>();

		private DungeonEvent _interactEvent;

		public InteractCtrler()
		{
			_interactEvent = new DungeonEvent();
		}

		public DungeonInteract GetAnyInteract(Vector3 clickPos)
		{
			int num = Mathf.FloorToInt(clickPos.x);
			int num2 = Mathf.FloorToInt(clickPos.z);
			foreach (KeyValuePair<int, Dictionary<string, DungeonInteract>> item in _interactMaps2)
			{
				foreach (KeyValuePair<string, DungeonInteract> item2 in item.Value)
				{
					DungeonInteract value = item2.Value;
					Vector3 position = value.GetPosition();
					if (num == Mathf.FloorToInt(position.x) && num2 == Mathf.FloorToInt(position.z))
					{
						return value;
					}
				}
			}
			return null;
		}

		public DungeonInteract GetAnyInteract(string uid)
		{
			foreach (KeyValuePair<int, Dictionary<string, DungeonInteract>> item in _interactMaps2)
			{
				foreach (KeyValuePair<string, DungeonInteract> item2 in item.Value)
				{
					DungeonInteract value = item2.Value;
					if (value.GetUId().Equals(uid))
					{
						return value;
					}
				}
			}
			return null;
		}

		public Dictionary<int, Dictionary<string, DungeonInteract>> GetInteractMap()
		{
			return _interactMaps2;
		}

		public void AddInteract(int kind, DungeonInteract interact)
		{
			if (interact == null)
			{
				DebugTool.LogError("Add interact but object is null");
				return;
			}
			if (!_interactMaps2.ContainsKey(kind))
			{
				_interactMaps2[kind] = new Dictionary<string, DungeonInteract>();
			}
			DebugTool.Log("----- Add Interact kind:{0}   uid:{1}", kind, interact.GetUId());
			_interactMaps2[kind][interact.GetUId()] = interact;
		}

		public void UpdateInteract(int unitType, string uid, bool status, bool isLock)
		{
			DungeonInteract interact = GetInteract(unitType, uid);
			if (interact != null)
			{
				interact.SetUnlock(!isLock);
				interact.PlayAnime(status);
			}
			else
			{
				DebugTool.LogWarn("update interact can not find uid:{0} of type {1}", uid, unitType);
			}
		}

		public DungeonInteract GetInteract(int unitType, string uid)
		{
			if (!IsExistInteract(unitType, uid))
			{
				return null;
			}
			return _interactMaps2[unitType][uid];
		}

		public IEnumerable<string> GetInteractUIds(int kind)
		{
			if (_interactMaps2 == null || !_interactMaps2.ContainsKey(kind))
			{
				return null;
			}
			return _interactMaps2[kind].Keys;
		}

		public bool IsExistInteract(int kind, string uid)
		{
			return _interactMaps2 != null && _interactMaps2.ContainsKey(kind) && _interactMaps2[kind].ContainsKey(uid);
		}

		public void Interact(IDungeonUnit src, int targetUnitType, string targetUId)
		{
			Vector3 position = src.GetPosition();
			DungeonInteract interact = GetInteract(targetUnitType, targetUId);
			if (interact == null || !interact.CanInteract())
			{
				DebugTool.Log("can note interact:{0} maybe trigger fail.", targetUId);
				return;
			}
			SingletonBase<DungeonManager>.Instance.LockInput(targetUId);
			_interactEvent.Reset();
			_interactEvent.AddIntArg((int)position.x);
			_interactEvent.AddIntArg((int)position.z);
			_interactEvent.AddIntArg(targetUnitType);
			_interactEvent.AddStrArg(targetUId);
			DungeonManager.Dispatch(11, _interactEvent);
		}

		public void Interact(IDungeonUnit src, int targetUnitType, List<string> targetUIds)
		{
			for (int i = 0; i < targetUIds.Count; i++)
			{
				Interact(src, targetUnitType, targetUIds[i]);
			}
		}

		public void Release()
		{
			if (_interactMaps2 == null)
			{
				return;
			}
			foreach (KeyValuePair<int, Dictionary<string, DungeonInteract>> item in _interactMaps2)
			{
				item.Value.Clear();
			}
			_interactMaps2.Clear();
			_interactMaps2 = null;
		}
	}
}
