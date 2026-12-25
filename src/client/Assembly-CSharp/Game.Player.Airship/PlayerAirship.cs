#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.AirshipSimulation.Bonus;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Design;
using Game.Player.Currency;
using Game.Player.Exploration;
using Game.Player.Role;
using Game.Player.Trigger;
using Newtonsoft.Json;
using TitanStack;
using TitanUtil;
using UnityEngine;

namespace Game.Player.Airship
{
	public class PlayerAirship : PlayerBase<PlayerAirship>
	{
		[JsonObject(MemberSerialization.OptIn)]
		private sealed class AirShipSyncData
		{
			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("cabin_list")]
			public Dictionary<int, CabinDataInfo> cabinList;

			[JsonProperty("cabin_storage")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<int, CabinDataInfo> cabinStorage;

			[JsonProperty("unlock_list")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<int, bool> unlockList;
		}

		[JsonObject(MemberSerialization.OptIn)]
		private sealed class CrewRemovedList
		{
			[JsonProperty("remove_crew_list")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<string, bool> removeList;
		}

		[JsonObject(MemberSerialization.OptIn)]
		private sealed class ProductionList
		{
			[JsonProperty("production_list")]
			public List<int> productionList;

			[JsonProperty("indexs")]
			public List<int> productIndex;
		}

		[JsonObject(MemberSerialization.OptIn)]
		private sealed class ProductionAllList
		{
			[JsonProperty("all_product")]
			public List<List<int>> productionList;
		}

		public Game.AirshipSimulation.Airship currentAirship;

		private Dictionary<int, CabinDataInfo> _cabinList;

		private Dictionary<int, CabinDataInfo> _cabinStorage;

		private EventDispatcher<AirshipEvent> _event = new EventDispatcher<AirshipEvent>();

		private Dictionary<int, bool> _unLockList;

		private CabinFinalBonusCalculator _calculator = new CabinFinalBonusCalculator();

		private int _shipRank;

		public Action moveCabinToStorageCB;

		private R_DesignAirshipUpgradeRow _airshipRow;

		private int _debugCounter;

		public EventDispatcher<AirshipEvent> Event => _event;

		public int ShipRank => _shipRank;

		public Dictionary<int, CabinDataInfo> CabinList
		{
			get
			{
				if (_cabinList == null)
				{
					_cabinList = new Dictionary<int, CabinDataInfo>();
				}
				return _cabinList;
			}
		}

		public Dictionary<int, CabinDataInfo> CabinStorage => _cabinStorage;

		public Dictionary<int, bool> UnLockList
		{
			get
			{
				if (_unLockList == null)
				{
					_unLockList = new Dictionary<int, bool>();
				}
				return _unLockList;
			}
		}

		public int PassengerCount
		{
			get
			{
				CabinFinalBonusCalculator cabinFinalBonusCalculator = new CabinFinalBonusCalculator();
				cabinFinalBonusCalculator.CalculateAll();
				Dictionary<BonusType, int> allBonusList = cabinFinalBonusCalculator.GetAllBonusList();
				int num = 0;
				if (allBonusList.ContainsKey(BonusType.AddCrewMax))
				{
					num = allBonusList[BonusType.AddCrewMax];
				}
				return _airshipRow.CrewCount + num;
			}
		}

		public int ItemStorage
		{
			get
			{
				CabinFinalBonusCalculator cabinFinalBonusCalculator = new CabinFinalBonusCalculator();
				cabinFinalBonusCalculator.CalculateAll();
				Dictionary<BonusType, int> allBonusList = cabinFinalBonusCalculator.GetAllBonusList();
				int num = 0;
				if (allBonusList.ContainsKey(BonusType.AddItemStorage))
				{
					num = allBonusList[BonusType.AddItemStorage];
				}
				return _airshipRow.StorageCount + num;
			}
		}

		public int Conserve
		{
			get
			{
				CabinFinalBonusCalculator cabinFinalBonusCalculator = new CabinFinalBonusCalculator();
				cabinFinalBonusCalculator.CalculateAll();
				Dictionary<BonusType, int> allBonusList = cabinFinalBonusCalculator.GetAllBonusList();
				int num = 0;
				if (allBonusList.ContainsKey(BonusType.RemainsStorage))
				{
					num = allBonusList[BonusType.RemainsStorage];
				}
				return _airshipRow.ConserveCount + num;
			}
		}

		public int BackpackCount
		{
			get
			{
				CabinFinalBonusCalculator cabinFinalBonusCalculator = new CabinFinalBonusCalculator();
				cabinFinalBonusCalculator.CalculateAll();
				Dictionary<BonusType, int> allBonusList = cabinFinalBonusCalculator.GetAllBonusList();
				int num = 0;
				if (allBonusList.ContainsKey(BonusType.DungeonBackpack))
				{
					num = allBonusList[BonusType.DungeonBackpack];
				}
				return _airshipRow.BackpackConut + num;
			}
		}

		public int Morale
		{
			get
			{
				CabinFinalBonusCalculator cabinFinalBonusCalculator = new CabinFinalBonusCalculator();
				cabinFinalBonusCalculator.CalculateAll();
				Dictionary<BonusType, int> allBonusList = cabinFinalBonusCalculator.GetAllBonusList();
				int num = 0;
				if (allBonusList.ContainsKey(BonusType.Morale))
				{
					num = allBonusList[BonusType.Morale];
				}
				return _airshipRow.Morale + num;
			}
		}

		public int ShipModel => _airshipRow.ShipModel;

		public bool IsAirshipEnable => TriggerUtil.IsTriggerable(12011);

		private void AddCabinToStorage(int slot, CabinDataInfo cabin)
		{
			_cabinStorage.Add(slot, cabin);
		}

		private void RemoveCabinFromStorage(int slot)
		{
			if (_cabinStorage[slot] != null)
			{
				_cabinStorage.Remove(slot);
			}
		}

		public AsyncOpBase AddCabinCrew(string newRole, int slotID, string oldRole = "", float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			List<string> list2 = new List<string>();
			list.Add((uint)slotID);
			list2.Add(newRole);
			list2.Add(oldRole);
			ServerRpc.PlayerAirshipServerCmd(128u, list, list2);
			return WaitRpcEvents(timeout, 21);
		}

		public AsyncOpBase RemoveCabinCrew(int slotID, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)slotID);
			ServerRpc.PlayerAirshipServerCmd(144u, list, null);
			return WaitRpcEvents(timeout, 21);
		}

