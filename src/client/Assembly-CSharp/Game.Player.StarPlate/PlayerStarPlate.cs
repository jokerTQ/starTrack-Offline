#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Player;
using Game.Player.Common;
using Game.Player.Role;
using Game.Player.StarStone;
using TitanStack;
using TitanUtil;

namespace Game.Player.StarPlate
{
	public sealed class PlayerStarPlate : PlayerBase<PlayerStarPlate>
	{
		private Dictionary<string, StarPlateData> _starPlateDataList = new Dictionary<string, StarPlateData>();

		public Action updatePanel;

		public bool starPlateUIEnable = true;

		private void UpdateStarPlate(string roleUid, string json)
		{
			StarPlateData obj = null;
			if (json != string.Empty)
			{
				JsonSerializationUtil.DeserializeObject(json, ref obj);
			}
			UpdateStarPlate(roleUid, obj);
		}

		public void UpdateStarPlate(string roleUid, StarPlateData starPlateData)
		{
			starPlateData.roleUID = roleUid;
			if (starPlateData.starStoneList == null)
			{
				starPlateData.starStoneList = new Dictionary<int, string>();
			}
			if (starPlateData.openSlotSkillGroupList == null)
			{
				starPlateData.openSlotSkillGroupList = new Dictionary<int, int>();
			}
			if (starPlateData.attrSumList == null)
			{
				starPlateData.attrSumList = new Dictionary<int, AttrSumData>();
			}
			_starPlateDataList[roleUid] = starPlateData;
			SingletonBase<PlayerRole>.Instance.GetRole(roleUid, showErrorMsg: false)?.OnConstructRole();
			if (updatePanel != null)
			{
				updatePanel();
			}
		}

		public void OnClientCmdReceived(StarPlateCleintRpcCmd cmd, List<uint> intargs, List<string> strargs)
		{
			if (cmd == StarPlateCleintRpcCmd.updateStarPlateData)
			{
				UpdateStarPlate(strargs[0], strargs[1]);
			}
		}

		public StarPlateData SafeGetStarPlateData(RoleData roleData)
		{
			string uid = roleData.uid;
			int roleGroup = roleData.RoleGroup;
			if (uid == null)
			{
				return roleData.starPlate;
			}
			if (!_starPlateDataList.ContainsKey(uid))
			{
				StarPlateData starPlateData = new StarPlateData();
				starPlateData.InitEmptyStarPlate(uid, roleGroup);
				return starPlateData;
			}
			return _starPlateDataList[uid];
		}

		public StarPlateData GetStarPlateData(string roleUID)
		{
			if (!_starPlateDataList.ContainsKey(roleUID))
			{
				Log.Error("roleUID = {0},  has no starPlateData", roleUID);
				return null;
			}
			return _starPlateDataList[roleUID];
		}

		public Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>> GetAttrs(string roleUID, int previewChangeSocketNum, StarPlateData leaderStarPlate = null)
		{
			Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>> dictionary = new Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>>();
			if (roleUID == null)
			{
				return dictionary;
			}
			StarPlateData starPlateData;
			if (!_starPlateDataList.ContainsKey(roleUID))
			{
				if (leaderStarPlate == null)
				{
					return dictionary;
				}
				starPlateData = leaderStarPlate;
			}
			else
			{
				starPlateData = _starPlateDataList[roleUID];
			}
			if (starPlateData.attrSumList == null)
			{
				Log.Error("GetAttrs, attrSumList is null , roleUID = {0}, previewChangeSocketNum = {1}", roleUID, previewChangeSocketNum);
				return dictionary;
			}
			Dictionary<int, AttrSumData> attrSumList = starPlateData.attrSumList;
			foreach (KeyValuePair<int, AttrSumData> item in attrSumList)
			{
				AttrSumData value = item.Value;
				RoleAttribute id = (RoleAttribute)value.id;
				Dictionary<Game.Player.Common.ValueType, int> dictionary2 = (dictionary.ContainsKey(id) ? dictionary[id] : new Dictionary<Game.Player.Common.ValueType, int>());
				Game.Player.Common.ValueType valueType = (Game.Player.Common.ValueType)value.valueType;
				dictionary2.Add(valueType, value.value);
				dictionary[id] = dictionary2;
			}
			string socketStoneUID = starPlateData.GetSocketStoneUID(previewChangeSocketNum);
			Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>> attrs = SingletonBase<PlayerStarStone>.Instance.GetAttrs(socketStoneUID);
			using (Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>>.Enumerator enumerator2 = attrs.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					RoleAttribute key = enumerator2.Current.Key;
					Dictionary<Game.Player.Common.ValueType, int> value2 = enumerator2.Current.Value;
					using (Dictionary<Game.Player.Common.ValueType, int>.Enumerator enumerator3 = value2.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							Game.Player.Common.ValueType key2 = enumerator3.Current.Key;
							int value3 = enumerator3.Current.Value;
							if (!dictionary.ContainsKey(key))
							{
								Log.Error("星石的 roleAttribute = {0}, {1} ,不存在於 星盤屬性中", key, key.ToString());
								continue;
							}
							Dictionary<Game.Player.Common.ValueType, int> dictionary3 = dictionary[key];
							if (!dictionary3.ContainsKey(key2))
							{
								Log.Error("星石的 stoneAttrValueType = {0}, {1} ,不存在於 starPlateAttr 中", key2, key2.ToString());
							}
							else
							{
								dictionary3[key2] -= value3;
							}
						}
					}
				}
				return dictionary;
			}
		}

		public void ChangeChooseSlotSkillGroupID(string roleUid, int chooseSlotSkillGroupId)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)chooseSlotSkillGroupId);
			List<string> list2 = new List<string>();
			list2.Add(roleUid);
			ServerRpc.PlayerStarPlateServerCmd(1u, list, list2);
		}

		public void OpenSlotSkillGroup(string roleUid, int slotSkillGroupId)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)slotSkillGroupId);
			List<string> list2 = new List<string>();
			list2.Add(roleUid);
			ServerRpc.PlayerStarPlateServerCmd(2u, list, list2);
		}

		public void ShowAllPlate()
		{
			foreach (KeyValuePair<string, StarPlateData> starPlateData in _starPlateDataList)
			{
				StarPlateData value = starPlateData.Value;
				Log.Debug("<color=#00ec00>roleUID = {0}, roleGroupID = {1}, chooseSlotSkillGroupID = {2}</color> ", value.roleUID, value.roleGroupID, value.chooseSlotSkillGroupID);
			}
		}
	}
}
