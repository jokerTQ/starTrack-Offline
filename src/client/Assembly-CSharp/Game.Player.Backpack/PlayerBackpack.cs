#define LOG_DEBUG
using System;
using System.Collections.Generic;
using System.Text;
using Game.Common;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Design;
using Game.Item;
using Game.Play.Backpack;
using Game.Player.Common;
using Game.Player.Currency;
using Game.Player.Role;
using Game.Player.RoleShop;
using Game.Player.StarStone;
using Game.Player.Upgrade;
using Newtonsoft.Json.Linq;
using TitanStack;
using TitanUtil;

namespace Game.Player.Backpack
{
	public sealed class PlayerBackpack : PlayerBase<PlayerBackpack>
	{
		public class BackpackRpcReq : AsyncOpBase
		{
			private BackpackException _backpackException;

			public BackpackException BackpackException
			{
				get
				{
					if (_backpackException == null && base.InternalError != null)
					{
						int no = base.InternalError.No;
						if (no == 5)
						{
							_backpackException = new BackpackException(16);
						}
						else
						{
							_backpackException = new BackpackException(17, base.InternalError.ToString());
						}
					}
					return _backpackException;
				}
			}

			public override ExceptionBase Error => BackpackException;

			public BackpackRpcReq(ulong id, float timeout)
				: base(id, timeout)
			{
				_backpackException = null;
			}

			protected override void OnExecute(params object[] args)
			{
				BackpackRpcCmd cmd = (BackpackRpcCmd)(int)args[0];
				List<uint> intArgs = args[1] as List<uint>;
				List<string> strArgs = args[2] as List<string>;
				SendBackpackServerCmd(cmd, base.Id, intArgs, strArgs);
			}

			public void Done(BackpackException backpackException)
			{
				_backpackException = backpackException;
				Done();
			}

			public static BackpackException ToBackpackException(BackpackRpcErrno errno, params object[] args)
			{
				switch (errno)
				{
				case BackpackRpcErrno.Success:
					return null;
				case BackpackRpcErrno.CooldownNotOver:
					return new BackpackException(32);
				default:
					return new BackpackException(33, errno);
				}
			}

			protected static void SendBackpackServerCmd(BackpackRpcCmd cmd, ulong id, List<uint> intArgs, List<string> strArgs)
			{
				ServerRpc.PlayerBackpackServerCmd((uint)cmd, id, intArgs, strArgs);
			}
		}

		private static bool DEBUG_FLAG;

		private Dictionary<ulong, StringBuilder> _package_strarg = new Dictionary<ulong, StringBuilder>();

		private Dictionary<int, BackpackStruct> _backpack = new Dictionary<int, BackpackStruct>();

		private Dictionary<int, BackpackInfo> _backpackInfo = new Dictionary<int, BackpackInfo>();

		private List<ItemStruct> _dungeonBackpackList = new List<ItemStruct>();

		private List<ItemStruct> _battleBackpackItemList = new List<ItemStruct>();

		private List<ItemStruct> _storageList = new List<ItemStruct>();

		private List<ItemStruct> _questBackpackList = new List<ItemStruct>();

		private Dictionary<BackpackType, Dictionary<int, int>> _items = new Dictionary<BackpackType, Dictionary<int, int>>(BackpackTypeComparer.CommInst);

		private Dictionary<int, int> _bpItems = new Dictionary<int, int>();

		private Dictionary<int, int> _eqItems = new Dictionary<int, int>();

		private Dictionary<EquipmentItemType, List<ItemStruct>> _bpEqList = new Dictionary<EquipmentItemType, List<ItemStruct>>(EquipmentItemTypeComparer.CommInst);

		private List<ItemStruct> _bpQuartzList = new List<ItemStruct>();

		private List<ItemStruct> _bpMasterQuartzList = new List<ItemStruct>();

		private List<ItemStruct> _bpNormalQuartzList = new List<ItemStruct>();

		private List<ItemStruct> _bpEnhancedQuartzList = new List<ItemStruct>();

		private List<ItemStruct> _eqAccessoryList = new List<ItemStruct>();

		private List<ItemStruct> _eqQuartzList = new List<ItemStruct>();

		private List<ItemStruct> _eqRemainsList = new List<ItemStruct>();

		private List<ItemStruct> _soulList = new List<ItemStruct>();

		private List<ItemStruct> _actTicketList = new List<ItemStruct>();

		private List<ItemStruct> _starStoneList = new List<ItemStruct>();

		private bool synced;

		private int _enchantTimes;

		public EventDispatcher<BackpackEvent> Event { get; private set; }

		public Dictionary<int, BackpackStruct> Backpack => _backpack;

		public Dictionary<int, BackpackInfo> BackpackInfo => _backpackInfo;

		public List<ItemStruct> DungeonBackpackList => _dungeonBackpackList;

		public List<ItemStruct> BattleBackpackItemList => _battleBackpackItemList;

		public List<ItemStruct> StorageList => _storageList;

		public List<ItemStruct> QuestBackpackList => _questBackpackList;

		public Dictionary<EquipmentItemType, List<ItemStruct>> BpEqList => _bpEqList;

		public List<ItemStruct> BpQuartzList => _bpQuartzList;

		public List<ItemStruct> BpMasterQuartzList => _bpMasterQuartzList;

		public List<ItemStruct> BpNormalQuartzList => _bpNormalQuartzList;

		public List<ItemStruct> BpEnhancedQuartzList => _bpEnhancedQuartzList;

		public List<ItemStruct> EqAccessoryList => _eqAccessoryList;

		public List<ItemStruct> EqQuartzList => _eqQuartzList;

		public List<ItemStruct> EqRemainsList => _eqRemainsList;

		public List<ItemStruct> SoulList => _soulList;

		public List<ItemStruct> ActTicketList => _actTicketList;

		public List<ItemStruct> StarStoneList => _starStoneList;

		public int EnchantTimes => _enchantTimes;

		private void Awake()
		{
			Event = new EventDispatcher<BackpackEvent>();
		}

		public int GetItemCount(int itemId)
		{
			if (_bpItems.ContainsKey(itemId))
			{
				return _bpItems[itemId];
			}
			return 0;
		}

		public int GetItemCount(BackpackType bpType, int itemId)
		{
			if (_items.ContainsKey(bpType))
			{
				if (_items[bpType].ContainsKey(itemId))
				{
					return _items[bpType][itemId];
				}
				return 0;
			}
			return 0;
		}

		public int GetItemEqCount(int itemId)
		{
			if (_eqItems.ContainsKey(itemId))
			{
				return _eqItems[itemId];
			}
			return 0;
		}