		public AsyncOpBase UpgradeCabin(int slotID, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)slotID);
			ServerRpc.PlayerAirshipServerCmd(272u, list, null);
			return WaitRpcEvents(timeout, 33);
		}

		public AsyncOpBase UpgradeShip(float timeout = 0f)
		{
			ServerRpc.PlayerAirshipServerCmd(288u, null, null);
			return WaitRpcEvents(timeout, 36);
		}

		public AsyncOpBase MoveCabinToStorage(int slot, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)slot);
			ServerRpc.PlayerAirshipServerCmd(48u, list, null);
			return WaitRpcEvents(timeout, 9);
		}

		public AsyncOpBase MoveCabinToShip(int cabinSlot, int storageSlot, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)storageSlot);
			list.Add((uint)cabinSlot);
			ServerRpc.PlayerAirshipServerCmd(64u, list, null);
			return WaitRpcEvents(timeout, 9);
		}

		public AsyncOpBase UnLockCabin(int cabinSlot, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)cabinSlot);
			ServerRpc.PlayerAirshipServerCmd(112u, list, null);
			return WaitRpcEvents(timeout, 18);
		}

		public AsyncOpBase SaleCabin(int slot, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)slot);
			ServerRpc.PlayerAirshipServerCmd(96u, list, null);
			return WaitRpcEvents(timeout, 6);
		}

		public AsyncOpBase BuyCabin(int slot, int cabinID, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)slot);
			list.Add((uint)cabinID);
			ServerRpc.PlayerAirshipServerCmd(80u, list, null);
			return WaitRpcEvents(timeout, 3);
		}

		public AsyncOpBase UnlockCabinTech(int slot, int techID, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)slot);
			list.Add((uint)techID);
			ServerRpc.PlayerAirshipServerCmd(256u, list, null);
			return WaitRpcEvents(timeout, 24);
		}

		public AsyncOpBase StartProduce(int slot, int lineIndex, int groupID, int rowID, int count, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)slot);
			list.Add((uint)lineIndex);
			list.Add((uint)groupID);
			list.Add((uint)rowID);
			list.Add((uint)count);
			ServerRpc.PlayerAirshipServerCmd(304u, list, null);
			return WaitRpcEvents(timeout, 39);
		}

		public AsyncOpBase CancelProduct(int slot, int lineIndex, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			List<string> p = new List<string>();
			list.Add((uint)slot);
			list.Add((uint)lineIndex);
			ServerRpc.PlayerAirshipServerCmd(368u, list, p);
			return WaitRpcEvents(timeout, 64);
		}

		public AsyncOpBase SkipProduct(int slot, int lineIndex, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)slot);
			list.Add((uint)lineIndex);
			ServerRpc.PlayerAirshipServerCmd(336u, list, null);
			return WaitRpcEvents(timeout, 54);
		}

		public AsyncOpBase HarvestProduct(int slot, int lineIndex, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			List<string> p = new List<string>();
			list.Add((uint)slot);
			list.Add((uint)lineIndex);
			ServerRpc.PlayerAirshipServerCmd(320u, list, p);
			return WaitRpcEvents(timeout, 51);
		}

		public AsyncOpBase HarvestAllProduct(float timeout = 0f)
		{
			ServerRpc.PlayerAirshipServerCmd(560u, null, null);
			return WaitRpcEvents(timeout, 81);
		}

		public AsyncOpBase StartBacking(int slot, int skillID, int index = 1, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)slot);
			list.Add((uint)index);
			list.Add((uint)skillID);
			ServerRpc.PlayerAirshipServerCmd(384u, list, null);
			return WaitRpcEvents(timeout, 48);
		}

		public AsyncOpBase CancelBacking(int slot, int index = 1, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)slot);
			list.Add((uint)index);
			ServerRpc.PlayerAirshipServerCmd(528u, list, null);
			return WaitRpcEvents(timeout, 71);
		}

		public AsyncOpBase AddMultipleCrew(int slot, List<string> addList, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)slot);
			ServerRpc.PlayerAirshipServerCmd(544u, list, addList);
			return WaitRpcEvents(timeout, 21);
		}

		public AsyncOpBase QuickProduct(int slot, int lineIndex, int recipeID, int stack, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)slot);
			list.Add((uint)lineIndex);
			list.Add((uint)recipeID);
			list.Add((uint)stack);
			ServerRpc.PlayerAirshipServerCmd(400u, list, null);
			return WaitRpcEvents(timeout, 67);
		}

		public void AddCabinTime(int slot)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)slot);
			ServerRpc.PlayerAirshipServerCmd(576u, list, null);
		}

		public List<RoleData> GetCrewList()
		{
			List<RoleData> list = new List<RoleData>();
			foreach (RoleData value in SingletonBase<PlayerRole>.Instance.RolePool.Values)
			{
				if (!value.IsInTeam() && !value.NonRegular)
				{
					list.Add(value.CloneRole());
				}
			}
			return list;
		}

		public int GetCrewCount()
		{
			int num = 0;
			foreach (RoleData value in SingletonBase<PlayerRole>.Instance.RolePool.Values)
			{
				if (!value.IsInTeam())
				{
					num++;
				}
			}
			return num;
		}

		public int GetCrewLocation(string crewID)
		{
			int result = 0;
			foreach (CabinDataInfo value in _cabinList.Values)
			{
				if (value.CrewList.ContainsKey(crewID))
				{
					result = value.SlotID;
					break;
				}
			}
			return result;
		}

		public bool IsCrewBusy(int slot)
		{
			if (_cabinList[slot].CrewList.Keys.Count > 0)
			{
				foreach (string key in _cabinList[slot].CrewList.Keys)
				{
					RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(key);
					if (role.IsOnProduction(isReal: true) || role.IsOnExpedition(isReal: true))
					{
						return true;
					}
				}
			}
			return false;
		}

		public int GetShipAllCabins()
		{
			switch (RTDesignUtil.AirshipUpgradeForm.LookupUpgradeData[ShipRank].ShipModel)
			{
			case 1:
				return AirshipDefine.SHIP_MODEL_1_CABIN_COUNT;
			case 2:
				return AirshipDefine.SHIP_MODEL_2_CABIN_COUNT;
			default:
				return AirshipDefine.SHIP_MODEL_3_CABIN_COUNT;
			}
		}

		public AsyncOpBase SendSyncCmd(float timeout)
		{
			ServerRpc.PlayerAirshipServerCmd(16u, null, null);
			return WaitRpcEvents(timeout, 1);
		}

		public void SendSyncCmd()
		{
			ServerRpc.PlayerAirshipServerCmd(16u, null, null);
		}

		public void OnClientCmdReceived(AirshipRpcClientCmd cmd, List<uint> intergs, List<string> strargs)
		{
			switch (cmd)
			{
			case AirshipRpcClientCmd.Sync:
				HandleServerSync(intergs, strargs);
				break;
			case AirshipRpcClientCmd.BuyCabin:
				HandleBuyCabin(intergs, strargs);
				break;
			case AirshipRpcClientCmd.SaleCabin:
				HandleSaleCabin(intergs, strargs);
				break;
			case AirshipRpcClientCmd.MoveCabinToSotrage:
				HandleMoveCabinToStorage(intergs, strargs);
				break;
			case AirshipRpcClientCmd.MoveCabinToShip:
				HandleMoveCabinToShip(intergs, strargs);
				break;
			case AirshipRpcClientCmd.UnlockCabin:
				HandleUnlockCabin(intergs, strargs);
				break;
			case AirshipRpcClientCmd.AddCabinCrew:
				HandleAddCabinCrew(intergs, strargs);
				break;
			case AirshipRpcClientCmd.RemoveCabinCrew:
				HandleRemoveCabinCrew(intergs, strargs);
				break;
			case AirshipRpcClientCmd.UnlockCabinTech:
				HandleUnlockCabinTech(intergs, strargs);
				break;
			case AirshipRpcClientCmd.OnCrewRemoved:
				HandleOnCrewRemoved(intergs, strargs);
				break;
			case AirshipRpcClientCmd.UpgradeCabin:
				HandleCabinUpgrade(intergs, strargs);
				break;
			case AirshipRpcClientCmd.UpgradeShip:
				HandleUpgradeShip(intergs, strargs);
				break;
			case AirshipRpcClientCmd.StartProduce:
				HandleStartProduce(intergs, strargs);
				break;
			case AirshipRpcClientCmd.SkipProduct:
				HandleSkipProduct(intergs, strargs);
				break;
			case AirshipRpcClientCmd.CheckProductDone:
				HandleCheckProductDone(intergs, strargs);
				break;
			case AirshipRpcClientCmd.CancelProduct:
				HandleCancelProduct(intergs, strargs);
				break;
			case AirshipRpcClientCmd.HarvestProduct:
				HandleHarvestProduct(intergs, strargs);
				break;
			case AirshipRpcClientCmd.StartBacking:
				HandleStartBacking(intergs, strargs);
				break;
			case AirshipRpcClientCmd.QuickProduct:
				HandleQuickProduct(intergs, strargs);
				break;
			case AirshipRpcClientCmd.ModifyShipLevel:
				HandleModifyShipLevel(intergs, strargs);
				break;
			case AirshipRpcClientCmd.ChackBacking:
				HandleCheckBacking(intergs, strargs);
				break;
			case AirshipRpcClientCmd.CancelBacking:
				HandleCancelBacking(intergs, strargs);
				break;
			case AirshipRpcClientCmd.AddMultipleCrew:
				HandleAddMultipleCrew(intergs, strargs);
				break;
			case AirshipRpcClientCmd.HarvestAllProduct:
				HandleHarvestAllProduct(intergs, strargs);
				break;
			case AirshipRpcClientCmd.AddCabinTime:
				HandleAddCabinTime(intergs, strargs);
				break;
			case AirshipRpcClientCmd.Check:
			case (AirshipRpcClientCmd)10:
			case (AirshipRpcClientCmd)11:
			case (AirshipRpcClientCmd)12:
			case (AirshipRpcClientCmd)13:
			case (AirshipRpcClientCmd)14:
			case (AirshipRpcClientCmd)15:
			case (AirshipRpcClientCmd)26:
			case (AirshipRpcClientCmd)27:
			case (AirshipRpcClientCmd)28:
			case (AirshipRpcClientCmd)29:
			case (AirshipRpcClientCmd)30:
			case (AirshipRpcClientCmd)31:
				break;
			}
		}

		public void CalculateBonus()
		{
			_calculator.CalculateAll();
		}

		public Dictionary<BonusType, int> GetAdditionList()
		{
			return _calculator.GetAllBonusList();
		}

		public List<int[]> GetExplorationSkillList()
		{
			return _calculator.GetAllExplorationSkillList();
		}

		public bool IsAnyProductDone()
		{
			foreach (CabinDataInfo value in CabinList.Values)
			{
				if (value.ProduceLine.Count <= 0)
				{
					continue;
				}
				foreach (int key in value.ProduceLine.Keys)
				{
					if (value.ProduceLine.ContainsKey(key) && value.ProduceLine[key].Count != 0)
					{
						int num = value.ProduceLine[key][2];
						if (num <= 0)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		public bool ClearBackingLine(int slot, int index, bool clearAll = false)
		{
			if (!clearAll)
			{
				if (CabinList[slot].BackingLine.ContainsKey(index))
				{
					CancelInvoke("ConutDownBackingTime");
					CabinList[slot].BackingLine[index] = new List<int>();
					InvokeRepeating("ConutDownBackingTime", 1f, 1f);
					return true;
				}
				return false;
			}
			CancelInvoke("ConutDownBackingTime");
			int[] array = new int[_cabinList[slot].BackingLine.Keys.Count];
			_cabinList[slot].BackingLine.Keys.CopyTo(array, 0);
			for (int i = 0; i < array.Length; i++)
			{
				CabinList[slot].BackingLine[array[i]] = new List<int>();
			}
			InvokeRepeating("ConutDownBackingTime", 1f, 1f);
			return true;
		}

		public bool ClearProduceLine(int slot, int index, bool clearAll = false)
		{
			if (!clearAll)
			{
				if (CabinList[slot].ProduceLine.ContainsKey(index))
				{
					CancelInvoke("ConutDownProduceTime");
					CabinList[slot].ProduceLine[index] = new List<int>();
					InvokeRepeating("ConutDownProduceTime", 1f, 1f);
					return true;
				}
				return false;
			}
			CancelInvoke("ConutDownProduceTime");
			int[] array = new int[_cabinList[slot].ProduceLine.Keys.Count];
			_cabinList[slot].ProduceLine.Keys.CopyTo(array, 0);
			for (int i = 0; i < array.Length; i++)
			{
				CabinList[slot].ProduceLine[array[i]] = new List<int>();
			}
			InvokeRepeating("ConutDownProduceTime", 1f, 1f);
			return true;
		}

		public List<CabinDataInfo> GetOrginCabins(int orginID)
		{
			List<CabinDataInfo> list = new List<CabinDataInfo>();
			foreach (CabinDataInfo value in CabinList.Values)
			{
				if (!RTDesignUtil.CabinForm.HasRow(value.CabinID))
				{
					Log.Warn("R_DesignCabinForm.HasRow = false. ID : " + value.CabinID);
				}
				else if (RTDesignUtil.CabinForm.GetRow(value.CabinID).OriginID == orginID)
				{
					list.Add(value);
				}
			}
			return list;
		}

		public bool CheckPassengerCountStatus(bool overflow, bool showMsg)
		{
			return false;
		}

		private void HandleServerSync(List<uint> intargs, List<string> strargs)
		{
			string json = strargs[0];
			AirShipSyncData obj = null;
			int num = (int)intargs[0];
			if (JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				if (num == 1)
				{
					_cabinList = obj.cabinList;
					_cabinStorage = obj.cabinStorage;
					_unLockList = obj.unlockList;
					_shipRank = (int)intargs[1];
					_airshipRow = RTDesignUtil.AirshipUpgradeForm.LookupUpgradeData[_shipRank];
					SetCabinData(_cabinList);
					SetCabinData(_cabinStorage);
				}
				else
				{
					Log.Error("airship RPC sync fail!!");
				}
				Event.Dispatch(1, new AirshipEvent());
			}
		}

		private void SetCabinData(Dictionary<int, CabinDataInfo> cabinDatas)
		{
			foreach (KeyValuePair<int, CabinDataInfo> cabinData in cabinDatas)
			{
				CabinDataInfo value = cabinData.Value;
				value.SetCloseTiming();
				value.SetNoti();
			}
		}

		private void HandleBuyCabin(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				string json = strargs[0];
				int key = (int)intargs[1];
				CabinDataInfo obj = null;
				if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
				{
					return;
				}
				obj.SetCloseTiming();
				if (_cabinList.ContainsKey(key))
				{
					_cabinList[key] = obj;
				}
				else
				{
					_cabinList.Add((int)intargs[1], obj);
				}
				Event.Dispatch(4, new AirshipEvent());
			}
			else
			{
				Event.Dispatch(5, new AirshipEvent());
			}
			Event.Dispatch(3, new AirshipEvent());
		}

		private void HandleSaleCabin(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				int key = (int)intargs[1];
				_cabinStorage.Remove(key);
				Event.Dispatch(7, new AirshipEvent());
			}
			else
			{
				Event.Dispatch(8, new AirshipEvent());
			}
			Event.Dispatch(6, new AirshipEvent());
		}

		private void HandleMoveCabinToStorage(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				int num2 = (int)intargs[1];
				int num3 = (int)intargs[2];
				if (_cabinList[num2] != null)
				{
					_cabinList[num2].SlotID = num3;
					_cabinList[num2].CrewList = new Dictionary<string, bool>();
					ClearBackingLine(num2, 0, clearAll: true);
					ClearProduceLine(num2, 0, clearAll: true);
					AddCabinToStorage(num3, _cabinList[num2]);
					_cabinList.Remove(num2);
				}
				else
				{
					Log.Warn("this slot id {0} no exist cabin", num2);
				}
				Event.Dispatch(16, new AirshipEvent());
			}
			else
			{
				Event.Dispatch(17, new AirshipEvent());
			}
			Event.Dispatch(9, new AirshipEvent());
			if (moveCabinToStorageCB != null)
			{
				moveCabinToStorageCB();
			}
		}

		private void HandleMoveCabinToShip(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				int num2 = (int)intargs[1];
				int num3 = (int)intargs[2];
				if (!_cabinList.ContainsKey(num3))
				{
					_cabinList.Add(num3, _cabinStorage[num2]);
					_cabinStorage[num2].SlotID = num3;
				}
				else if (_cabinList[num3] == null)
				{
					_cabinList[num3] = _cabinStorage[num2];
					_cabinList[num3].SlotID = num3;
				}
				RemoveCabinFromStorage(num2);
				Event.Dispatch(16, new AirshipEvent());
			}
			else
			{
				Event.Dispatch(17, new AirshipEvent());
			}
			Event.Dispatch(9, new AirshipEvent());
		}

		private void HandleUnlockCabin(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				int key = (int)intargs[1];
				if (_unLockList.ContainsKey(key))
				{
					_unLockList[key] = true;
				}
				else
				{
					_unLockList.Add(key, value: true);
				}
				Event.Dispatch(19, new AirshipEvent());
			}
			else
			{
				Event.Dispatch(20, new AirshipEvent());
			}
			Event.Dispatch(18, new AirshipEvent());
		}

		private void HandleAddCabinCrew(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			int num2 = (int)intargs[1];
			int num3 = (int)intargs[2];
			int num4 = (int)intargs[3];
			string key = strargs[0];
			string text = strargs[1];
			if (num == 1)
			{
				if (_cabinList[num2] != null)
				{
					if (num3 != 0)
					{
						if (num4 == 1)
						{
							_cabinList[num3].CrewList = new Dictionary<string, bool>();
						}
						else
						{
							_cabinList[num3].CrewList.Remove(key);
							ClearProduceLine(num3, 0, clearAll: true);
							ClearBackingLine(num3, 0, clearAll: true);
						}
					}
					if (!string.IsNullOrEmpty(text))
					{
						_cabinList[num2].CrewList.Remove(text);
						ClearProduceLine(num2, 0, clearAll: true);
						ClearBackingLine(num2, 0, clearAll: true);
					}
					_cabinList[num2].CrewList.Add(key, value: true);
				}
				else
				{
					Log.Error("this slot {0} no exist cabin", num2);
				}
				Event.Dispatch(22, new AirshipEvent());
			}
			else
			{
				Event.Dispatch(23, new AirshipEvent());
			}
			Event.Dispatch(21, new AirshipEvent());
		}

		private void HandleRemoveCabinCrew(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			int num2 = (int)intargs[1];
			if (num == 1)
			{
				_cabinList[num2].CrewList = new Dictionary<string, bool>();
				ClearBackingLine(num2, 0, clearAll: true);
				ClearProduceLine(num2, 0, clearAll: true);
				Event.Dispatch(22, new AirshipEvent());
			}
			else
			{
				Event.Dispatch(23, new AirshipEvent());
			}
			Event.Dispatch(21, new AirshipEvent());
		}

		private void HandleUnlockCabinTech(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				int key = (int)intargs[1];
				int key2 = (int)intargs[2];
				_cabinList[key].UnLockTechList.Add(key2, value: true);
				Event.Dispatch(25, new AirshipEvent());
			}
			else
			{
				Event.Dispatch(32, new AirshipEvent());
			}
			Event.Dispatch(24, new AirshipEvent());
		}

		private void HandleOnCrewRemoved(List<uint> intargs, List<string> strargs)
		{
			string json = strargs[0];
			CrewRemovedList obj = null;
			if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				return;
			}
			Dictionary<string, bool> removeList = obj.removeList;
			int num = 0;
			foreach (string key in removeList.Keys)
			{
				num = GetCrewLocation(key);
				if (_cabinList.ContainsKey(num))
				{
					_cabinList[num].CrewList.Remove(key);
				}
				ClearBackingLine(num, 0, clearAll: true);
				ClearProduceLine(num, 0, clearAll: true);
			}
		}

		private void HandleCabinUpgrade(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				int key = (int)intargs[1];
				int cabinID = (int)intargs[2];
				int cabinLevel = (int)intargs[3];
				_cabinList[key].CabinID = cabinID;
				_cabinList[key].CabinLevel = cabinLevel;
				Event.Dispatch(34, new AirshipEvent());
			}
			else
			{
				Event.Dispatch(35, new AirshipEvent());
			}
			Event.Dispatch(33, new AirshipEvent());
		}

		private void HandleUpgradeShip(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				int shipRank = (int)intargs[1];
				int shipModel = ShipModel;
				_shipRank = shipRank;
				_airshipRow = RTDesignUtil.AirshipUpgradeForm.LookupUpgradeData[_shipRank];
				int shipModel2 = ShipModel;
				if (shipModel2 != shipModel)
				{
					SingletonBase<PlayerExploration>.Instance.Event.Dispatch(96, new ExplorationEvent());
				}
				Event.Dispatch(37, new AirshipEvent());
			}
			else
			{
				Event.Dispatch(38, new AirshipEvent());
			}
			Event.Dispatch(36, new AirshipEvent());
		}

		private void HandleStartProduce(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				int key = (int)intargs[1];
				int num2 = (int)intargs[2];
				int num3 = (int)intargs[3];
				int num4 = (int)intargs[4];
				int num5 = (int)intargs[5];
				BR.GNoti.SendProduceFinish(num2, num3, num4);
				int item = num5 * RTDesignUtil.CabinRecipeForm.GetRow(num3).RecipeTime * 60;
				if (CabinList[key].ProduceLine.ContainsKey(num2))
				{
					CabinList[key].ProduceLine[num2].Clear();
					CabinList[key].ProduceLine[num2].Add(num3);
					CabinList[key].ProduceLine[num2].Add(item);
					CabinList[key].ProduceLine[num2].Add(num4);
					CabinList[key].ProduceLine[num2].Add(num5);
				}
				else
				{
					List<int> list = new List<int>();
					list.Add(num3);
					list.Add(item);
					list.Add(num4);
					list.Add(num5);
					CabinList[key].ProduceLine.Add(num2, list);
				}
				Event.Dispatch(40, new AirshipEvent());
			}
			else
			{
				Event.Dispatch(41, new AirshipEvent());
			}
			Event.Dispatch(39, new AirshipEvent());
		}

		private void HandleSkipProduct(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				Event.Dispatch(55, new AirshipEvent());
			}
			else
			{
				Event.Dispatch(56, new AirshipEvent());
			}
			Event.Dispatch(54, new AirshipEvent());
		}

		private void HandleStartBacking(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				int key = (int)intargs[1];
				int key2 = (int)intargs[2];
				int item = (int)intargs[3];
				int item2 = (int)intargs[4];
				int item3 = (int)intargs[5];
				if (CabinList[key].BackingLine.ContainsKey(key2))
				{
					CabinList[key].BackingLine[key2].Clear();
					CabinList[key].BackingLine[key2].Add(item);
					CabinList[key].BackingLine[key2].Add(item2);
					CabinList[key].BackingLine[key2].Add(item3);
				}
				else
				{
					List<int> list = new List<int>();
					list.Add(item);
					list.Add(item2);
					list.Add(item3);
					CabinList[key].BackingLine.Add(key2, list);
				}
				Event.Dispatch(49, new AirshipEvent());
			}
			else
			{
				Event.Dispatch(50, new AirshipEvent());
			}
			Event.Dispatch(48, new AirshipEvent());
		}

		private void HandleHarvestProduct(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				int num2 = (int)intargs[1];
				int num3 = (int)intargs[2];
				string json = strargs[0];
				int iRowId = CabinList[num2].ProduceLine[num3][0];
				R_DesignCabinRecipeRow row = RTDesignUtil.CabinRecipeForm.GetRow(iRowId);
				ProductionList obj = null;
				if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
				{
					return;
				}
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				int num4 = ((row.RecipeType == 12 || row.RecipeType == 14) ? 1 : 2);
				for (int i = 0; i < obj.productionList.Count; i++)
				{
					int num5 = obj.productionList[i];
					int num6 = obj.productIndex[i];
					int num7 = row.Stack[num6];
					if (num4 == 1 && !SingletonBase<PlayerCurrency>.Instance.CanDeposit((CurrencyType)num5, num7))
					{
						long num8 = SingletonBase<PlayerCurrency>.Instance.Balance((CurrencyType)num5);
						long maxDepositAmount = CurrencyDefine.GetMaxDepositAmount((CurrencyType)num5);
						num7 = (int)(maxDepositAmount - num8);
					}
					if (dictionary.ContainsKey(num5))
					{
						Dictionary<int, int> dictionary2;
						Dictionary<int, int> dictionary3 = (dictionary2 = dictionary);
						int key;
						int key2 = (key = num5);
						key = dictionary2[key];
						dictionary3[key2] = key + num7;
					}
					else
					{
						dictionary.Add(num5, num7);
					}
				}
				Event.Dispatch(52, new AirshipEvent(dictionary, num4));
				ClearProduceLine(num2, num3);
			}
			else
			{
				Event.Dispatch(53, new AirshipEvent());
			}
			Event.Dispatch(51, new AirshipEvent());
		}

		private void HandleCancelProduct(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				int num2 = (int)intargs[1];
				int num3 = (int)intargs[2];
				if (CabinList[num2].ProduceLine.ContainsKey(num3))
				{
					ClearProduceLine(num2, num3);
				}
				Event.Dispatch(65, new AirshipEvent());
			}
			else
			{
				Event.Dispatch(66, new AirshipEvent());
			}
		}

		private void HandleCheckProductDone(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				Event.Dispatch(57, new AirshipEvent());
			}
			else
			{
				int num2 = (int)intargs[1];
				int num3 = (int)intargs[2];
				int value = (int)intargs[3];
				if (!CabinList.ContainsKey(num2))
				{
					Log.Error("CabinList.ContainsKey = false. ID : " + num2);
				}
				else if (!CabinList[num2].ProduceLine.ContainsKey(num3))
				{
					Log.Error("ProduceLine.ContainsKey = false. ID : " + num3);
				}
				else
				{
					CabinList[num2].ProduceLine[num3][1] = value;
				}
			}
			InvokeRepeating("ConutDownProduceTime", 1f, 1f);
		}

		private void HandleCheckBacking(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				int key = (int)intargs[1];
				int key2 = (int)intargs[2];
				CabinList[key].BackingLine[key2] = new List<int>();
				Event.Dispatch(80, new AirshipEvent());
			}
			else
			{
				int key3 = (int)intargs[0];
				int key4 = (int)intargs[1];
				int value = (int)intargs[2];
				CabinList[key3].BackingLine[key4][2] = value;
			}
			InvokeRepeating("ConutDownBackingTime", 1f, 1f);
		}

		private void HandleModifyShipLevel(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				int shipRank = (int)intargs[1];
				_shipRank = shipRank;
				Event.Dispatch(70, new AirshipEvent());
			}
		}

		private void HandleCancelBacking(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				int key = (int)intargs[1];
				int key2 = (int)intargs[2];
				CabinList[key].BackingLine[key2] = new List<int>();
				Event.Dispatch(72, new AirshipEvent());
			}
			else
			{
				Event.Dispatch(73, new AirshipEvent());
			}
		}

		private void HandleAddMultipleCrew(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				int num2 = (int)intargs[1];
				for (int i = 2; i < intargs.Count; i++)
				{
					int num3 = (int)intargs[i];
					if (num3 == 0)
					{
						continue;
					}
					for (int j = 0; j < strargs.Count; j++)
					{
						string key = strargs[j];
						if (CabinList[num3].CrewList.ContainsKey(key))
						{
							CabinList[num3].CrewList.Remove(key);
						}
					}
					ClearBackingLine(num3, 0, clearAll: true);
					ClearProduceLine(num3, 0, clearAll: true);
				}
				ClearBackingLine(num2, 0, clearAll: true);
				ClearProduceLine(num2, 0, clearAll: true);
				CabinList[num2].CrewList = new Dictionary<string, bool>();
				for (int k = 0; k < strargs.Count; k++)
				{
					string key2 = strargs[k];
					CabinList[num2].CrewList.Add(key2, value: true);
				}
				Event.Dispatch(22, new AirshipEvent());
			}
			else
			{
				Event.Dispatch(23, new AirshipEvent());
			}
		}

		private void HandleQuickProduct(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				int iRowId = (int)intargs[1];
				string json = strargs[0];
				R_DesignCabinRecipeRow row = RTDesignUtil.CabinRecipeForm.GetRow(iRowId);
				ProductionList obj = null;
				if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
				{
					return;
				}
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				for (int i = 0; i < obj.productionList.Count; i++)
				{
					int num2 = obj.productionList[i];
					int num3 = obj.productIndex[i];
					if (dictionary.ContainsKey(num2))
					{
						Dictionary<int, int> dictionary2;
						Dictionary<int, int> dictionary3 = (dictionary2 = dictionary);
						int key;
						int key2 = (key = num2);
						key = dictionary2[key];
						dictionary3[key2] = key + row.Stack[num3];
					}
					else
					{
						dictionary.Add(num2, row.Stack[num3]);
					}
				}
				int prductType = ((row.RecipeType == 12 || row.RecipeType == 14) ? 1 : 2);
				Event.Dispatch(68, new AirshipEvent(dictionary, prductType));
			}
			else
			{
				Event.Dispatch(69, new AirshipEvent());
			}
			Event.Dispatch(67, new AirshipEvent());
		}

		private void HandleHarvestAllProduct(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			Dictionary<int, Dictionary<int, int>> dictionary = new Dictionary<int, Dictionary<int, int>>();
			dictionary.Add(1, new Dictionary<int, int>());
			dictionary.Add(2, new Dictionary<int, int>());
			if (num == 1)
			{
				string json = strargs[0];
				ProductionAllList obj = null;
				if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
				{
					return;
				}
				for (int i = 0; i < obj.productionList.Count; i++)
				{
					List<int> list = obj.productionList[i];
					int key = list[0];
					int key2 = list[1];
					int num2 = list[2];
					int num3 = list[3];
					int iRowId = CabinList[key].ProduceLine[key2][0];
					R_DesignCabinRecipeRow row = RTDesignUtil.CabinRecipeForm.GetRow(iRowId);
					int num4 = row.Stack[num3];
					if (row.RecipeType == 12 || row.RecipeType == 14)
					{
						if (!SingletonBase<PlayerCurrency>.Instance.CanDeposit((CurrencyType)num2, num4))
						{
							long num5 = SingletonBase<PlayerCurrency>.Instance.Balance((CurrencyType)num2);
							long maxDepositAmount = CurrencyDefine.GetMaxDepositAmount((CurrencyType)num2);
							num4 = (int)(maxDepositAmount - num5);
						}
						if (dictionary[1].ContainsKey(num2))
						{
							Dictionary<int, int> dictionary2;
							Dictionary<int, int> dictionary3 = (dictionary2 = dictionary[1]);
							int key3;
							int key4 = (key3 = num2);
							key3 = dictionary2[key3];
							dictionary3[key4] = key3 + num4;
						}
						else
						{
							dictionary[1].Add(num2, num4);
						}
					}
					else if (dictionary[2].ContainsKey(num2))
					{
						Dictionary<int, int> dictionary4;
						Dictionary<int, int> dictionary5 = (dictionary4 = dictionary[2]);
						int key3;
						int key5 = (key3 = num2);
						key3 = dictionary4[key3];
						dictionary5[key5] = key3 + num4;
					}
					else
					{
						dictionary[2].Add(num2, num4);
					}
				}
				for (int j = 0; j < obj.productionList.Count; j++)
				{
					List<int> list2 = obj.productionList[j];
					int slot = list2[0];
					int index = list2[1];
					ClearProduceLine(slot, index);
				}
				Event.Dispatch(82, new AirshipEvent(dictionary));
			}
			else
			{
				Event.Dispatch(83, new AirshipEvent());
			}
			Event.Dispatch(81, new AirshipEvent());
		}

		private void HandleAddCabinTime(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[1];
			int remainingTimeSec = (int)intargs[2];
			if (!_cabinList.ContainsKey(num))
			{
				Log.Error("_cabinList has no key (slotID = {0})", num);
			}
			else
			{
				CabinDataInfo cabinDataInfo = _cabinList[num];
				cabinDataInfo.remainingTimeSec = remainingTimeSec;
				cabinDataInfo.SetCloseTiming();
			}
		}

		private void ConutDownBackingTime()
		{
			foreach (CabinDataInfo value in CabinList.Values)
			{
				if (value.BackingLine.Count <= 0)
				{
					continue;
				}
				foreach (int key in value.BackingLine.Keys)
				{
					if (!value.BackingLine.ContainsKey(key) || value.BackingLine[key].Count == 0)
					{
						continue;
					}
					int num = value.BackingLine[key][2];
					if (num > 0)
					{
						if (value.BackingLine[key].Count < 4)
						{
							value.BackingLine[key].Add(value.BackingLine[key][2] + (int)Time.realtimeSinceStartup);
						}
						else if (value.BackingLine[key][3] == 0)
						{
							value.BackingLine[key][3] = value.BackingLine[key][2] + (int)Time.realtimeSinceStartup;
						}
						int num2 = value.BackingLine[key][3] - (int)Time.realtimeSinceStartup;
						if (num2 <= 0)
						{
							List<uint> list = new List<uint>();
							list.Add((uint)value.SlotID);
							list.Add((uint)key);
							ServerRpc.PlayerAirshipServerCmd(512u, list, null);
							CancelInvoke("ConutDownBackingTime");
							value.BackingLine[key][2] = 0;
							value.BackingLine[key][3] = 0;
						}
						else
						{
							value.BackingLine[key][2] = num2;
						}
					}
				}
			}
		}

		private void ConutDownProduceTime()
		{
			_debugCounter++;
			foreach (CabinDataInfo value in CabinList.Values)
			{
				if (value.ProduceLine.Count <= 0)
				{
					continue;
				}
				foreach (int key in value.ProduceLine.Keys)
				{
					if (!value.ProduceLine.ContainsKey(key) || value.ProduceLine[key].Count == 0)
					{
						continue;
					}
					int num = value.ProduceLine[key][2];
					if (num <= 0)
					{
						continue;
					}
					if (value.ProduceLine[key].Count < 5)
					{
						value.ProduceLine[key].Add(value.ProduceLine[key][2] + (int)Time.realtimeSinceStartup);
					}
					else if (value.ProduceLine[key][4] == 0)
					{
						value.ProduceLine[key][4] = value.ProduceLine[key][2] + (int)Time.realtimeSinceStartup;
					}
					int num2 = value.ProduceLine[key][4] - (int)Time.realtimeSinceStartup;
					if (_debugCounter == 1 && BR.GDeveLog)
					{
						Log.Debug("produce line time {0}", value.ProduceLine[key][4]);
						Log.Debug("real time {0}", (int)Time.realtimeSinceStartup);
						Log.Debug("delta time {0}", num2);
					}
					if (_debugCounter == 300)
					{
						if (BR.GDeveLog)
						{
							Log.Debug("produce line time {0}", value.ProduceLine[key][4]);
							Log.Debug("real time {0}", (int)Time.realtimeSinceStartup);
							Log.Debug("delta time {0}", num2);
						}
						_debugCounter = 0;
					}
					if (num2 <= 0)
					{
						List<uint> list = new List<uint>();
						list.Add((uint)value.SlotID);
						list.Add((uint)key);
						ServerRpc.PlayerAirshipServerCmd(352u, list, null);
						CancelInvoke("ConutDownProduceTime");
						value.ProduceLine[key][2] = 0;
						value.ProduceLine[key][4] = 0;
					}
					else
					{
						value.ProduceLine[key][2] = num2;
					}
				}
			}
		}

		private EventWaiter<AirshipEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<AirshipEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<AirshipEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerAirship>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(2);
			eventWaiter.OnInterrupted = delegate(AirshipEvent evt)
			{
				AirshipServerErrorEventArgs airshipServerErrorEventArgs = (AirshipServerErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(airshipServerErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		private AirshipException RpcErrorToException(AirshipRpcErrno errno)
		{
			if (errno == AirshipRpcErrno.CooldownNotOver)
			{
				return new AirshipException(16);
			}
			return new AirshipException(17, errno);
		}

		private void Start()
		{
			InvokeRepeating("ConutDownProduceTime", 1f, 1f);
			InvokeRepeating("ConutDownBackingTime", 1f, 1f);
		}
	}
}
