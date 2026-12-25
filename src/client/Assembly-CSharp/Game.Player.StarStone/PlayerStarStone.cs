#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Core.Common.Json;
using Game.Core.Player;
using Game.Player.Common;
using Game.Player.Role;
using TitanStack;
using TitanUtil;

namespace Game.Player.StarStone
{
	public sealed class PlayerStarStone : PlayerBase<PlayerStarStone>
	{
		private Dictionary<string, StarStoneData> _starStoneDataList = new Dictionary<string, StarStoneData>();

		public Action updatePanel;

		public Action strengthenStoneUpdateDetail;

		private StarStoneData stoneDataTemp = new StarStoneData();

		public bool starPlateUIEnable = true;

		private List<StarStoneData> _freeStartStoneDataListTemp = new List<StarStoneData>();

		private bool _needResetFreeStartStoneFlag = true;

		public PlayerStarStone()
		{
			stoneDataTemp.elementSumList = new Dictionary<int, int>();
			stoneDataTemp.attrList = new Dictionary<int, AttrData>();
		}

		private void UpdateStarStone(string starStoneUID, string json)
		{
			StarStoneData obj = null;
			if (json != string.Empty)
			{
				JsonSerializationUtil.DeserializeObject(json, ref obj);
			}
			UpdateStarStone(starStoneUID, obj);
		}

		public void UpdateStarStone(string starStoneUID, StarStoneData starStoneData)
		{
			starStoneData.starStoneUid = starStoneUID;
			_starStoneDataList[starStoneUID] = starStoneData;
			OnStartSotneChange();
		}

		public void RemoveStarStone(string starStoneUID)
		{
			if (_starStoneDataList.ContainsKey(starStoneUID))
			{
				_starStoneDataList.Remove(starStoneUID);
				OnStartSotneChange();
			}
		}

		private void OnStartSotneChange()
		{
			_needResetFreeStartStoneFlag = true;
			if (updatePanel != null)
			{
				updatePanel();
			}
		}

		public void OnClientCmdReceived(StarStoneCleintRpcCmd cmd, List<uint> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case StarStoneCleintRpcCmd.updateStarStoneData:
				UpdateStarStone(strargs[0], strargs[1]);
				break;
			case StarStoneCleintRpcCmd.removeStarStoneData:
				RemoveStarStone(strargs[0]);
				break;
			}
		}

		public StarStoneData GetStarStoneData(string stoneUID)
		{
			if (!_starStoneDataList.ContainsKey(stoneUID))
			{
				Log.Error("stoneUID = {0},  has no StarStone Data", stoneUID);
				starPlateUIEnable = false;
				return stoneDataTemp;
			}
			starPlateUIEnable = true;
			_starStoneDataList[stoneUID].ParseDesign();
			return _starStoneDataList[stoneUID];
		}

		public void InsertStarStone(int roleGroupID, string roleUid, int plateNum, string starStoneUID)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)roleGroupID);
			list.Add((uint)plateNum);
			List<string> list2 = new List<string>();
			list2.Add(roleUid);
			list2.Add(starStoneUID);
			ServerRpc.PlayerStarStoneServerCmd(1u, list, list2);
		}

		public void TakeOutStarStone(int plateNum, string starStoneUID)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)plateNum);
			List<string> list2 = new List<string>();
			list2.Add(starStoneUID);
			ServerRpc.PlayerStarStoneServerCmd(2u, list, list2);
		}

		public void StrengthenStarStone(StarStoneData StrengthenStoneData, List<StarStoneData> sacrificeStarStoneList)
		{
			List<string> list = new List<string>();
			for (int i = 0; i < sacrificeStarStoneList.Count; i++)
			{
				list.Add(sacrificeStarStoneList[i].starStoneUid);
			}
			list.Add(StrengthenStoneData.starStoneUid);
			List<uint> list2 = new List<uint>();
			list2.Add((uint)list.Count);
			ServerRpc.PlayerStarStoneServerCmd(3u, list2, list);
		}

		public Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>> GetAttrs(string stoneUID)
		{
			Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>> result = new Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>>();
			if (!_starStoneDataList.ContainsKey(stoneUID))
			{
				return result;
			}
			StarStoneData starStoneData = _starStoneDataList[stoneUID];
			starStoneData.ParseDesign();
			return starStoneData.GetAttrs();
		}

		public int GetInsertGroup(string starStoneUID)
		{
			if (!_starStoneDataList.ContainsKey(starStoneUID))
			{
				Log.Error("沒有此星石資料, starStoneUID = {0}", starStoneUID);
				return 0;
			}
			_starStoneDataList[starStoneUID].ParseDesign();
			return _starStoneDataList[starStoneUID].insertGroup;
		}

		public StarStoneData GetFreeStarStoneDataByIndex(int idx)
		{
			ResetFreeStarStone();
			if (idx < _freeStartStoneDataListTemp.Count)
			{
				return _freeStartStoneDataListTemp[idx];
			}
			return null;
		}

		public int GetFreeStarStoneCount()
		{
			ResetFreeStarStone();
			return _freeStartStoneDataListTemp.Count;
		}

		private void ResetFreeStarStone()
		{
			if (!_needResetFreeStartStoneFlag)
			{
				return;
			}
			_freeStartStoneDataListTemp.Clear();
			foreach (KeyValuePair<string, StarStoneData> starStoneData in _starStoneDataList)
			{
				StarStoneData value = starStoneData.Value;
				value.ParseDesign();
				if (string.IsNullOrEmpty(value.insertPlateRoleUID))
				{
					_freeStartStoneDataListTemp.Add(value);
				}
			}
			for (int i = 0; i < _freeStartStoneDataListTemp.Count; i++)
			{
				for (int j = i + 1; j < _freeStartStoneDataListTemp.Count; j++)
				{
					if (_freeStartStoneDataListTemp[i].itemId > _freeStartStoneDataListTemp[j].itemId)
					{
						StarStoneData value2 = _freeStartStoneDataListTemp[i];
						_freeStartStoneDataListTemp[i] = _freeStartStoneDataListTemp[j];
						_freeStartStoneDataListTemp[j] = value2;
					}
				}
			}
			_needResetFreeStartStoneFlag = false;
		}

		public void ShowAllStone()
		{
			foreach (KeyValuePair<string, StarStoneData> starStoneData in _starStoneDataList)
			{
				StarStoneData value = starStoneData.Value;
				Log.Debug("starStoneUID = {0}, insertPlateRoleUID = {1}, extraRuleFirst = {2}, stoneDesignID ={3}, starStoneUid = {4}, itemId = {5}", value.starStoneUid, value.insertPlateRoleUID, value.extraRuleFirst, value.stoneDesignID, value.starStoneUid, value.itemId);
			}
		}
	}
}