		public ItemStruct GetItemBySlotId(ClientBackpackType cbpType, int slotId)
		{
			List<ItemStruct> list = null;
			switch (cbpType)
			{
			case ClientBackpackType.DungeonNormal:
				list = _dungeonBackpackList;
				break;
			case ClientBackpackType.StorageNormal:
			case ClientBackpackType.StorageEquipment:
			case ClientBackpackType.StorageMaterial:
			case ClientBackpackType.StorageWeapon:
			case ClientBackpackType.StorageArmor:
			case ClientBackpackType.StorageAccessories:
			case ClientBackpackType.StorageMasterQuartz:
			case ClientBackpackType.StorageQuartz:
				list = _storageList;
				break;
			case ClientBackpackType.Quest:
				list = _questBackpackList;
				break;
			case ClientBackpackType.Remains:
				list = _eqRemainsList;
				break;
			case ClientBackpackType.Accessory:
				list = _eqAccessoryList;
				break;
			case ClientBackpackType.Quartz:
				list = _eqQuartzList;
				break;
			case ClientBackpackType.Soul:
				list = _soulList;
				break;
			case ClientBackpackType.StarStone:
				list = _starStoneList;
				break;
			}
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].SlotId == slotId)
					{
						return list[i];
					}
				}
			}
			return null;
		}

		public ItemStruct GetItemByItemId(ClientBackpackType cbpType, int itemId)
		{
			List<ItemStruct> list = null;
			switch (cbpType)
			{
			case ClientBackpackType.DungeonNormal:
				list = _dungeonBackpackList;
				break;
			case ClientBackpackType.StorageNormal:
			case ClientBackpackType.StorageEquipment:
			case ClientBackpackType.StorageMaterial:
			case ClientBackpackType.StorageWeapon:
			case ClientBackpackType.StorageArmor:
			case ClientBackpackType.StorageAccessories:
			case ClientBackpackType.StorageMasterQuartz:
			case ClientBackpackType.StorageQuartz:
				list = _storageList;
				break;
			case ClientBackpackType.Quest:
				list = _questBackpackList;
				break;
			case ClientBackpackType.Remains:
				list = _eqRemainsList;
				break;
			case ClientBackpackType.Accessory:
				list = _eqAccessoryList;
				break;
			case ClientBackpackType.Quartz:
				list = _eqQuartzList;
				break;
			case ClientBackpackType.Soul:
				list = _soulList;
				break;
			}
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].Id == itemId)
					{
						return list[i];
					}
				}
			}
			return null;
		}

		public int GetBackpackItemCount(ClientBackpackType cbpType, int itemId)
		{
			int num = 0;
			if (IsDungeonBackpack((int)cbpType))
			{
				for (int i = 0; i < _dungeonBackpackList.Count; i++)
				{
					if (_dungeonBackpackList[i].Id == itemId)
					{
						num += _dungeonBackpackList[i].Amount;
					}
				}
			}
			else if (IsStorage((int)cbpType))
			{
				for (int j = 0; j < _storageList.Count; j++)
				{
					if (_storageList[j].Id == itemId)
					{
						num += _storageList[j].Amount;
					}
				}
			}
			else if (IsQuest((int)cbpType))
			{
				for (int k = 0; k < _questBackpackList.Count; k++)
				{
					if (_questBackpackList[k].Id == itemId)
					{
						num += _questBackpackList[k].Amount;
					}
				}
			}
			return num;
		}

		public ClientBackpackType BackpackTypeTransferToClientBackpackType(BackpackType bp)
		{
			switch (bp)
			{
			case BackpackType.Dungeon:
				return ClientBackpackType.DungeonNormal;
			case BackpackType.Storage:
				return ClientBackpackType.StorageNormal;
			case BackpackType.Quest:
				return ClientBackpackType.Quest;
			case BackpackType.Accessory:
				return ClientBackpackType.Accessory;
			case BackpackType.Quartz:
				return ClientBackpackType.Quartz;
			case BackpackType.Remains:
				return ClientBackpackType.Remains;
			case BackpackType.Soul:
				return ClientBackpackType.Soul;
			case BackpackType.StarStone:
				return ClientBackpackType.StarStone;
			default:
				return ClientBackpackType.DungeonNormal;
			}
		}

		public BackpackType ClientBackpackTypeTransferToBackpackType(ClientBackpackType cbp)
		{
			switch (cbp)
			{
			case ClientBackpackType.DungeonNormal:
				return BackpackType.Dungeon;
			case ClientBackpackType.StorageNormal:
			case ClientBackpackType.StorageEquipment:
			case ClientBackpackType.StorageMaterial:
			case ClientBackpackType.StorageWeapon:
			case ClientBackpackType.StorageArmor:
			case ClientBackpackType.StorageAccessories:
			case ClientBackpackType.StorageMasterQuartz:
			case ClientBackpackType.StorageQuartz:
				return BackpackType.Storage;
			case ClientBackpackType.Quest:
				return BackpackType.Quest;
			case ClientBackpackType.Remains:
				return BackpackType.Remains;
			case ClientBackpackType.Accessory:
				return BackpackType.Accessory;
			case ClientBackpackType.Quartz:
				return BackpackType.Quartz;
			case ClientBackpackType.Soul:
				return BackpackType.Soul;
			case ClientBackpackType.StarStone:
				return BackpackType.StarStone;
			default:
				return BackpackType.Dungeon;
			}
		}

		public List<ItemStruct> GetDungeonBackpackItemList(ItemType itemType)
		{
			List<ItemStruct> list = new List<ItemStruct>();
			for (int i = 0; i < _dungeonBackpackList.Count; i++)
			{
				R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(_dungeonBackpackList[i].Id);
				if (row.IsAvailable() && row.Class == (int)itemType)
				{
					ItemStruct itemStruct = _dungeonBackpackList[i];
					if (itemStruct != null)
					{
						list.Add(itemStruct);
					}
				}
			}
			list.Sort(SortComparison);
			return list;
		}

		public List<ItemStruct> GetDungeonBackpackItemList(bool materials = false)
		{
			List<ItemStruct> list = new List<ItemStruct>();
			for (int i = 0; i < _dungeonBackpackList.Count; i++)
			{
				R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(_dungeonBackpackList[i].Id);
				if (!row.IsAvailable())
				{
					continue;
				}
				if (materials)
				{
					if (row.Class == 3)
					{
						ItemStruct itemStruct = _dungeonBackpackList[i];
						if (itemStruct != null)
						{
							list.Add(itemStruct);
						}
					}
				}
				else if (row.Class != 3)
				{
					ItemStruct itemStruct = _dungeonBackpackList[i];
					if (itemStruct != null)
					{
						list.Add(itemStruct);
					}
				}
			}
			list.Sort(SortComparison);
			return list;
		}

		public List<ItemStruct> GetStorageList(StorageGroup storageGroup)
		{
			List<ItemStruct> list = new List<ItemStruct>();
			for (int i = 0; i < _storageList.Count; i++)
			{
				R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(_storageList[i].Id);
				if (row.IsAvailable() && row.StorageGroup == (int)storageGroup)
				{
					ItemStruct itemStruct = _storageList[i];
					if (itemStruct != null)
					{
						list.Add(itemStruct);
					}
				}
			}
			list.Sort(SortComparison);
			return list;
		}

		public List<ItemStruct> GetBattleItems()
		{
			List<ItemStruct> list = new List<ItemStruct>();
			for (int i = 0; i < _dungeonBackpackList.Count; i++)
			{
				R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(_dungeonBackpackList[i].Id);
				if (row.IsAvailable() && row.BattleGroup != 0)
				{
					ItemStruct itemStruct = _dungeonBackpackList[i];
					if (itemStruct != null)
					{
						list.Add(itemStruct);
					}
				}
			}
			list.Sort(SortComparison);
			return list;
		}

		public bool CheckAnyBackpackFull(bool overflow = false)
		{
			if (IsBackpackFull(1, overflow))
			{
				int contentID = 7611;
				BR.GSceneMgr.ShowConfirmMsg(contentID, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return true;
			}
			if (IsBackpackFull(2, overflow))
			{
				int contentID2 = 7604;
				BR.GSceneMgr.ShowConfirmMsg(contentID2, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return true;
			}
			if (IsBackpackFull(6, overflow))
			{
				int contentID3 = 7605;
				BR.GSceneMgr.ShowConfirmMsg(contentID3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return true;
			}
			return false;
		}

		public bool CheckDungeonBackpackFull(Action<UnitSettingOption[]> confirmCb, params UnitSettingOption[] contentArgs)
		{
			if (IsBackpackFull(1, overflow: true))
			{
				int contentID = 81;
				BR.GSceneMgr.ShowConfirmMsg(contentID, confirmCb, contentArgs);
				return true;
			}
			return false;
		}

		public bool IsAnyBackpackFull(bool overflow = false)
		{
			if (IsBackpackFull(1, overflow))
			{
				return true;
			}
			if (IsBackpackFull(2, overflow))
			{
				return true;
			}
			if (IsBackpackFull(6, overflow))
			{
				return true;
			}
			return false;
		}

		public bool IsBackpackFull(int bpType, bool overflow = false)
		{
			if (!_backpackInfo.ContainsKey(bpType))
			{
				return false;
			}
			if (overflow)
			{
				return _backpackInfo[bpType].quantity > _backpackInfo[bpType].capacity;
			}
			return _backpackInfo[bpType].quantity >= _backpackInfo[bpType].capacity;
		}

		public int GetItemStackSpace(BackpackType bpType, int itemId)
		{
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemId);
			int num = 0;
			List<ItemStruct> list;
			switch (bpType)
			{
			case BackpackType.Dungeon:
				list = _dungeonBackpackList;
				num = row.BackpackStack;
				break;
			case BackpackType.Storage:
				list = _storageList;
				num = row.StorageStack;
				break;
			default:
				return 0;
			}
			int num2 = 0;
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].Id == itemId)
				{
					num2 += num - list[i].Amount;
				}
			}
			return num2;
		}

		public int GetBackpackSpace(BackpackType bpType)
		{
			return _backpackInfo[(int)bpType].capacity - _backpackInfo[(int)bpType].quantity;
		}

		public int GetItemStack(BackpackType bpType, int itemId)
		{
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemId);
			switch (bpType)
			{
			case BackpackType.Dungeon:
				return row.BackpackStack;
			case BackpackType.Storage:
				return row.StorageStack;
			default:
				return 1;
			}
		}

		public bool HasUnidentifiedRemains()
		{
			return _eqRemainsList.Count > 0;
		}

		public bool HasSouls()
		{
			return _soulList.Count > 0;
		}

		public void BuyBackpackCapacity()
		{
			if (SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash) < 70)
			{
				CommonUtil.ShowPrepayMsg(null, null);
				return;
			}
			if (!CanBuyCapacity(1))
			{
				BR.GSceneMgr.ShowConfirmMsg(7606, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			int msgId = 7602;
			int num = 1;
			int newCapacity = _backpackInfo[num].capacity + 1;
			ShowBuyCapacityMsg(msgId, 70, newCapacity, num);
		}

		public void BuyStorageCapacity()
		{
			if (SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash) < 70)
			{
				CommonUtil.ShowPrepayMsg(null, null);
				return;
			}
			if (!CanBuyCapacity(2))
			{
				BR.GSceneMgr.ShowConfirmMsg(7606, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			int msgId = 7603;
			int num = 2;
			int newCapacity = _backpackInfo[num].capacity + 5;
			ShowBuyCapacityMsg(msgId, 70, newCapacity, num);
		}

		private void ShowBuyCapacityMsg(int msgId, int cost, int newCapacity, int bpType)
		{
			List<string> list = new List<string>();
			list.Add(cost.ToString());
			list.Add(newCapacity.ToString());
			list.Add(bpType.ToString());
			BR.GSceneMgr.ShowConfirmCacelMsg(msgId, ConfirnBuyCapacity, null, UnitSettingOption.TextFormatParam(list.ToArray()));
		}

		private void ConfirnBuyCapacity(UnitSettingOption[] settingOption)
		{
			string[] array = settingOption[0].value as string[];
			int bpType = int.Parse(array[2]);
			SendBuyBackpackCapacityReq(bpType);
		}

		public bool CanBuyCapacity(int bpType)
		{
			if (!_backpackInfo.ContainsKey(bpType))
			{
				return false;
			}
			return _backpackInfo[bpType].buyCapacityLimit > _backpackInfo[bpType].buyCapacity;
		}

		public bool CheckCanUpgrade()
		{
			List<RoleData> teamRolesList = SingletonBase<PlayerRole>.Instance.GetTeamRolesList();
			for (int i = 0; i < teamRolesList.Count; i++)
			{
				if (CheckCanUpgrade(teamRolesList[i].uid, EquipmentType.Weapon))
				{
					return true;
				}
				if (CheckCanUpgrade(teamRolesList[i].uid, EquipmentType.Armor))
				{
					return true;
				}
			}
			return false;
		}

		public bool CheckCanUpgrade(string roleUid, EquipmentType eqType)
		{
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(roleUid);
			if (role == null)
			{
				return false;
			}
			int equipment = role.GetEquipment(eqType);
			if (GetNextEquipmentId(equipment) == 0)
			{
				return false;
			}
			int equipUpgrade = role.GetEquipUpgrade(eqType);
			if (equipUpgrade == 0)
			{
				return false;
			}
			if (!SingletonBase<UpgradeHandler>.Instance.IsCurrencyEnough(equipUpgrade))
			{
				return false;
			}
			if (!SingletonBase<UpgradeHandler>.Instance.IsItemEnough(equipUpgrade))
			{
				return false;
			}
			return true;
		}

		public int GetNextEquipmentId(int eqId)
		{
			R_DesignEquipmentRow row = RTDesignUtil.EquipmentForm.GetRow(eqId);
			if (!row.IsAvailable())
			{
				Log.Error("can't find eq " + eqId);
				return 0;
			}
			return row.NextEquipId;
		}

		public BackpackRpcReq SendBackpackReq()
		{
			return SendServerReq(BackpackRpcCmd.BackpackReq, null, null);
		}

		public BackpackRpcReq SendSellReq(BackpackType bpType, Dictionary<int, int> sellList)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)bpType);
			List<string> list2 = new List<string>();
			list2.Add(JSON.Serialize(sellList));
			return SendServerReq(BackpackRpcCmd.SellReq, list, list2);
		}

		public BackpackRpcReq SendDropReq(BackpackType bpType, List<int> slotIds)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)bpType);
			for (int i = 0; i < slotIds.Count; i++)
			{
				list.Add((uint)slotIds[i]);
			}
			return SendServerReq(BackpackRpcCmd.DropReq, list, null);
		}

		public BackpackRpcReq SendExchangeReq(BackpackType sourceBpType, BackpackType targetBpType, int slotId, int amount)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)sourceBpType);
			list.Add((uint)targetBpType);
			list.Add((uint)slotId);
			list.Add((uint)amount);
			return SendServerReq(BackpackRpcCmd.ExchangeReq, list, null);
		}

		public BackpackRpcReq SendWearEquipment(EquipmentItemType eqType, int cbpType, int slotId, int eqId, string roleUid)
		{
			List<uint> list = new List<uint>();
			BackpackType item = ClientBackpackTypeTransferToBackpackType((ClientBackpackType)cbpType);
			list.Add((uint)eqType);
			list.Add((uint)item);
			list.Add((uint)slotId);
			list.Add((uint)eqId);
			List<string> list2 = new List<string>();
			list2.Add(roleUid);
			return SendServerReq(BackpackRpcCmd.WearEquipmentReq, list, list2);
		}

		public BackpackRpcReq SendUpgradeEquipmentReq(string roleUid, EquipmentType upgradeType, int upgradeoCount)
		{
			List<uint> list = new List<uint>();
			List<string> list2 = new List<string>();
			list.Add((uint)(upgradeType + 1));
			list.Add((uint)upgradeoCount);
			list2.Add(roleUid);
			return SendServerReq(BackpackRpcCmd.UpgradeEquipmentReq, list, list2);
		}

		public BackpackRpcReq SendIdentifyReq()
		{
			return SendServerReq(BackpackRpcCmd.IdentifyReq, null, null);
		}

		public BackpackRpcReq SendBuyBackpackCapacityReq(int bpType)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)bpType);
			return SendServerReq(BackpackRpcCmd.BuyCapacityReq, list, null);
		}

		public BackpackRpcReq SendUpgradeEnhanceEquipment(string upgradeItemUid, uint transmuteType, uint equipmentItemType, List<string> consumeItemsUid, string roleUid)
		{
			List<uint> list = new List<uint>();
			list.Add(transmuteType);
			list.Add(equipmentItemType);
			List<string> list2 = new List<string>();
			list2.Add(roleUid);
			list2.Add(upgradeItemUid);
			for (int i = 0; i < consumeItemsUid.Count; i++)
			{
				list2.Add(consumeItemsUid[i]);
			}
			return SendServerReq(BackpackRpcCmd.UpgradeEnhanceEquipmentReq, list, list2);
		}

		public BackpackRpcReq SendRecreateEnhanceEquipment(string recreateItemUid, uint transmuteType, uint equipmentItemType, uint keepAttr, List<string> consumeItemsUid, string role_uid)
		{
			List<uint> list = new List<uint>();
			list.Add(transmuteType);
			list.Add(equipmentItemType);
			list.Add(keepAttr);
			List<string> list2 = new List<string>();
			list2.Add(role_uid);
			list2.Add(recreateItemUid);
			for (int i = 0; i < consumeItemsUid.Count; i++)
			{
				list2.Add(consumeItemsUid[i]);
			}
			return SendServerReq(BackpackRpcCmd.RecreateEquipmentReq, list, list2);
		}

		public BackpackRpcReq SendEnchantEquipment(string itemUid, uint transmuteType, uint equipmentItemType, uint part, string roleUid)
		{
			List<uint> list = new List<uint>();
			list.Add(transmuteType);
			list.Add(equipmentItemType);
			list.Add(part);
			List<string> list2 = new List<string>();
			list2.Add(roleUid);
			list2.Add(itemUid);
			return SendServerReq(BackpackRpcCmd.EnchantReq, list, list2);
		}

		public BackpackRpcReq SendEnchantTimesReq()
		{
			return SendServerReq(BackpackRpcCmd.EnchantTimesReq, null, null);
		}

		public BackpackRpcReq SendServerReq(BackpackRpcCmd cmd, List<uint> intArgs, List<string> strArgs)
		{
			if (cmd == BackpackRpcCmd.BackpackReq || cmd == BackpackRpcCmd.EnchantTimesReq)
			{
				return BR.GAsyncOpMgr.CreateManagedAsyncOpAndExecute<BackpackRpcReq>(0f, new object[3] { cmd, intArgs, strArgs });
			}
			ServerRpc.PlayerBackpackServerCmd((uint)cmd, 0uL, intArgs, strArgs);
			return null;
		}

		public void OnClientCmdReceived(BackpackRpcCmd cmd, ulong id, List<uint> intargs, List<string> strargs)
		{
			BackpackRpcErrno backpackRpcErrno = (BackpackRpcErrno)intargs[0];
			if (backpackRpcErrno != 0)
			{
				Log.Debug("cmd {0} get error({1})", cmd, backpackRpcErrno);
				switch (cmd)
				{
				case BackpackRpcCmd.ExchangeRply:
					Event.Dispatch(9, new BackpackEvent());
					break;
				case BackpackRpcCmd.WearEquipmentRply:
					Event.Dispatch(3, new BackpackEvent());
					break;
				}
				return;
			}
			switch (cmd)
			{
			case BackpackRpcCmd.BackpackRply:
				HandleBackpackRply(id, intargs, strargs);
				break;
			case BackpackRpcCmd.BackpackChange:
				HandleBackpackChagne(intargs, strargs);
				break;
			case BackpackRpcCmd.DropRply:
				HandleDropItem(intargs, strargs);
				break;
			case BackpackRpcCmd.ExchangeRply:
				HandleExchangeItem(intargs);
				break;
			case BackpackRpcCmd.IdentifyRply:
				HandleIdentify(intargs, strargs);
				break;
			case BackpackRpcCmd.SellRply:
				HandleSellItem(intargs);
				break;
			case BackpackRpcCmd.WearEquipmentRply:
				HandleWearEquipment(intargs);
				break;
			case BackpackRpcCmd.UpgradeEquipmentRply:
				HandleUpgradeEquipment(intargs);
				break;
			case BackpackRpcCmd.TriggerModifyItem:
				HandleTriggerModifyItem(strargs);
				break;
			case BackpackRpcCmd.BackpackExtended:
				HandleBackpackExtended(strargs);
				break;
			case BackpackRpcCmd.BuyCapacityRply:
				HandleBuyBackpackCapacity(intargs);
				break;
			case BackpackRpcCmd.UpgradeEnhanceEquipmentRply:
				HandleUpgradeEnhanceEquipment(intargs);
				break;
			case BackpackRpcCmd.RecreateEquipmentRply:
				HandleRecreateEnhanceEquipment(intargs);
				break;
			case BackpackRpcCmd.EnchantRply:
				HandleEnchant(intargs);
				break;
			case BackpackRpcCmd.EnchantTimesRply:
				HandleEnchantTimes(id, intargs);
				break;
			default:
				Log.Warn("Unknown RPC cmd '{0}' received", cmd);
				break;
			}
		}

		private void RpcReqDone(ulong id)
		{
			if (BR.GAsyncOpMgr.HasManagedAsyncOp(id))
			{
				BackpackRpcReq managedAsyncOp = BR.GAsyncOpMgr.GetManagedAsyncOp<BackpackRpcReq>(id);
				managedAsyncOp.Done(BackpackRpcReq.ToBackpackException(BackpackRpcErrno.Success));
			}
		}

		private void HandleBackpackChagne(List<uint> intargs, List<string> strargs)
		{
			if (!synced)
			{
				return;
			}
			string text = strargs[0];
			string text2 = null;
			if (strargs.Count >= 2)
			{
				text2 = strargs[1];
			}
			SetBackpackInfo(text2);
			if (DEBUG_FLAG)
			{
				Log.Debug("Backpacks:" + text);
				Log.Debug("BackpackInfo:" + text2);
			}
			BackpacksData obj = null;
			if (!JsonSerializationUtil.DeserializeObject(text, ref obj))
			{
				Log.Error("decode BackpackChagne json error!");
				return;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			using (Dictionary<int, BackpackItemsData>.Enumerator enumerator = obj.backpacksData.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					num = enumerator.Current.Key;
					if (enumerator.Current.Value.backpackItemData.Count == 0)
					{
						continue;
					}
					BackpackItemsData value = enumerator.Current.Value;
					dictionary.Clear();
					foreach (KeyValuePair<int, BackpackItemData> backpackItemDatum in value.backpackItemData)
					{
						BackpackItemData value2 = backpackItemDatum.Value;
						ItemStruct itemStruct = new ItemStruct();
						itemStruct.Id = value2.iid;
						itemStruct.SetInfo(itemStruct.Id);
						itemStruct.CbpType = num;
						itemStruct.SlotId = value2.sid;
						itemStruct.UId = value2.uid;
						itemStruct.Amount = value2.amount;
						itemStruct.Attr = value2.attr;
						num2 = 0;
						num4 = 0;
						if (!_backpack.ContainsKey(num))
						{
							_backpack[num] = new BackpackStruct();
						}
						if (_backpack[num].items.ContainsKey(itemStruct.SlotId))
						{
							num2 = _backpack[num].items[itemStruct.SlotId].Amount;
							num4 = _backpack[num].items[itemStruct.SlotId].Id;
						}
						_backpack[num].items[itemStruct.SlotId] = itemStruct;
						if (IsDungeonBackpack(num))
						{
							ChangeBackpackList(itemStruct);
						}
						if (IsStorage(num))
						{
							ChangeStorageList(itemStruct);
						}
						if (IsInBackpack(num))
						{
							ChangeBpEqList(num, itemStruct);
							ChangeBpQuartzList(itemStruct);
							ChangeBpMasterQuartzList(itemStruct);
							ChangeBpNormalQuartzList(itemStruct);
							ChangeBpEnhancedQuartzList(itemStruct);
							ChangeActTicketList(itemStruct);
						}
						if (IsEqAccessory(num))
						{
							ChangeEqAccessoryList(itemStruct);
						}
						if (IsEqQuartz(num))
						{
							ChangeEqQuartzList(itemStruct);
						}
						if (IsEqRemains(num))
						{
							ChangeEqRemainsList(itemStruct);
						}
						if (IsQuest(num))
						{
							ChangeQuestList(itemStruct);
						}
						if (IsSoul(num))
						{
							ChangeSoulList(itemStruct);
						}
						int key;
						if ((num >= 1 && num <= 6) || (num >= 9 && num <= 14))
						{
							num5 = ((itemStruct.Id != 0) ? itemStruct.Id : num4);
							if (!_bpItems.ContainsKey(num5))
							{
								_bpItems[num5] = 0;
							}
							if (num4 != num5)
							{
								if (num2 != 0)
								{
									num3 = -1 * num2;
									Dictionary<int, int> bpItems;
									Dictionary<int, int> dictionary2 = (bpItems = _bpItems);
									int key2 = (key = num4);
									key = bpItems[key];
									dictionary2[key2] = key + num3;
								}
								num3 = itemStruct.Amount;
							}
							else
							{
								num3 = _backpack[num].items[itemStruct.SlotId].Amount - num2;
							}
							Dictionary<int, int> bpItems2;
							Dictionary<int, int> dictionary3 = (bpItems2 = _bpItems);
							int key3 = (key = num5);
							key = bpItems2[key];
							dictionary3[key3] = key + num3;
							BackpackType key4 = ClientBackpackTypeTransferToBackpackType((ClientBackpackType)num);
							if (!_items.ContainsKey(key4))
							{
								_items[key4] = new Dictionary<int, int>();
							}
							if (!_items[key4].ContainsKey(num5))
							{
								_items[key4][num5] = 0;
							}
							if (num4 != num5)
							{
								if (num2 != 0)
								{
									num3 = -1 * num2;
									Dictionary<int, int> dictionary4;
									Dictionary<int, int> dictionary5 = (dictionary4 = _items[key4]);
									int key5 = (key = num4);
									key = dictionary4[key];
									dictionary5[key5] = key + num3;
								}
								num3 = itemStruct.Amount;
							}
							else
							{
								num3 = _backpack[num].items[itemStruct.SlotId].Amount - num2;
							}
							Dictionary<int, int> dictionary6;
							Dictionary<int, int> dictionary7 = (dictionary6 = _items[key4]);
							int key6 = (key = num5);
							key = dictionary6[key];
							dictionary7[key6] = key + num3;
							if (dictionary.ContainsKey(num5))
							{
								Dictionary<int, int> dictionary8;
								Dictionary<int, int> dictionary9 = (dictionary8 = dictionary);
								int key7 = (key = num5);
								key = dictionary8[key];
								dictionary9[key7] = key + num3;
							}
							else
							{
								dictionary[num5] = num3;
							}
						}
						if (num < 7 || num > 8)
						{
							continue;
						}
						num5 = ((itemStruct.Id != 0) ? itemStruct.Id : num4);
						if (!_eqItems.ContainsKey(num5))
						{
							_eqItems[num5] = 0;
						}
						if (num4 != num5)
						{
							if (num2 != 0)
							{
								num3 = -1 * num2;
								Dictionary<int, int> eqItems;
								Dictionary<int, int> dictionary10 = (eqItems = _eqItems);
								int key8 = (key = num4);
								key = eqItems[key];
								dictionary10[key8] = key + num3;
							}
							num3 = itemStruct.Amount;
						}
						else
						{
							num3 = _backpack[num].items[itemStruct.SlotId].Amount - num2;
						}
						Dictionary<int, int> eqItems2;
						Dictionary<int, int> dictionary11 = (eqItems2 = _eqItems);
						int key9 = (key = num5);
						key = eqItems2[key];
						dictionary11[key9] = key + num3;
					}
					SortList();
					Event.Dispatch(1, new BackpackEvent(num, dictionary));
				}
			}
		}

		private void HandleBackpackRply(ulong id, List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[1];
			string value = strargs[0];
			if (!_package_strarg.ContainsKey(id))
			{
				_package_strarg.Add(id, new StringBuilder());
			}
			_package_strarg[id].Append(value);
			if (num != 1)
			{
				return;
			}
			value = _package_strarg[id].ToString();
			_package_strarg.Remove(id);
			string text = strargs[1];
			if (DEBUG_FLAG)
			{
				Log.Debug("jsonReply=" + value);
				Log.Debug("jsonBackpackInfo=" + text);
			}
			_items.Clear();
			_bpItems.Clear();
			_eqItems.Clear();
			BackpacksData obj = null;
			if (!JsonSerializationUtil.DeserializeObject(value, ref obj))
			{
				Log.Error("decode Backpack datas json error!");
				return;
			}
			int num2 = 0;
			_backpack.Clear();
			_backpackInfo.Clear();
			_storageList.Clear();
			_dungeonBackpackList.Clear();
			_questBackpackList.Clear();
			_battleBackpackItemList.Clear();
			_bpEqList.Clear();
			_bpQuartzList.Clear();
			_bpMasterQuartzList.Clear();
			_bpNormalQuartzList.Clear();
			_bpEnhancedQuartzList.Clear();
			_eqAccessoryList.Clear();
			_eqQuartzList.Clear();
			_eqRemainsList.Clear();
			_soulList.Clear();
			_actTicketList.Clear();
			InitEqBp();
			using (Dictionary<int, BackpackItemsData>.Enumerator enumerator = obj.backpacksData.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					num2 = enumerator.Current.Key;
					if (!_backpack.ContainsKey(num2))
					{
						_backpack[num2] = new BackpackStruct();
					}
					BackpackItemsData value2 = enumerator.Current.Value;
					if (value2.backpackItemData.Count <= 0)
					{
						continue;
					}
					_backpack[num2].items.Clear();
					foreach (KeyValuePair<int, BackpackItemData> backpackItemDatum in value2.backpackItemData)
					{
						BackpackItemData value3 = backpackItemDatum.Value;
						if (!RTDesignUtil.ItemForm.HasRow(value3.iid))
						{
							Log.Error("item id not exist:{0}", value3.iid);
							continue;
						}
						ItemStruct itemStruct = new ItemStruct();
						itemStruct.Id = value3.iid;
						itemStruct.SetInfo(itemStruct.Id);
						itemStruct.CbpType = num2;
						itemStruct.SlotId = value3.sid;
						itemStruct.UId = value3.uid;
						itemStruct.Amount = value3.amount;
						itemStruct.Attr = value3.attr;
						_backpack[num2].items[itemStruct.SlotId] = itemStruct;
						if (IsStarStone(itemStruct.Id))
						{
							if (!itemStruct.Attr.ContainsKey("star_stone"))
							{
								Log.Error("此星石為舊版道具，請銷毀, item Name = {0} ", itemStruct.ItemName);
							}
							else if (itemStruct.Attr["star_stone"].GetType() == typeof(JObject))
							{
								JObject jObject = itemStruct.Attr["star_stone"] as JObject;
								StarStoneData starStoneData = jObject.ToObject<StarStoneData>();
								SingletonBase<PlayerStarStone>.Instance.UpdateStarStone(itemStruct.UId, starStoneData);
							}
						}
						if (IsDungeonBackpack(num2) && itemStruct.Id != 0)
						{
							if (IsBattleDisplayItem(itemStruct))
							{
								_battleBackpackItemList.Add(itemStruct);
							}
							_dungeonBackpackList.Add(itemStruct);
						}
						if (IsStorage(num2) && itemStruct.Id != 0)
						{
							_storageList.Add(itemStruct);
						}
						AddBpEq(num2, itemStruct);
						if (IsBpQuartz(num2, itemStruct.Id))
						{
							_bpQuartzList.Add(itemStruct);
						}
						if (IsBpMasterQuartz(num2, itemStruct.Id))
						{
							_bpMasterQuartzList.Add(itemStruct);
						}
						if (IsBpNormalQuartz(num2, itemStruct.Id))
						{
							_bpNormalQuartzList.Add(itemStruct);
						}
						if (IsBpEnhancedQuartz(num2, itemStruct.Id))
						{
							_bpEnhancedQuartzList.Add(itemStruct);
						}
						if (IsEqAccessory(num2))
						{
							_eqAccessoryList.Add(itemStruct);
						}
						if (IsEqQuartz(num2))
						{
							_eqQuartzList.Add(itemStruct);
						}
						if (IsEqRemains(num2))
						{
							_eqRemainsList.Add(itemStruct);
						}
						if (IsSoul(num2))
						{
							_soulList.Add(itemStruct);
						}
						if (IsActTicket(itemStruct.Id))
						{
							_actTicketList.Add(itemStruct);
						}
						if (IsQuest(num2) && itemStruct.Id != 0)
						{
							_questBackpackList.Add(itemStruct);
						}
						if ((num2 >= 1 && num2 <= 6) || (num2 >= 9 && num2 <= 14))
						{
							if (_bpItems.ContainsKey(itemStruct.Id))
							{
								Dictionary<int, int> bpItems;
								Dictionary<int, int> dictionary = (bpItems = _bpItems);
								int id2;
								int key = (id2 = itemStruct.Id);
								id2 = bpItems[id2];
								dictionary[key] = id2 + itemStruct.Amount;
							}
							else
							{
								_bpItems[itemStruct.Id] = itemStruct.Amount;
							}
							BackpackType key2 = ClientBackpackTypeTransferToBackpackType((ClientBackpackType)num2);
							if (!_items.ContainsKey(key2))
							{
								_items[key2] = new Dictionary<int, int>();
							}
							if (_items[key2].ContainsKey(itemStruct.Id))
							{
								Dictionary<int, int> dictionary2;
								Dictionary<int, int> dictionary3 = (dictionary2 = _items[key2]);
								int id2;
								int key3 = (id2 = itemStruct.Id);
								id2 = dictionary2[id2];
								dictionary3[key3] = id2 + itemStruct.Amount;
							}
							else
							{
								_items[key2][itemStruct.Id] = itemStruct.Amount;
							}
						}
						if (num2 >= 7 && num2 <= 8)
						{
							if (_eqItems.ContainsKey(itemStruct.Id))
							{
								Dictionary<int, int> eqItems;
								Dictionary<int, int> dictionary4 = (eqItems = _eqItems);
								int id2;
								int key4 = (id2 = itemStruct.Id);
								id2 = eqItems[id2];
								dictionary4[key4] = id2 + itemStruct.Amount;
							}
							else
							{
								_eqItems[itemStruct.Id] = itemStruct.Amount;
							}
						}
					}
				}
			}
			SortList();
			SetBackpackInfo(text);
			RpcReqDone(id);
			synced = true;
			SingletonBase<PlayerRoleShop>.Instance.RequestServerGetValidIds();
			Event.Dispatch(13, new BackpackEvent(0, null));
		}

		private void SortList()
		{
			_dungeonBackpackList.Sort(SortComparison);
			_battleBackpackItemList.Sort(SortComparison);
			_storageList.Sort(SortComparison);
			_bpQuartzList.Sort(SortComparison);
			_bpMasterQuartzList.Sort(SortComparison);
			_bpNormalQuartzList.Sort(SortComparison);
			_bpEnhancedQuartzList.Sort(SortComparison);
			_eqAccessoryList.Sort(SortComparison);
			_eqQuartzList.Sort(SortComparison);
			_eqRemainsList.Sort(SortComparison);
			_questBackpackList.Sort(SortComparison);
			_soulList.Sort(SortComparison);
			_actTicketList.Sort(SortComparison);
			_starStoneList.Sort(SortComparison);
			foreach (KeyValuePair<EquipmentItemType, List<ItemStruct>> bpEq in _bpEqList)
			{
				bpEq.Value.Sort(SortRarityComparison);
			}
		}

		private void HandleDropItem(List<uint> intargs, List<string> strargs)
		{
			if (intargs[1] != 0)
			{
				return;
			}
			string json = strargs[0];
			List<List<int>> obj = null;
			if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				Log.Error("decode dropItems json error!");
				return;
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			for (int i = 0; i < obj.Count; i++)
			{
				List<int> list = obj[i];
				dictionary[list[0]] = list[1];
			}
			Event.Dispatch(6, new BackpackEvent(dictionary));
		}

		private void HandleExchangeItem(List<uint> intargs)
		{
			Event.Dispatch(9, new BackpackEvent());
		}

		private void HandleIdentify(List<uint> intargs, List<string> strargs)
		{
			BackpackErrno backpackErrno = (BackpackErrno)intargs[1];
			if (backpackErrno != 0)
			{
				Log.Error("identify rpc errno = " + backpackErrno);
				return;
			}
			string text = strargs[0];
			if (DEBUG_FLAG)
			{
				Log.Debug("identify:" + text);
			}
			IdentifyDatas obj = null;
			if (!JsonSerializationUtil.DeserializeObject(text, ref obj))
			{
				Log.Error("decode identify json error!");
			}
			else
			{
				Event.Dispatch(8, new BackpackEvent(obj.identifyItems));
			}
		}

		private void HandleSellItem(List<uint> intargs)
		{
			if (intargs[1] != 0)
			{
				BR.GSceneMgr.ShowConfirmMsg(200008427, null);
				return;
			}
			Event.Dispatch(5, new BackpackEvent());
			BR.GSceneMgr.ShowConfirmMsg(100020036, null);
		}

		private void HandleWearEquipment(List<uint> intargs)
		{
			Event.Dispatch(3, new BackpackEvent());
		}

		private void HandleUpgradeEquipment(List<uint> intargs)
		{
			UpgradeRpcErrno upgradeRpcErrno = (UpgradeRpcErrno)intargs[1];
			if (upgradeRpcErrno != 0)
			{
				Log.Error("upgrade equipment error:" + upgradeRpcErrno);
				int num = 1026;
				switch (upgradeRpcErrno)
				{
				case UpgradeRpcErrno.NotEnoughCurrency:
					num = 1026;
					break;
				case UpgradeRpcErrno.NotEnoughItems:
					num = 1027;
					break;
				default:
				{
					num = 4;
					List<string> list = new List<string>();
					list.Add(upgradeRpcErrno.ToString());
					BR.GSceneMgr.ShowConfirmMsg(num, null, UnitSettingOption.TextFormatParam(list.ToArray()));
					return;
				}
				}
				BR.GSceneMgr.ShowConfirmMsg(num, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else
			{
				Event.Dispatch(4, new BackpackEvent());
			}
		}

		private void HandleTriggerModifyItem(List<string> strargs)
		{
			string json = strargs[0];
			List<List<int>> obj = null;
			if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				Log.Error("decode modifyItems json error!");
				return;
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			for (int i = 0; i < obj.Count; i++)
			{
				List<int> list = obj[i];
				switch ((TriggerModifyItemType)list[0])
				{
				case TriggerModifyItemType.Add:
					dictionary[list[1]] = list[2];
					break;
				case TriggerModifyItemType.Remove:
					dictionary[list[1]] = list[2] * -1;
					break;
				}
			}
			Event.Dispatch(7, new BackpackEvent(dictionary));
		}

		private void HandleBackpackExtended(List<string> strargs)
		{
			string text = strargs[0];
			if (DEBUG_FLAG)
			{
				Log.Debug("backpack info:" + text);
			}
			SetBackpackInfo(text);
		}

		private void HandleBuyBackpackCapacity(List<uint> intargs)
		{
			if (intargs[1] != 0)
			{
				int contentID = 7606;
				BR.GSceneMgr.ShowConfirmMsg(contentID, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		private void HandleUpgradeEnhanceEquipment(List<uint> intargs)
		{
			int num = (int)intargs[1];
			if (num != 0)
			{
				Log.Error("handle upgrade enhance eq error:{0}", num);
			}
			int num2 = (int)intargs[2];
			Event.Dispatch(10, new BackpackEvent(num2));
		}

		private void HandleRecreateEnhanceEquipment(List<uint> intargs)
		{
			int num = (int)intargs[1];
			if (num != 0)
			{
				Log.Error("handle recreate eq error:{0}", num);
			}
			int num2 = 0;
			if (intargs.Count == 3)
			{
				num2 = (int)intargs[2];
			}
			Event.Dispatch(11, new BackpackEvent(num2));
		}

		private void HandleEnchant(List<uint> intargs)
		{
			int num = (int)intargs[1];
			if (num != 0)
			{
				Log.Error("handle enchant eq error:{0}", num);
			}
			Event.Dispatch(12, new BackpackEvent());
		}

		private void HandleEnchantTimes(ulong id, List<uint> intargs)
		{
			_enchantTimes = (int)intargs[1];
			RpcReqDone(id);
		}

		private string ConvertJsonTable(string str)
		{
			if (!string.IsNullOrEmpty(str) && str == "[]")
			{
				str = "{}";
			}
			return str;
		}

		private string ConvertJsonArray(string str)
		{
			if (!string.IsNullOrEmpty(str) && str == "{}")
			{
				str = "[]";
			}
			return str;
		}

		private void SetBackpackInfo(string json)
		{
			if (json == null)
			{
				return;
			}
			List<List<int>> obj = null;
			if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				Log.Error("decode BackpackInfo json error!");
				return;
			}
			int num = 0;
			int num2 = 0;
			bool flag = false;
			int num3 = 0;
			for (int i = 0; i < obj.Count; i++)
			{
				num3 = i + 1;
				if (!_backpackInfo.ContainsKey(num3))
				{
					_backpackInfo[num3] = new BackpackInfo();
				}
				List<int> list = obj[i];
				if (list != null && list.Count > 0)
				{
					num = _backpackInfo[num3].capacity;
					num2 = list[0];
					if (num != num2)
					{
						_backpackInfo[num3].capacity = num2;
						flag = true;
					}
					num = _backpackInfo[num3].quantity;
					num2 = list[1];
					if (num != num2)
					{
						_backpackInfo[num3].quantity = num2;
						flag = true;
					}
					_backpackInfo[num3].buyCapacityLimit = list[2];
					_backpackInfo[num3].buyCapacity = list[3];
					if (flag)
					{
						Event.Dispatch(2, new BackpackEvent(BackpackTypeTransferToClientBackpackType((BackpackType)num3)));
					}
				}
			}
		}

		private bool IsDungeonBackpack(int cbt)
		{
			ClientBackpackType clientBackpackType = ClientBackpackType.DungeonNormal;
			return cbt == (int)clientBackpackType;
		}

		private bool IsStorage(int cbt)
		{
			ClientBackpackType clientBackpackType = ClientBackpackType.StorageNormal;
			ClientBackpackType clientBackpackType2 = ClientBackpackType.StorageMaterial;
			ClientBackpackType clientBackpackType3 = ClientBackpackType.StorageWeapon;
			ClientBackpackType clientBackpackType4 = ClientBackpackType.StorageQuartz;
			bool flag = cbt >= (int)clientBackpackType && cbt <= (int)clientBackpackType2;
			bool flag2 = cbt >= (int)clientBackpackType3 && cbt <= (int)clientBackpackType4;
			return flag || flag2;
		}

		private bool IsQuest(int cbt)
		{
			return cbt == 1;
		}

		private bool IsInBackpack(int cbt)
		{
			return IsDungeonBackpack(cbt) || IsStorage(cbt);
		}

		private bool IsBpAccessory(int cbt, int itemId)
		{
			if (!IsInBackpack(cbt))
			{
				return false;
			}
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemId);
			if (!row.IsAvailable())
			{
				return false;
			}
			return row.Class == 4;
		}

		private bool IsBpEq(int cbt, int itemId)
		{
			if (!IsInBackpack(cbt))
			{
				return false;
			}
			if (itemId == 0)
			{
				return false;
			}
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemId);
			if (!row.IsAvailable())
			{
				return false;
			}
			if (row.Class == 4)
			{
				return true;
			}
			if (row.Class == 12)
			{
				return true;
			}
			if (row.Class == 13)
			{
				return true;
			}
			if (row.Class == 14)
			{
				return true;
			}
			return false;
		}

		private EquipmentItemType GetItemEqType(ItemStruct item)
		{
			if (item.Class == 4)
			{
				return EquipmentItemType.Jewelry;
			}
			if (item.Class == 12)
			{
				return EquipmentItemType.Weapon;
			}
			if (item.Class == 13)
			{
				return EquipmentItemType.Armor;
			}
			if (item.Class == 14)
			{
				return EquipmentItemType.Boots;
			}
			return EquipmentItemType.Weapon;
		}

		private void InitEqBp()
		{
			Array values = Enum.GetValues(typeof(EquipmentItemType));
			for (int i = 0; i < values.Length; i++)
			{
				EquipmentItemType key = (EquipmentItemType)(int)values.GetValue(i);
				if (!_bpEqList.ContainsKey(key))
				{
					_bpEqList[key] = new List<ItemStruct>();
				}
			}
		}

		private void AddBpEq(int cbt, ItemStruct item)
		{
			if (item != null && IsBpEq(cbt, item.Id))
			{
				EquipmentItemType itemEqType = GetItemEqType(item);
				_bpEqList[itemEqType].Add(item);
			}
		}

		private bool IsBpQuartz(int cbt, int itemId)
		{
			if (!IsInBackpack(cbt))
			{
				return false;
			}
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemId);
			if (!row.IsAvailable())
			{
				return false;
			}
			return row.Class == 7 || row.Class == 6 || row.Class == 15;
		}

		private bool IsBpMasterQuartz(int cbt, int itemId)
		{
			if (!IsInBackpack(cbt))
			{
				return false;
			}
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemId);
			if (!row.IsAvailable())
			{
				return false;
			}
			return row.Class == 7;
		}

		private bool IsBpNormalQuartz(int cbt, int itemId)
		{
			if (!IsInBackpack(cbt))
			{
				return false;
			}
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemId);
			if (!row.IsAvailable())
			{
				return false;
			}
			return row.Class == 6 || row.Class == 15;
		}

		private bool IsBpEnhancedQuartz(int cbt, int itemId)
		{
			if (!IsInBackpack(cbt))
			{
				return false;
			}
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemId);
			if (!row.IsAvailable())
			{
				return false;
			}
			return row.Class == 15;
		}

		private bool IsEqRemains(int cbt)
		{
			return cbt == 6;
		}

		private bool IsEqAccessory(int cbt)
		{
			return cbt == 7;
		}

		private bool IsEqQuartz(int cbt)
		{
			return cbt == 8;
		}

		private bool IsSoul(int cbt)
		{
			return cbt == 9;
		}

		private bool IsActTicket(int itemId)
		{
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemId);
			if (!row.IsAvailable())
			{
				return false;
			}
			return row.Class == 10;
		}

		private bool IsStarStone(int itemId)
		{
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemId);
			if (!row.IsAvailable())
			{
				return false;
			}
			return row.Class == 16;
		}

		public bool IsBattleDisplayItem(ItemStruct item)
		{
			if (item.BattleGroup == 0)
			{
				return false;
			}
			return true;
		}

		private void ChangeBackpackList(ItemStruct item)
		{
			ChangeDungeonBackpackList(item);
			ChangeBattleBackpackItemList(item);
		}

		private void ChangeDungeonBackpackList(ItemStruct item)
		{
			int num = _dungeonBackpackList.FindIndex((ItemStruct x) => x.SlotId == item.SlotId);
			if (item.Id != 0)
			{
				if (num != -1)
				{
					_dungeonBackpackList[num] = item;
				}
				else
				{
					_dungeonBackpackList.Add(item);
				}
			}
			else if (num != -1)
			{
				_dungeonBackpackList.RemoveAt(num);
			}
		}

		private void ChangeBattleBackpackItemList(ItemStruct item)
		{
			int num = _battleBackpackItemList.FindIndex((ItemStruct x) => x.SlotId == item.SlotId);
			if (item.Id != 0)
			{
				if (IsBattleDisplayItem(item))
				{
					if (num != -1)
					{
						_battleBackpackItemList[num] = item;
					}
					else
					{
						_battleBackpackItemList.Add(item);
					}
				}
			}
			else if (num != -1)
			{
				_battleBackpackItemList.RemoveAt(num);
			}
		}

		private void ChangeStorageList(ItemStruct item)
		{
			int num = _storageList.FindIndex((ItemStruct x) => x.SlotId == item.SlotId);
			if (item.Id != 0)
			{
				if (num != -1)
				{
					_storageList[num] = item;
				}
				else
				{
					_storageList.Add(item);
				}
			}
			else if (num != -1)
			{
				_storageList.RemoveAt(num);
			}
		}

		private void ChangeBpEqList(int cbt, ItemStruct item)
		{
			if (item == null)
			{
				return;
			}
			using (Dictionary<EquipmentItemType, List<ItemStruct>>.Enumerator enumerator = _bpEqList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					int num = enumerator.Current.Value.FindIndex((ItemStruct x) => x.CbpType == item.CbpType && x.SlotId == item.SlotId);
					if (num != -1)
					{
						if (item.Id == 0)
						{
							_bpEqList[enumerator.Current.Key].RemoveAt(num);
							return;
						}
						if (IsBpEq(cbt, item.Id))
						{
							_bpEqList[enumerator.Current.Key][num] = item;
							return;
						}
					}
				}
			}
			if (IsBpEq(cbt, item.Id))
			{
				EquipmentItemType itemEqType = GetItemEqType(item);
				_bpEqList[itemEqType].Add(item);
			}
		}

		private void ChangeBpQuartzList(ItemStruct item)
		{
			int num = _bpQuartzList.FindIndex((ItemStruct x) => x.CbpType == item.CbpType && x.SlotId == item.SlotId);
			if (item.Id != 0)
			{
				if (IsBpQuartz(item.CbpType, item.Id))
				{
					if (num != -1)
					{
						_bpQuartzList[num] = item;
					}
					else
					{
						_bpQuartzList.Add(item);
					}
				}
			}
			else if (num != -1)
			{
				_bpQuartzList.RemoveAt(num);
			}
		}

		private void ChangeBpMasterQuartzList(ItemStruct item)
		{
			int num = _bpMasterQuartzList.FindIndex((ItemStruct x) => x.CbpType == item.CbpType && x.SlotId == item.SlotId);
			if (item.Id != 0)
			{
				if (IsBpMasterQuartz(item.CbpType, item.Id))
				{
					if (num != -1)
					{
						_bpMasterQuartzList[num] = item;
					}
					else
					{
						_bpMasterQuartzList.Add(item);
					}
				}
			}
			else if (num != -1)
			{
				_bpMasterQuartzList.RemoveAt(num);
			}
		}

		private void ChangeBpNormalQuartzList(ItemStruct item)
		{
			int num = _bpNormalQuartzList.FindIndex((ItemStruct x) => x.CbpType == item.CbpType && x.SlotId == item.SlotId);
			if (item.Id != 0)
			{
				if (IsBpNormalQuartz(item.CbpType, item.Id))
				{
					if (num != -1)
					{
						_bpNormalQuartzList[num] = item;
					}
					else
					{
						_bpNormalQuartzList.Add(item);
					}
				}
			}
			else if (num != -1)
			{
				_bpNormalQuartzList.RemoveAt(num);
			}
		}

		private void ChangeBpEnhancedQuartzList(ItemStruct item)
		{
			int num = _bpEnhancedQuartzList.FindIndex((ItemStruct x) => x.CbpType == item.CbpType && x.SlotId == item.SlotId);
			if (item.Id != 0)
			{
				if (IsBpEnhancedQuartz(item.CbpType, item.Id))
				{
					if (num != -1)
					{
						_bpEnhancedQuartzList[num] = item;
					}
					else
					{
						_bpEnhancedQuartzList.Add(item);
					}
				}
			}
			else if (num != -1)
			{
				_bpEnhancedQuartzList.RemoveAt(num);
			}
		}

		private void ChangeEqAccessoryList(ItemStruct item)
		{
			int num = _eqAccessoryList.FindIndex((ItemStruct x) => x.CbpType == item.CbpType && x.SlotId == item.SlotId);
			if (item.Id != 0)
			{
				if (IsEqAccessory(item.CbpType))
				{
					if (num != -1)
					{
						_eqAccessoryList[num] = item;
					}
					else
					{
						_eqAccessoryList.Add(item);
					}
				}
			}
			else if (num != -1)
			{
				_eqAccessoryList.RemoveAt(num);
			}
		}

		private void ChangeEqQuartzList(ItemStruct item)
		{
			int num = _eqQuartzList.FindIndex((ItemStruct x) => x.CbpType == item.CbpType && x.SlotId == item.SlotId);
			if (item.Id != 0)
			{
				if (IsEqQuartz(item.CbpType))
				{
					if (num != -1)
					{
						_eqQuartzList[num] = item;
					}
					else
					{
						_eqQuartzList.Add(item);
					}
				}
			}
			else if (num != -1)
			{
				_eqQuartzList.RemoveAt(num);
			}
		}

		private void ChangeEqRemainsList(ItemStruct item)
		{
			int num = _eqRemainsList.FindIndex((ItemStruct x) => x.CbpType == item.CbpType && x.SlotId == item.SlotId);
			if (item.Id != 0)
			{
				if (IsEqRemains(item.CbpType))
				{
					if (num != -1)
					{
						_eqRemainsList[num] = item;
					}
					else
					{
						_eqRemainsList.Add(item);
					}
				}
			}
			else if (num != -1)
			{
				_eqRemainsList.RemoveAt(num);
			}
		}

		private void ChangeQuestList(ItemStruct item)
		{
			int num = _questBackpackList.FindIndex((ItemStruct x) => x.SlotId == item.SlotId);
			if (item.Id != 0)
			{
				if (num != -1)
				{
					_questBackpackList[num] = item;
				}
				else
				{
					_questBackpackList.Add(item);
				}
			}
			else if (num != -1)
			{
				_questBackpackList.RemoveAt(num);
			}
		}

		private void ChangeSoulList(ItemStruct item)
		{
			int num = _soulList.FindIndex((ItemStruct x) => x.CbpType == item.CbpType && x.SlotId == item.SlotId);
			if (item.Id != 0)
			{
				if (IsSoul(item.CbpType))
				{
					if (num != -1)
					{
						_soulList[num] = item;
					}
					else
					{
						_soulList.Add(item);
					}
				}
			}
			else if (num != -1)
			{
				_soulList.RemoveAt(num);
			}
		}

		private void ChangeStartStoneList(ItemStruct item)
		{
			int num = _starStoneList.FindIndex((ItemStruct x) => x.CbpType == item.CbpType && x.SlotId == item.SlotId);
			if (item.Id != 0)
			{
				if (IsSoul(item.CbpType))
				{
					if (num != -1)
					{
						_starStoneList[num] = item;
					}
					else
					{
						_starStoneList.Add(item);
					}
				}
			}
			else if (num != -1)
			{
				_starStoneList.RemoveAt(num);
			}
		}

		private void ChangeActTicketList(ItemStruct item)
		{
			int num = _actTicketList.FindIndex((ItemStruct x) => x.CbpType == item.CbpType && x.SlotId == item.SlotId);
			if (item.Id != 0)
			{
				if (IsActTicket(item.Id))
				{
					if (num != -1)
					{
						_actTicketList[num] = item;
					}
					else
					{
						_actTicketList.Add(item);
					}
				}
			}
			else if (num != -1)
			{
				_actTicketList.RemoveAt(num);
			}
		}

		private int SortComparison(ItemStruct x, ItemStruct y)
		{
			int result = 1;
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(x.Id);
			R_DesignItemRow row2 = RTDesignUtil.ItemForm.GetRow(y.Id);
			if (row.Order < row2.Order)
			{
				result = -1;
			}
			else if (row.Order == row2.Order)
			{
				if (row.Id < row2.Id)
				{
					result = -1;
				}
				else if (row.Id == row2.Id && x.SlotId < y.SlotId)
				{
					result = -1;
				}
			}
			return result;
		}

		private int SortRarityComparison(ItemStruct x, ItemStruct y)
		{
			int result = 1;
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(x.Id);
			R_DesignItemRow row2 = RTDesignUtil.ItemForm.GetRow(y.Id);
			if (row.Rarity > row2.Rarity)
			{
				result = -1;
			}
			else if (row.Rarity == row2.Rarity)
			{
				if (row.Id > row2.Id)
				{
					result = -1;
				}
				else if (row.Id == row2.Id && x.SlotId < y.SlotId)
				{
					result = -1;
				}
			}
			return result;
		}
	}
}
