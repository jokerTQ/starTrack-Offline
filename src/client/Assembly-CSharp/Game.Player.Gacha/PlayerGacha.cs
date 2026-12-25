#define LOG_DEBUG
using System;
using System.Collections.Generic;
using System.Text;
using Defines;
using Game.Common;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Core.Player;
using Game.Core.Scene;
using Game.Core.Util;
using Game.Design;
using Game.Gacha;
using Game.Gui.Panel;
using Game.Mall;
using Game.Play.Gacha;
using Game.Player.Backpack;
using Game.Player.Currency;
using Game.Player.Mall;
using TitanStack;
using TitanUtil;

namespace Game.Player.Gacha
{
	public sealed class PlayerGacha : PlayerBase<PlayerGacha>
	{
		public class GachaRpcReq : AsyncOpBase
		{
			private GachaException _gachaException;

			public GachaException GachaException
			{
				get
				{
					if (_gachaException == null && base.InternalError != null)
					{
						int no = base.InternalError.No;
						if (no == 5)
						{
							_gachaException = new GachaException(16);
						}
						else
						{
							_gachaException = new GachaException(17, base.InternalError.ToString());
						}
					}
					return _gachaException;
				}
			}

			public override ExceptionBase Error => GachaException;

			public GachaRpcReq(ulong id, float timeout)
				: base(id, timeout)
			{
				_gachaException = null;
			}

			protected override void OnExecute(params object[] args)
			{
				GachaRpcCmd cmd = (GachaRpcCmd)(int)args[0];
				List<uint> intArgs = args[1] as List<uint>;
				List<string> strArgs = args[2] as List<string>;
				SendBackpackServerCmd(cmd, base.Id, intArgs, strArgs);
			}

			public void Done(GachaException GachaException)
			{
				_gachaException = GachaException;
				Done();
			}

			public static GachaException ToGachaException(GachaErrno errno, params object[] args)
			{
				switch (errno)
				{
				case GachaErrno.Success:
					return null;
				case GachaErrno.CooldownNotOver:
					return new GachaException(32);
				default:
					return new GachaException(33, errno);
				}
			}

			protected static void SendBackpackServerCmd(GachaRpcCmd cmd, ulong id, List<uint> intArgs, List<string> strArgs)
			{
				ServerRpc.PlayerGachaServerCmd((uint)cmd, intArgs, strArgs);
			}
		}

		private static bool DEBUG_FLAG;

		private int _gachaBoxId;

		private StringBuilder _package_strarg = new StringBuilder();

		private Dictionary<GachaRpcCmd, GachaRpcReq> _rpcReq = new Dictionary<GachaRpcCmd, GachaRpcReq>(new GachaRpcCmdComparer());

		private Dictionary<int, GachaBox> _gachaBoxDic = new Dictionary<int, GachaBox>();

		private Dictionary<int, Dictionary<int, int>> _gachaRoleHistory = new Dictionary<int, Dictionary<int, int>>();

		private Dictionary<int, Dictionary<int, int>> _gachaRoleRarityTotal = new Dictionary<int, Dictionary<int, int>>();

		private Dictionary<int, bool> _unlockDic = new Dictionary<int, bool>();

		private Dictionary<int, bool> _everGetDic = new Dictionary<int, bool>();

		private Dictionary<int, int> _boxLimitedDic = new Dictionary<int, int>();

		private Dictionary<int, bool> _unlockBoxDic = new Dictionary<int, bool>();

		private Dictionary<int, bool> _dailyGachaed = new Dictionary<int, bool>();

		private Dictionary<int, List<R_DesignGachaBoxRow>> _iapSortBoxs;

		private bool _iapGetValidBoxID;

		private Dictionary<int, int> _progressTimesDic = new Dictionary<int, int>();

		private Dictionary<int, int> _pregachaVersionDic = new Dictionary<int, int>();

		private List<int> _tempGetRole = new List<int>();

		private double _lastSendGachaReqTimestamp;

		private int _mallID;

		private PayPregachaType _payPregachaType = PayPregachaType.Cash;

		private TimesRecord _timesRecord = new TimesRecord();

		public int HighSpTicketItemId;

		public int LowSpTicketItemId;

		public int LastGachaBoxId;

		public GachaMethodType LastGachaMethodType = GachaMethodType.A;

		public bool LastAutoBuy;

		public SpTicketType LastSpTicketType;

		public int LastGachaBoxDemand;

		public int LastGachaBoxDemandIconId;

		public EventDispatcher<GachaEvent> Event { get; private set; }

		public Dictionary<int, int> ProgressGachaTimes => _progressTimesDic;

		public PayPregachaType PayPregachaType => _payPregachaType;

		private void Awake()
		{
			Event = new EventDispatcher<GachaEvent>();
			_gachaBoxId = 0;
			if (BR.Lang == E_Lang.Cn)
			{
				_payPregachaType = PayPregachaType.Token;
			}
		}

		private Dictionary<int, GachaData> GetGroupGachaData(int boxId)
		{
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(boxId);
			if (!row.IsAvailable())
			{
				return null;
			}
			int gachaGroupId = row.GachaGroupId;
			Dictionary<int, Dictionary<int, GachaData>> gachaGroupDatas = RTDesignUtil.GachaForm.GachaGroupDatas;
			if (!gachaGroupDatas.ContainsKey(gachaGroupId))
			{
				return null;
			}
			return gachaGroupDatas[gachaGroupId];
		}

		private Dictionary<int, GachaData> GetGroupRarityGachaData(int boxId)
		{
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(boxId);
			if (!row.IsAvailable())
			{
				return null;
			}
			int gachaGroupId = row.GachaGroupId;
			Dictionary<int, Dictionary<int, GachaData>> gachaGroupRatioDatas = RTDesignUtil.GachaForm.GachaGroupRatioDatas;
			if (!gachaGroupRatioDatas.ContainsKey(gachaGroupId))
			{
				return null;
			}
			return gachaGroupRatioDatas[gachaGroupId];
		}

		private void IAPSetValidGachaBoxsID(List<int> boxsID)
		{
			if (boxsID.Count <= 0)
			{
				return;
			}
			if (_iapSortBoxs == null)
			{
				_iapSortBoxs = new Dictionary<int, List<R_DesignGachaBoxRow>>();
			}
			else
			{
				_iapSortBoxs.Clear();
			}
			for (int i = 0; i < boxsID.Count; i++)
			{
				R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(boxsID[i]);
				if (!SingletonBase<PlayerGacha>.Instance.IsLimitedBoxFull(boxsID[i]) || SingletonBase<PlayerGacha>.Instance.GetResetCost(boxsID[i]) > 0)
				{
					if (!_iapSortBoxs.ContainsKey(row.GachaType))
					{
						List<R_DesignGachaBoxRow> list = new List<R_DesignGachaBoxRow>();
						list.Add(row);
						_iapSortBoxs.Add(row.GachaType, list);
					}
					else
					{
						_iapSortBoxs[row.GachaType].Add(row);
					}
				}
			}
		}

		public bool IsInDuration(int id)
		{
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(id);
			if (!row.IsAvailable())
			{
				return false;
			}
			if (DateTime.UtcNow < row.UtcDateStart)
			{
				return false;
			}
			if (DateTime.UtcNow > row.UtcDateEnd)
			{
				return false;
			}
			return true;
		}

		public int GetOwnGachaRoleNumber(int boxId)
		{
			int num = 0;
			if (!_gachaRoleHistory.ContainsKey(boxId))
			{
				return 0;
			}
			foreach (KeyValuePair<int, int> item in _gachaRoleHistory[boxId])
			{
				num += item.Value;
			}
			return num;
		}

		public int GetBoxTotalRoleNumber(int boxId)
		{
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(boxId);
			if (!row.IsAvailable())
			{
				return 0;
			}
			int gachaGroupId = row.GachaGroupId;
			int result = 0;
			if (RTDesignUtil.GachaForm.GachaGroupTotalRoles.ContainsKey(gachaGroupId))
			{
				result = RTDesignUtil.GachaForm.GachaGroupTotalRoles[gachaGroupId];
			}
			return result;
		}

		public int GetBoxTotalRoleNumberWithoutLocked(int boxId)
		{
			Dictionary<int, GachaData> groupGachaData = GetGroupGachaData(boxId);
			if (groupGachaData == null)
			{
				return 0;
			}
			int num = 0;
			using (Dictionary<int, GachaData>.Enumerator enumerator = groupGachaData.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (RTDesignUtil.GachaForm.GetRow(enumerator.Current.Key).GachaLocked != 1 || _unlockDic.ContainsKey(enumerator.Current.Key))
					{
						num += enumerator.Current.Value.TotalRole;
					}
				}
				return num;
			}
		}

		public int GetBoxReserveRoleNumber(int boxId)
		{
			int ownGachaRoleNumber = GetOwnGachaRoleNumber(boxId);
			int boxTotalRoleNumberWithoutLocked = GetBoxTotalRoleNumberWithoutLocked(boxId);
			return boxTotalRoleNumberWithoutLocked - ownGachaRoleNumber;
		}

		public int GetBoxReserveLimitNumber(int boxId)
		{
			int gachaedNumber = GetGachaedNumber(boxId);
			int limitNumber = GetLimitNumber(boxId);
			return limitNumber - gachaedNumber;
		}

		public int GetGachaedNumber(int boxId)
		{
			if (!_boxLimitedDic.ContainsKey(boxId))
			{
				return 0;
			}
			return _boxLimitedDic[boxId];
		}

		public bool IsMethodBEnable(int boxId)
		{
			int gachaMethod = RTDesignUtil.GachaBoxForm.GetRow(boxId).GachaMethod;
			int numberB = RTDesignUtil.GachaMethodForm.GetRow(gachaMethod).NumberB;
			if (numberB <= 0)
			{
				return false;
			}
			if (!IsProbabilityBox(boxId))
			{
				int boxReserveRoleNumber = GetBoxReserveRoleNumber(boxId);
				if (boxReserveRoleNumber < numberB)
				{
					return false;
				}
			}
			return true;
		}

		public bool IsTarget(int boxId, int roleId)
		{
			int[] gachaTarget = RTDesignUtil.GachaBoxForm.GetRow(boxId).GachaTarget;
			for (int i = 0; i < gachaTarget.Length; i++)
			{
				if (gachaTarget[i] == roleId)
				{
					return true;
				}
			}
			return false;
		}

		public bool IsJackpotEffect(int boxId, int roleId)
		{
			int gachaIdByRoleId = GetGachaIdByRoleId(boxId, roleId);
			if (gachaIdByRoleId == 0)
			{
				return false;
			}
			return RTDesignUtil.GachaForm.GetRow(gachaIdByRoleId).JackpotEffect == 1;
		}

		public bool IsShowRole(int boxId, int roleId)
		{
			if (IsTarget(boxId, roleId))
			{
				return true;
			}
			if (IsJackpotEffect(boxId, roleId))
			{
				return true;
			}
			if (_everGetDic.ContainsKey(roleId))
			{
				return false;
			}
			return true;
		}

		public void AddEverGet(int roleId)
		{
			if (!_everGetDic.ContainsKey(roleId))
			{
				_everGetDic[roleId] = true;
			}
		}

		public void AddEverGet()
		{
			if (_tempGetRole.Count > 0)
			{
				for (int i = 0; i < _tempGetRole.Count; i++)
				{
					AddEverGet(_tempGetRole[i]);
				}
				_tempGetRole.Clear();
			}
		}

		public void ClearEverGet()
		{
			_everGetDic.Clear();
		}

		public int GetGachaPriceNumber(int boxId, bool method1 = true)
		{
			int num = 0;
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(boxId);
			num = ((!method1) ? row.GachaMethod2 : row.GachaMethod);
			int priceType = RTDesignUtil.GachaMethodForm.GetRow(num).PriceType;
			if (row.PregachaVersion != 0 && PayPregachaType == PayPregachaType.Cash)
			{
				int mallId = row.MallId;
				if (mallId != 0)
				{
					return RTDesignUtil.MallForm.GetRow(mallId).Price;
				}
			}
			return GetGachaPriceNumberByPriceType(priceType);
		}

		public int GetGachaPriceNumberByPriceType(int priceType)
		{
			switch (priceType)
			{
			case -1:
				return (int)SingletonBase<PlayerCurrency>.Instance.Balance(Game.Player.Currency.CurrencyType.Cash);
			case -2:
				return SingletonBase<PlayerBackpack>.Instance.GetItemCount(121);
			case -3:
				return (int)SingletonBase<PlayerCurrency>.Instance.Balance(Game.Player.Currency.CurrencyType.Friendship);
			case -4:
				return (int)SingletonBase<PlayerCurrency>.Instance.AmountCash(Game.Player.Currency.CurrencyType.Cash);
			case -5:
				return (int)SingletonBase<PlayerCurrency>.Instance.AmountFree(Game.Player.Currency.CurrencyType.Cash);
			case -6:
				return (int)SingletonBase<PlayerCurrency>.Instance.Balance(Game.Player.Currency.CurrencyType.Mira);
			default:
				return SingletonBase<PlayerBackpack>.Instance.GetItemCount(priceType);
			}
		}

		public bool IsPriceEnough(int boxId, GachaMethodType type, bool method1 = true)
		{
			if (boxId == 0)
			{
				return false;
			}
			int num = 0;
			int gachaPriceNumber = GetGachaPriceNumber(boxId, method1);
			int num2 = 0;
			num2 = ((!method1) ? RTDesignUtil.GachaBoxForm.GetRow(boxId).GachaMethod2 : RTDesignUtil.GachaBoxForm.GetRow(boxId).GachaMethod);
			R_DesignGachaMethodRow row = RTDesignUtil.GachaMethodForm.GetRow(num2);
			switch (type)
			{
			case GachaMethodType.A:
				num = row.PriceA;
				break;
			case GachaMethodType.B:
				num = row.PriceB;
				break;
			}
			return gachaPriceNumber >= num;
		}

		public bool IsBoxLock(int boxId)
		{
			int unlockNotify = RTDesignUtil.GachaBoxForm.GetRow(boxId).UnlockNotify;
			if (unlockNotify == 1)
			{
				return !_unlockBoxDic.ContainsKey(boxId);
			}
			return false;
		}

		public bool CanGacha()
		{
			List<int> gachaBoxIds = RTDesignUtil.GachaBoxForm.GachaBoxIds;
			for (int i = 0; i < gachaBoxIds.Count; i++)
			{
				if (!IsInDuration(gachaBoxIds[i]) || IsLimitedBoxFull(gachaBoxIds[i]) || IsBoxLock(gachaBoxIds[i]))
				{
					continue;
				}
				if (IsPriceEnough(gachaBoxIds[i], GachaMethodType.A))
				{
					return true;
				}
				if (IsPriceEnough(gachaBoxIds[i], GachaMethodType.B))
				{
					return true;
				}
				if (RTDesignUtil.GachaBoxForm.GetRow(gachaBoxIds[i]).GachaMethod2 != 0)
				{
					if (IsPriceEnough(gachaBoxIds[i], GachaMethodType.A, method1: false))
					{
						return true;
					}
					if (IsPriceEnough(gachaBoxIds[i], GachaMethodType.B, method1: false))
					{
						return true;
					}
				}
			}
			return false;
		}

		public bool CanGacha(int boxId)
		{
			if (IsInDuration(boxId))
			{
				if (IsLimitedBoxFull(boxId))
				{
					return false;
				}
				if (IsPriceEnough(boxId, GachaMethodType.A))
				{
					return true;
				}
				if (IsPriceEnough(boxId, GachaMethodType.B))
				{
					return true;
				}
				if (RTDesignUtil.GachaBoxForm.GetRow(boxId).GachaMethod2 != 0)
				{
					if (IsPriceEnough(boxId, GachaMethodType.A, method1: false))
					{
						return true;
					}
					if (IsPriceEnough(boxId, GachaMethodType.B, method1: false))
					{
						return true;
					}
				}
			}
			return false;
		}

		public List<int> GetBoxRoleList(int boxId)
		{
			Dictionary<int, GachaData> groupGachaData = GetGroupGachaData(boxId);
			if (groupGachaData == null)
			{
				return null;
			}
			List<int> list = new List<int>();
			Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
			using (Dictionary<int, GachaData>.Enumerator enumerator = groupGachaData.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					for (int i = 0; i < enumerator.Current.Value.RoleList.Count; i++)
					{
						if (!dictionary.ContainsKey(enumerator.Current.Value.RoleList[i]))
						{
							list.Add(enumerator.Current.Value.RoleList[i]);
							dictionary[enumerator.Current.Value.RoleList[i]] = true;
						}
					}
				}
				return list;
			}
		}

		public int GetOwnRoleNumber(int boxId, int roleId)
		{
			if (_gachaRoleHistory.ContainsKey(boxId) && _gachaRoleHistory[boxId].ContainsKey(roleId))
			{
				return _gachaRoleHistory[boxId][roleId];
			}
			return 0;
		}

		public int GetTotalRoleNumber(int boxId, int roleId)
		{
			Dictionary<int, GachaData> groupGachaData = GetGroupGachaData(boxId);
			if (groupGachaData == null)
			{
				return 0;
			}
			int num = 0;
			using (Dictionary<int, GachaData>.Enumerator enumerator = groupGachaData.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value.Roles.ContainsKey(roleId))
					{
						num += enumerator.Current.Value.Roles[roleId];
					}
				}
				return num;
			}
		}

		public int GetGachaIdByRoleId(int boxId, int roleId)
		{
			Dictionary<int, GachaData> groupGachaData = GetGroupGachaData(boxId);
			if (groupGachaData == null)
			{
				return 0;
			}
			using (Dictionary<int, GachaData>.Enumerator enumerator = groupGachaData.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value.Roles.ContainsKey(roleId))
					{
						return enumerator.Current.Key;
					}
				}
			}
			return 0;
		}

		public int GetReserveRoleNumber(int boxId, int roleId)
		{
			int ownRoleNumber = GetOwnRoleNumber(boxId, roleId);
			int totalRoleNumber = GetTotalRoleNumber(boxId, roleId);
			int gachaIdByRoleId = GetGachaIdByRoleId(boxId, roleId);
			if (gachaIdByRoleId == 0)
			{
				return 0;
			}
			int gachaLocked = RTDesignUtil.GachaForm.GetRow(gachaIdByRoleId).GachaLocked;
			bool flag = _unlockDic.ContainsKey(gachaIdByRoleId);
			if (gachaLocked == 1 && !flag)
			{
				return -1;
			}
			return totalRoleNumber - ownRoleNumber;
		}

		public int GetOwnRarityRoleNumber(int boxId, int rarity)
		{
			int num = 0;
			if (_gachaRoleRarityTotal.ContainsKey(boxId))
			{
				using (Dictionary<int, int>.Enumerator enumerator = _gachaRoleRarityTotal[boxId].GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.Key == rarity)
						{
							num += enumerator.Current.Value;
						}
					}
				}
			}
			return num;
		}

		public int GetTotalRarityRoleNumberWithoutLocked(int boxId, int rarity)
		{
			Dictionary<int, GachaData> groupGachaData = GetGroupGachaData(boxId);
			if (groupGachaData == null)
			{
				return 0;
			}
			int num = 0;
			using (Dictionary<int, GachaData>.Enumerator enumerator = groupGachaData.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value.RarityRoles.ContainsKey(rarity) && (RTDesignUtil.GachaForm.GetRow(enumerator.Current.Key).GachaLocked != 1 || _unlockDic.ContainsKey(enumerator.Current.Key)))
					{
						num += enumerator.Current.Value.RarityRoles[rarity];
					}
				}
			}
			int lastOne = RTDesignUtil.GachaBoxForm.GetRow(boxId).LastOne;
			if (lastOne > 0 && RTDesignUtil.RoleForm.GetRow(lastOne).Rarity == rarity)
			{
				num++;
			}
			return num;
		}

		public int GetReserveRarityRoleNumber(int boxId, int rarity)
		{
			int ownRarityRoleNumber = GetOwnRarityRoleNumber(boxId, rarity);
			int totalRarityRoleNumberWithoutLocked = GetTotalRarityRoleNumberWithoutLocked(boxId, rarity);
			return totalRarityRoleNumberWithoutLocked - ownRarityRoleNumber;
		}

		public int GetRoleUnlockMsgId(int boxId, int roleId)
		{
			Dictionary<int, GachaData> groupGachaData = GetGroupGachaData(boxId);
			if (groupGachaData == null)
			{
				return 0;
			}
			using (Dictionary<int, GachaData>.Enumerator enumerator = groupGachaData.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value.UnlockMsg.ContainsKey(roleId))
					{
						return enumerator.Current.Value.UnlockMsg[roleId];
					}
				}
			}
			return 0;
		}

		public bool IsProbabilityBox(int boxId)
		{
			int boxType = RTDesignUtil.GachaBoxForm.GetRow(boxId).BoxType;
			if (boxType == 1)
			{
				return true;
			}
			return false;
		}

		public int GetResetCost(int boxId)
		{
			return RTDesignUtil.GachaBoxForm.GetRow(boxId).ResetCost;
		}

		public bool IsLimitedBox(int boxId)
		{
			return RTDesignUtil.GachaBoxForm.GetRow(boxId).BoxLimited > 0;
		}

		public int GetLimitNumber(int boxId)
		{
			return RTDesignUtil.GachaBoxForm.GetRow(boxId).BoxLimited;
		}

		public bool IsLimitedBoxFull(int boxId)
		{
			if (IsLimitedBox(boxId))
			{
				int num = GetLimitNumber(boxId);
				if (HasLastOne(boxId))
				{
					num++;
				}
				if (_boxLimitedDic.ContainsKey(boxId))
				{
					return _boxLimitedDic[boxId] >= num;
				}
			}
			return false;
		}

		public bool HasLastOne(int boxId)
		{
			return RTDesignUtil.GachaBoxForm.GetRow(boxId).LastOne > 0;
		}

		public bool IsFastGacha(int boxId)
		{
			return RTDesignUtil.GachaBoxForm.GetRow(boxId).FastGacha == 1;
		}

		public bool IsBoxPregachaed(int boxId)
		{
			int pregachaVersion = RTDesignUtil.GachaBoxForm.GetRow(boxId).PregachaVersion;
			if (pregachaVersion == 0)
			{
				return false;
			}
			int value = 0;
			if (!_pregachaVersionDic.TryGetValue(boxId, out value))
			{
				return false;
			}
			return pregachaVersion == value;
		}

		public float GetBoxRarityProbability(int boxId, int rarity)
		{
			List<float> rarityRatio = RTDesignUtil.GachaBoxForm.GetRow(boxId).RarityRatio;
			return rarityRatio[rarity];
		}

		public float GetBoxRoleProbability(int boxId, int roleId)
		{
			Dictionary<int, GachaData> groupRarityGachaData = GetGroupRarityGachaData(boxId);
			if (groupRarityGachaData == null)
			{
				return 0f;
			}
			using (Dictionary<int, GachaData>.Enumerator enumerator = groupRarityGachaData.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value.Roles.ContainsKey(roleId))
					{
						return (float)enumerator.Current.Value.RolesRatio[roleId] / (float)enumerator.Current.Value.TotalRatio;
					}
				}
			}
			return 0f;
		}

		public int GetRoleRarity(int boxId, int roleId)
		{
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(boxId);
			if (!row.IsAvailable())
			{
				return 0;
			}
			int gachaGroupId = row.GachaGroupId;
			Dictionary<int, Dictionary<int, int>> gachaGroupRarityRole = RTDesignUtil.GachaForm.GachaGroupRarityRole;
			if (!gachaGroupRarityRole.ContainsKey(gachaGroupId))
			{
				return 0;
			}
			if (!gachaGroupRarityRole[gachaGroupId].ContainsKey(roleId))
			{
				return 0;
			}
			return gachaGroupRarityRole[gachaGroupId][roleId];
		}

		public bool CanDailyGacha(int boxId, GachaMethodType methodType)
		{
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(boxId);
			if (row.DailyGachaMethod == 0)
			{
				return false;
			}
			R_DesignGachaMethodRow row2 = RTDesignUtil.GachaMethodForm.GetRow(row.DailyGachaMethod);
			if (methodType == GachaMethodType.A && row2.NumberA == 0)
			{
				return false;
			}
			if (methodType == GachaMethodType.B && row2.NumberB == 0)
			{
				return false;
			}
			if (!_dailyGachaed.ContainsKey(boxId))
			{
				return true;
			}
			return false;
		}

		public bool HasSpTicketType(int boxId)
		{
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(boxId);
			if (row.SpTicketMap == null)
			{
				return false;
			}
			return row.SpTicketMap.Count > 0;
		}

		public int GetHighSpTicket(int boxId)
		{
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(boxId);
			if (row.SpTicketMap == null)
			{
				return 0;
			}
			for (int num = 3; num >= 1; num--)
			{
				if (row.SpTicketMap.ContainsKey(num))
				{
					return row.SpTicketMap[num];
				}
			}
			return 0;
		}

		public int GetLowSpTicket(int boxId)
		{
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(boxId);
			if (row.SpTicketMap == null)
			{
				return 0;
			}
			for (int i = 1; i <= 3; i++)
			{
				if (row.SpTicketMap.ContainsKey(i))
				{
					return row.SpTicketMap[i];
				}
			}
			return 0;
		}

		public SpTicketType GetHighSpTicketKey(int boxId)
		{
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(boxId);
			if (row.SpTicketMap == null)
			{
				return SpTicketType.none;
			}
			for (int num = 3; num >= 1; num--)
			{
				if (row.SpTicketMap.ContainsKey(num))
				{
					return (SpTicketType)num;
				}
			}
			return SpTicketType.none;
		}

		public SpTicketType GetLowSpTicketKey(int boxId)
		{
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(boxId);
			if (row.SpTicketMap == null)
			{
				return SpTicketType.none;
			}
			for (int i = 1; i <= 3; i++)
			{
				if (row.SpTicketMap.ContainsKey(i))
				{
					return (SpTicketType)i;
				}
			}
			return SpTicketType.none;
		}

		public GachaRpcReq SendGachaReq(int boxId, GachaMethodType methodType, bool autoBuy, SpTicketType spTicketType, bool retryPregacha, int number = 1)
		{
			if (EpochTime.Current - _lastSendGachaReqTimestamp <= 3.0)
			{
				BR.GCorePanelMgr.GetPanel<PanelGacha>().UnLockButton();
				return null;
			}
			_lastSendGachaReqTimestamp = EpochTime.Current;
			List<uint> list = new List<uint>();
			list.Add((uint)boxId);
			list.Add((uint)methodType);
			list.Add((uint)number);
			list.Add((uint)spTicketType);
			if (autoBuy)
			{
				list.Add(1u);
			}
			else
			{
				list.Add(0u);
			}
			if (retryPregacha)
			{
				list.Add(1u);
			}
			else
			{
				list.Add(0u);
			}
			_gachaBoxId = boxId;
			LastGachaBoxId = boxId;
			LastGachaMethodType = methodType;
			LastAutoBuy = autoBuy;
			LastSpTicketType = spTicketType;
			GachaRpcReq gachaRpcReq = SendServerReq(GachaRpcCmd.GachaReq, list, null);
			_rpcReq[GachaRpcCmd.GachaRply] = gachaRpcReq;
			return gachaRpcReq;
		}

		public GachaRpcReq SendGachaHistoryReq()
		{
			GachaRpcReq gachaRpcReq = SendServerReq(GachaRpcCmd.GachaHistoryReq, null, null);
			_rpcReq[GachaRpcCmd.GachaHistoryRply] = gachaRpcReq;
			return gachaRpcReq;
		}

		public GachaRpcReq SendGetValidBoxIDsReq(bool iap = false)
		{
			if (iap)
			{
				_iapGetValidBoxID = true;
			}
			GachaRpcReq gachaRpcReq = SendServerReq(GachaRpcCmd.GetValidBoxIdsReq, null, null);
			_rpcReq[GachaRpcCmd.GetValidBoxIdsRply] = gachaRpcReq;
			return gachaRpcReq;
		}

		public GachaRpcReq SendLastOneReq(int boxId)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)boxId);
			_gachaBoxId = boxId;
			GachaRpcReq gachaRpcReq = SendServerReq(GachaRpcCmd.GetLastOneReq, list, null);
			_rpcReq[GachaRpcCmd.GetLastOneRply] = gachaRpcReq;
			return gachaRpcReq;
		}

		public GachaRpcReq SendResetBoxReq(int boxId)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)boxId);
			GachaRpcReq gachaRpcReq = SendServerReq(GachaRpcCmd.ResetGachaBoxReq, list, null);
			_rpcReq[GachaRpcCmd.ResetGachaBox] = gachaRpcReq;
			return gachaRpcReq;
		}

		public GachaRpcReq SendGachaDataReq()
		{
			GachaRpcReq gachaRpcReq = SendServerReq(GachaRpcCmd.GachaDataReq, null, null);
			_rpcReq[GachaRpcCmd.GachaDataRply] = gachaRpcReq;
			return gachaRpcReq;
		}

		public GachaRpcReq SendFetchPregachaReq(int boxId)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)boxId);
			GachaRpcReq gachaRpcReq = SendServerReq(GachaRpcCmd.FetchPregachaReq, list, null);
			_rpcReq[GachaRpcCmd.FetchPregachaReq] = gachaRpcReq;
			return gachaRpcReq;
		}

		public GachaRpcReq SendPayPregachaReq(int boxId)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)boxId);
			GachaRpcReq gachaRpcReq = SendServerReq(GachaRpcCmd.PayPregachaReq, list, null);
			_rpcReq[GachaRpcCmd.PayPregachaReq] = gachaRpcReq;
			return gachaRpcReq;
		}

		public void GetTimesRecordList()
		{
			List<uint> p = new List<uint>();
			List<string> p2 = new List<string>();
			ServerRpc.PlayerGachaServerCmd(25u, p, p2);
		}

		public GachaRpcReq SendServerReq(GachaRpcCmd cmd, List<uint> intArgs, List<string> strArgs)
		{
			return BR.GAsyncOpMgr.CreateManagedAsyncOpAndExecute<GachaRpcReq>(0f, new object[3] { cmd, intArgs, strArgs });
		}

		public void OnClientCmdReceived(GachaRpcCmd cmd, List<uint> intargs, List<string> strargs)
		{
			GachaErrno gachaErrno = (GachaErrno)intargs[0];
			if (gachaErrno != 0)
			{
				Log.Debug("get error({0})", gachaErrno);
				if (cmd == GachaRpcCmd.PayPregachaRply)
				{
					HandlePayPregachaCmd(cmd, intargs, strargs);
				}
				return;
			}
			switch (cmd)
			{
			case GachaRpcCmd.GachaRply:
				HandleGacha(cmd, intargs, strargs);
				break;
			case GachaRpcCmd.GachaHistoryRply:
				HandleGachaHistory(cmd, intargs, strargs);
				break;
			case GachaRpcCmd.GetValidBoxIdsRply:
				HandleValidBoxIds(cmd, intargs);
				break;
			case GachaRpcCmd.GetLastOneRply:
				HandleLastOne(cmd, intargs, strargs);
				break;
			case GachaRpcCmd.ResetGachaBox:
				HandleResetBox(cmd, intargs);
				break;
			case GachaRpcCmd.UnlockGacha:
				HandleUnlockGacha(cmd, intargs);
				break;
			case GachaRpcCmd.GachaDataRply:
				HandleGachaData(cmd, intargs, strargs);
				break;
			case GachaRpcCmd.UnlockBox:
				HandleUnlockBox(cmd, intargs);
				break;
			case GachaRpcCmd.DailyGacha:
				HandleDailyGacha(cmd, intargs);
				break;
			case GachaRpcCmd.ResetAllDailyGacha:
				HandleResetAllDailyGacha(cmd);
				break;
			case GachaRpcCmd.ProgressGachaTimes:
				HandleProgressGachaTimesCmd(cmd, intargs);
				break;
			case GachaRpcCmd.ClearProgressGachaTimes:
				HandleClearProgressGachaTimesCmd(cmd);
				break;
			case GachaRpcCmd.GmGachaRply:
				HandleGmGachaCmd(cmd, intargs, strargs);
				break;
			case GachaRpcCmd.FetchPregachaRply:
				HandleFetchPregachaCmd(cmd, intargs, strargs);
				break;
			case GachaRpcCmd.FetchPregachaComplete:
				HandleFetchPregachaCompleteCmd(cmd, intargs, strargs);
				break;
			case GachaRpcCmd.PayPregachaRply:
				HandlePayPregachaCmd(cmd, intargs, strargs);
				break;
			case GachaRpcCmd.GetTimesRecordListRply:
				HandleGetTimesRecordListRplyCmd(cmd, intargs, strargs);
				break;
			case GachaRpcCmd.Error:
				HandleError(cmd, intargs, strargs);
				break;
			default:
				Log.Warn("Unknown RPC cmd '{0}' received", cmd);
				break;
			}
		}

		private void RpcReqDone(GachaRpcCmd cmd)
		{
			if (_rpcReq.ContainsKey(cmd))
			{
				GachaRpcReq gachaRpcReq = _rpcReq[cmd];
				gachaRpcReq.Done(GachaRpcReq.ToGachaException(GachaErrno.Success));
				_rpcReq.Remove(cmd);
			}
		}

		private void HandleError(GachaRpcCmd cmd, List<uint> intargs, List<string> strargs)
		{
			Event.Dispatch(255, new GachaEvent());
		}

		private void HandleGacha(GachaRpcCmd cmd, List<uint> intargs, List<string> strargs)
		{
			GachaErrno gachaErrno = (GachaErrno)intargs[1];
			if (gachaErrno != 0)
			{
				Log.Error("gacha error:" + gachaErrno);
				Event.Dispatch(1, new GachaEvent(gachaErrno, null, null, null, null));
				SceneManager gSceneMgr = BR.GSceneMgr;
				UnitSettingOption[] array = new UnitSettingOption[1];
				string[] array2 = new string[1];
				int num = (int)gachaErrno;
				array2[0] = num.ToString();
				array[0] = UnitSettingOption.TextFormatParam(array2);
				gSceneMgr.ShowConfirmMsg(200002765, null, array);
				return;
			}
			_tempGetRole.Clear();
			List<int> list = new List<int>();
			for (int i = 2; i < intargs.Count; i++)
			{
				list.Add((int)intargs[i]);
				_tempGetRole.Add((int)intargs[i]);
			}
			if (!IsProbabilityBox(_gachaBoxId))
			{
				AddHistory(list);
			}
			if (IsLimitedBox(_gachaBoxId))
			{
				AddLimitedBox(list.Count);
			}
			List<string> obj = new List<string>();
			if (!JsonSerializationUtil.DeserializeObject(strargs[0], ref obj))
			{
				Log.Error("decode role uid json error!");
				return;
			}
			GachaGift obj2 = null;
			if (strargs[1] != string.Empty)
			{
				string json = strargs[1];
				if (!JsonSerializationUtil.DeserializeObject(json, ref obj2))
				{
					Log.Error("decode role bonus json error!");
					return;
				}
			}
			GachaGift obj3 = null;
			if (strargs[2] != string.Empty)
			{
				string json2 = strargs[2];
				if (!JsonSerializationUtil.DeserializeObject(json2, ref obj3))
				{
					Log.Error("decode batch bonus json error!");
					return;
				}
			}
			RpcReqDone(cmd);
			Event.Dispatch(1, new GachaEvent(gachaErrno, list, obj, obj2, obj3));
		}

		private void AddHistory(List<int> roles)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < roles.Count; i++)
			{
				num = roles[i];
				if (!_gachaRoleHistory.ContainsKey(_gachaBoxId))
				{
					_gachaRoleHistory[_gachaBoxId] = new Dictionary<int, int>();
				}
				if (!_gachaRoleHistory[_gachaBoxId].ContainsKey(num))
				{
					_gachaRoleHistory[_gachaBoxId][num] = 0;
				}
				Dictionary<int, int> dictionary;
				Dictionary<int, int> dictionary2 = (dictionary = _gachaRoleHistory[_gachaBoxId]);
				int key;
				int key2 = (key = num);
				key = dictionary[key];
				dictionary2[key2] = key + 1;
				num2 = RTDesignUtil.RoleForm.GetRow(num).Rarity;
				if (!_gachaRoleRarityTotal.ContainsKey(_gachaBoxId))
				{
					_gachaRoleRarityTotal[_gachaBoxId] = new Dictionary<int, int>();
				}
				if (!_gachaRoleRarityTotal[_gachaBoxId].ContainsKey(num2))
				{
					_gachaRoleRarityTotal[_gachaBoxId][num2] = 0;
				}
				Dictionary<int, int> dictionary3;
				Dictionary<int, int> dictionary4 = (dictionary3 = _gachaRoleRarityTotal[_gachaBoxId]);
				int key3 = (key = num2);
				key = dictionary3[key];
				dictionary4[key3] = key + 1;
			}
			if (!DEBUG_FLAG)
			{
				return;
			}
			using (Dictionary<int, Dictionary<int, int>>.Enumerator enumerator = _gachaRoleHistory.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string text = "============ roles =================\n";
					using (Dictionary<int, int>.Enumerator enumerator2 = enumerator.Current.Value.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							string text2 = text;
							text = text2 + "[" + enumerator.Current.Key + "][" + enumerator2.Current.Key + "]=" + enumerator2.Current.Value + "\n";
						}
					}
					Log.Debug(text);
				}
			}
			using (Dictionary<int, Dictionary<int, int>>.Enumerator enumerator3 = _gachaRoleRarityTotal.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					string text = "============ rarity =================\n";
					using (Dictionary<int, int>.Enumerator enumerator4 = enumerator3.Current.Value.GetEnumerator())
					{
						while (enumerator4.MoveNext())
						{
							string text2 = text;
							text = text2 + "[" + enumerator3.Current.Key + "][" + enumerator4.Current.Key + "]=" + enumerator4.Current.Value + "\n";
						}
					}
					Log.Debug(text);
				}
			}
		}

		private void AddLimitedBox(int gacha_number)
		{
			if (!_boxLimitedDic.ContainsKey(_gachaBoxId))
			{
				_boxLimitedDic[_gachaBoxId] = 0;
			}
			Dictionary<int, int> boxLimitedDic;
			Dictionary<int, int> dictionary = (boxLimitedDic = _boxLimitedDic);
			int gachaBoxId;
			int key = (gachaBoxId = _gachaBoxId);
			gachaBoxId = boxLimitedDic[gachaBoxId];
			dictionary[key] = gachaBoxId + gacha_number;
			CheckLimitedBox(_gachaBoxId);
		}

		private void CheckLimitedBox(int boxId)
		{
			if (IsLimitedBoxFull(boxId))
			{
				Event.Dispatch(5, new GachaEvent(boxId));
			}
		}

		private void AddPregachaedBox(int boxId)
		{
			int pregachaVersion = RTDesignUtil.GachaBoxForm.GetRow(boxId).PregachaVersion;
			_pregachaVersionDic[boxId] = pregachaVersion;
			UpdateBoxPregachaed(_gachaBoxId);
		}

		private void UpdateBoxPregachaed(int boxId)
		{
			if (IsBoxPregachaed(boxId))
			{
				Event.Dispatch(5, new GachaEvent(boxId));
			}
		}

		private void HandleGachaHistory(GachaRpcCmd cmd, List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[1];
			string value = strargs[0];
			_package_strarg.Append(value);
			if (num != 1)
			{
				return;
			}
			value = _package_strarg.ToString();
			_package_strarg.Remove(0, _package_strarg.Length);
			if (DEBUG_FLAG)
			{
				Log.Debug("gacha history=" + value);
			}
			_gachaRoleHistory.Clear();
			_gachaRoleRarityTotal.Clear();
			GachaBoxDic obj = null;
			if (!JsonSerializationUtil.DeserializeObject(value, ref obj))
			{
				Log.Error("decode GachaHistory json error!");
				return;
			}
			_gachaBoxDic = obj.gachaBoxDic;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			using (Dictionary<int, GachaBox>.Enumerator enumerator = _gachaBoxDic.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					num2 = enumerator.Current.Key;
					if (!_gachaRoleHistory.ContainsKey(num2))
					{
						_gachaRoleHistory[num2] = new Dictionary<int, int>();
					}
					if (!_gachaRoleRarityTotal.ContainsKey(enumerator.Current.Key))
					{
						_gachaRoleRarityTotal[num2] = new Dictionary<int, int>();
					}
					foreach (KeyValuePair<int, GachaRoleList> item in enumerator.Current.Value.gachaBox)
					{
						using (Dictionary<int, GachaRoleData>.Enumerator enumerator3 = item.Value.roleDatas.GetEnumerator())
						{
							while (enumerator3.MoveNext())
							{
								num3 = enumerator3.Current.Value.roleId;
								if (!_gachaRoleHistory[num2].ContainsKey(num3))
								{
									_gachaRoleHistory[num2][num3] = 0;
								}
								Dictionary<int, int> dictionary;
								Dictionary<int, int> dictionary2 = (dictionary = _gachaRoleHistory[num2]);
								int key;
								int key2 = (key = num3);
								key = dictionary[key];
								dictionary2[key2] = key + enumerator3.Current.Value.amount;
								num4 = RTDesignUtil.RoleForm.GetRow(num3).Rarity;
								if (!_gachaRoleRarityTotal[num2].ContainsKey(num4))
								{
									_gachaRoleRarityTotal[num2][num4] = 0;
								}
								Dictionary<int, int> dictionary3;
								Dictionary<int, int> dictionary4 = (dictionary3 = _gachaRoleRarityTotal[num2]);
								int key3 = (key = num4);
								key = dictionary3[key];
								dictionary4[key3] = key + enumerator3.Current.Value.amount;
							}
						}
					}
				}
			}
			if (DEBUG_FLAG)
			{
				using (Dictionary<int, Dictionary<int, int>>.Enumerator enumerator4 = _gachaRoleHistory.GetEnumerator())
				{
					while (enumerator4.MoveNext())
					{
						string text = "============ roles =================\n";
						using (Dictionary<int, int>.Enumerator enumerator5 = enumerator4.Current.Value.GetEnumerator())
						{
							while (enumerator5.MoveNext())
							{
								string text2 = text;
								text = text2 + "[" + enumerator4.Current.Key + "][" + enumerator5.Current.Key + "]=" + enumerator5.Current.Value + "\n";
							}
						}
						Log.Debug(text);
					}
				}
				using (Dictionary<int, Dictionary<int, int>>.Enumerator enumerator6 = _gachaRoleRarityTotal.GetEnumerator())
				{
					while (enumerator6.MoveNext())
					{
						string text = "============ rarity =================\n";
						using (Dictionary<int, int>.Enumerator enumerator7 = enumerator6.Current.Value.GetEnumerator())
						{
							while (enumerator7.MoveNext())
							{
								string text2 = text;
								text = text2 + "[" + enumerator6.Current.Key + "][" + enumerator7.Current.Key + "]=" + enumerator7.Current.Value + "\n";
							}
						}
						Log.Debug(text);
					}
				}
			}
			RpcReqDone(cmd);
		}

		private void HandleValidBoxIds(GachaRpcCmd cmd, List<uint> intargs)
		{
			List<int> list = new List<int>();
			List<ValidGachaIdData> list2 = new List<ValidGachaIdData>();
			for (int i = 1; i < intargs.Count; i++)
			{
				ValidGachaIdData item = new ValidGachaIdData((int)intargs[i]);
				list2.Add(item);
			}
			list2.Sort(SortComparison);
			for (int j = 0; j < list2.Count; j++)
			{
				list.Add(list2[j].Id);
			}
			RpcReqDone(cmd);
			if (_iapGetValidBoxID)
			{
				IAPSetValidGachaBoxsID(list);
				_iapGetValidBoxID = false;
				if (!RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerMall"))
				{
					BR.GSceneMgr.ShowConfirmMsg(250, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				}
				else
				{
					PanelUtil.LaunchPanel("panel_iapmenu", PanelAnchor.Center, CbPanelIapMenuLoaded, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
				}
			}
			else
			{
				Event.Dispatch(2, new GachaEvent(list));
			}
		}

		private void CbPanelIapMenuLoaded(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			if (resException == null)
			{
				BR.GCorePanelMgr.GetPanel<PanelIAPMenu>().OpenPanel(_iapSortBoxs[2]);
			}
		}

		private static int SortComparison(ValidGachaIdData x, ValidGachaIdData y)
		{
			int result = 1;
			if (x.Order < y.Order)
			{
				result = -1;
			}
			else if (x.Order == y.Order && x.Id < y.Id)
			{
				result = -1;
			}
			return result;
		}

		private void HandleLastOne(GachaRpcCmd cmd, List<uint> intargs, List<string> strargs)
		{
			GachaErrno gachaErrno = (GachaErrno)intargs[1];
			if (gachaErrno != 0)
			{
				Log.Error("gacha last one error:" + gachaErrno);
				Event.Dispatch(3, new GachaEvent(gachaErrno, null, null, null, null));
				return;
			}
			List<int> list = new List<int>();
			list.Add((int)intargs[2]);
			if (IsLimitedBox(_gachaBoxId))
			{
				AddLimitedBox(1);
			}
			RpcReqDone(cmd);
			Event.Dispatch(3, new GachaEvent(gachaErrno, list, strargs, null, null));
		}

		private void HandleResetBox(GachaRpcCmd cmd, List<uint> intargs)
		{
			GachaErrno gachaErrno = (GachaErrno)intargs[1];
			if (gachaErrno != 0)
			{
				Log.Error("reset box error:" + gachaErrno);
				Event.Dispatch(4, new GachaEvent(gachaErrno));
				return;
			}
			int num = (int)intargs[2];
			ResetGachaHistory(num);
			RpcReqDone(cmd);
			Event.Dispatch(4, new GachaEvent(gachaErrno, num));
		}

		private void HandleUnlockGacha(GachaRpcCmd cmd, List<uint> intargs)
		{
			int key = (int)intargs[1];
			_unlockDic[key] = true;
		}

		private void HandleUnlockBox(GachaRpcCmd cmd, List<uint> intargs)
		{
			int key = (int)intargs[1];
			_unlockBoxDic[key] = true;
		}

		private void HandleGachaData(GachaRpcCmd cmd, List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[1];
			string value = strargs[0];
			_package_strarg.Append(value);
			if (num != 1)
			{
				return;
			}
			value = _package_strarg.ToString();
			_package_strarg.Remove(0, _package_strarg.Length);
			GachaDatas obj = null;
			if (!JsonSerializationUtil.DeserializeObject(value, ref obj))
			{
				Log.Error("decode GachaDatas json error!");
				return;
			}
			for (int i = 0; i < obj.unlock.Count; i++)
			{
				_unlockDic[obj.unlock[i]] = true;
			}
			for (int j = 0; j < obj.ever.Count; j++)
			{
				_everGetDic[obj.ever[j]] = true;
			}
			for (int k = 0; k < obj.unlockBox.Count; k++)
			{
				_unlockBoxDic[obj.unlockBox[k]] = true;
			}
			for (int l = 0; l < obj.dailyGacha.Count; l++)
			{
				_dailyGachaed[obj.dailyGacha[l]] = true;
			}
			_boxLimitedDic = obj.boxLimitedDic;
			_progressTimesDic = obj.progressTimesDic;
			if (DEBUG_FLAG)
			{
				Log.Debug("gacha data:" + value);
				using (Dictionary<int, bool>.Enumerator enumerator = _unlockDic.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Log.Debug("unlock:" + enumerator.Current.Key + "," + enumerator.Current.Value);
					}
				}
				using (Dictionary<int, bool>.Enumerator enumerator2 = _everGetDic.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Log.Debug("ever:" + enumerator2.Current.Key + "," + enumerator2.Current.Value);
					}
				}
				using (Dictionary<int, int>.Enumerator enumerator3 = _boxLimitedDic.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						Log.Debug("boxLimited:" + enumerator3.Current.Key + "," + enumerator3.Current.Value);
					}
				}
				using (Dictionary<int, bool>.Enumerator enumerator4 = _unlockBoxDic.GetEnumerator())
				{
					while (enumerator4.MoveNext())
					{
						Log.Debug("unlockBox:" + enumerator4.Current.Key + "," + enumerator4.Current.Value);
					}
				}
				using (Dictionary<int, bool>.Enumerator enumerator5 = _dailyGachaed.GetEnumerator())
				{
					while (enumerator5.MoveNext())
					{
						Log.Debug("dailyGachaed:" + enumerator5.Current.Key + "," + enumerator5.Current.Value);
					}
				}
			}
			RpcReqDone(cmd);
		}

		private void HandleDailyGacha(GachaRpcCmd cmd, List<uint> intargs)
		{
			int key = (int)intargs[1];
			_dailyGachaed[key] = true;
		}

		private void HandleResetAllDailyGacha(GachaRpcCmd cmd)
		{
			_dailyGachaed.Clear();
		}

		private void HandleProgressGachaTimesCmd(GachaRpcCmd cmd, List<uint> intargs)
		{
			int key = (int)intargs[1];
			int value = (int)intargs[2];
			_progressTimesDic[key] = value;
		}

		private void HandleClearProgressGachaTimesCmd(GachaRpcCmd cmd)
		{
			_progressTimesDic.Clear();
			Event.Dispatch(6, new GachaEvent());
		}

		private void ResetGachaHistory(int boxId)
		{
			if (_gachaRoleHistory.ContainsKey(boxId))
			{
				_gachaRoleHistory[boxId].Clear();
			}
			if (_gachaRoleRarityTotal.ContainsKey(boxId))
			{
				_gachaRoleRarityTotal[boxId].Clear();
			}
		}

		private string ConvertJsonTable(string str)
		{
			if (!string.IsNullOrEmpty(str) && str == "[]")
			{
				str = "{}";
			}
			return str;
		}

		private void HandleGmGachaCmd(GachaRpcCmd cmd, List<uint> intargs, List<string> strArgs)
		{
			string json = strArgs[0];
			GmGachaData obj = null;
			if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				Log.Error("decode GmGachaData json error!");
				return;
			}
			int num = 0;
			string empty = string.Empty;
			string text = string.Empty;
			List<GmGachaRole> list = new List<GmGachaRole>();
			using (Dictionary<int, GmGachaRolesData>.Enumerator enumerator = obj.gmGachData.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					using (Dictionary<int, string>.Enumerator enumerator2 = enumerator.Current.Value.role.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							num = enumerator2.Current.Key;
							empty = RTDesignUtil.RoleForm.GetRow(num).Name;
							GmGachaRole gmGachaRole = new GmGachaRole();
							gmGachaRole.rarity = enumerator.Current.Key;
							gmGachaRole.id = num;
							gmGachaRole.str = $"[{num,-5}]\t = \t{enumerator2.Current.Value}\t({empty})";
							list.Add(gmGachaRole);
						}
					}
				}
			}
			list.Sort(GmGachaSortComparison);
			for (int i = 0; i < list.Count; i++)
			{
				GmGachaRole gmGachaRole2 = list[i];
				text = $"{text}\n{gmGachaRole2.str}";
			}
			Log.Info("roles:\n{0}", text);
			Log.Info("rarity:\n{0}", strArgs[1]);
			Log.Info("giftbox:\n{0}", strArgs[2]);
		}

		private int GmGachaSortComparison(GmGachaRole x, GmGachaRole y)
		{
			int result = 1;
			if (x.rarity < y.rarity)
			{
				result = -1;
			}
			else if (x.rarity == y.rarity && x.id < y.id)
			{
				result = -1;
			}
			return result;
		}

		private void HandleFetchPregachaCmd(GachaRpcCmd cmd, List<uint> intargs, List<string> strArgs)
		{
			GachaErrno gachaErrno = (GachaErrno)intargs[1];
			if (gachaErrno != 0)
			{
				Log.Error("fetch pregacha error:" + gachaErrno);
				SceneManager gSceneMgr = BR.GSceneMgr;
				UnitSettingOption[] array = new UnitSettingOption[1];
				string[] array2 = new string[1];
				int num = (int)gachaErrno;
				array2[0] = num.ToString();
				array[0] = UnitSettingOption.TextFormatParam(array2);
				gSceneMgr.ShowConfirmMsg(200002765, null, array);
			}
			else if (PayPregachaType == PayPregachaType.Cash)
			{
				Log.Debug("fetch pregacha success:" + _mallID);
				_mallID = (int)intargs[2];
				GoodsData goodsData = SingletonBase<PlayerMall>.Instance.MallData.GetGoodsData(_mallID);
				SingletonBase<PlayerMall>.Instance.RequestBuy(goodsData.Id, goodsData.BuyTimes, goodsData.Price, goodsData.CurrencyType);
				_mallID = 0;
			}
		}

		private void HandleFetchPregachaCompleteCmd(GachaRpcCmd cmd, List<uint> intargs, List<string> strArgs)
		{
			GachaErrno gachaErrno = (GachaErrno)intargs[1];
			Event.Dispatch(7, new GachaEvent(gachaErrno, null, null, null, null));
			if (gachaErrno != 0)
			{
				Log.Error("fetch pregacha complete error:" + gachaErrno);
				SceneManager gSceneMgr = BR.GSceneMgr;
				UnitSettingOption[] array = new UnitSettingOption[1];
				string[] array2 = new string[1];
				int num = (int)gachaErrno;
				array2[0] = num.ToString();
				array[0] = UnitSettingOption.TextFormatParam(array2);
				gSceneMgr.ShowConfirmMsg(200002765, null, array);
			}
			else
			{
				AddPregachaedBox(_gachaBoxId);
			}
		}

		private void HandlePayPregachaCmd(GachaRpcCmd cmd, List<uint> intargs, List<string> strArgs)
		{
			GachaErrno gachaErrno = (GachaErrno)intargs[0];
			_mallID = (int)intargs[1];
			switch (gachaErrno)
			{
			case GachaErrno.NotEnoughMoney:
				if (PayPregachaType == PayPregachaType.Token && gachaErrno == GachaErrno.NotEnoughMoney)
				{
					BR.GSceneMgr.ShowConfirmCacelMsg(200002772, PayPregachaToken, DoNothing, UnitSettingOption.ParamInt(_mallID));
				}
				break;
			default:
			{
				Log.Error("fetch pregacha complete error:" + gachaErrno);
				SceneManager gSceneMgr = BR.GSceneMgr;
				UnitSettingOption[] array = new UnitSettingOption[1];
				string[] array2 = new string[1];
				int num = (int)gachaErrno;
				array2[0] = num.ToString();
				array[0] = UnitSettingOption.TextFormatParam(array2);
				gSceneMgr.ShowConfirmMsg(200002765, null, array);
				break;
			}
			case GachaErrno.Success:
				if (gachaErrno == GachaErrno.Success)
				{
					Event.Dispatch(7, new GachaEvent(gachaErrno, null, null, null, null));
					AddPregachaedBox(_gachaBoxId);
				}
				break;
			}
		}

		private void HandleGetTimesRecordListRplyCmd(GachaRpcCmd cmd, List<uint> intargs, List<string> strArgs)
		{
			string json = strArgs[0];
			TimesRecord obj = null;
			if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				Log.Error("decode GmGachaData json error!");
				return;
			}
			if (intargs[1] == 1)
			{
				_timesRecord.timesRecordList.Clear();
				_timesRecord.timesRecordList = obj.timesRecordList;
			}
			else
			{
				using (Dictionary<int, TimesRecordData>.Enumerator enumerator = obj.timesRecordList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						int key = enumerator.Current.Key;
						TimesRecordData value = enumerator.Current.Value;
						_timesRecord.timesRecordList[key] = value;
					}
				}
			}
			using (Dictionary<int, TimesRecordData>.Enumerator enumerator2 = _timesRecord.timesRecordList.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					int key2 = enumerator2.Current.Key;
					TimesRecordData value2 = enumerator2.Current.Value;
				}
			}
		}

		public int GetGachaNowTimes(int boxID)
		{
			int result = 0;
			if (_timesRecord.timesRecordList.ContainsKey(boxID))
			{
				TimesRecordData timesRecordData = _timesRecord.timesRecordList[boxID];
				result = timesRecordData.times;
			}
			return result;
		}

		public bool CheckDailyLimited(int boxID, int times)
		{
			int gachaNowTimes = GetGachaNowTimes(boxID);
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(boxID);
			if (!row.IsAvailable())
			{
				Log.Error($"Design is null, boxID = {boxID}");
				return true;
			}
			if (row.DailyLimited == 0)
			{
				return false;
			}
			if (gachaNowTimes + times > row.DailyLimited)
			{
				return true;
			}
			return false;
		}

		private void PayPregachaToken(UnitSettingOption[] settingOption)
		{
			ParamUnitSettingOption<int> paramUnitSettingOption = UnitSettingOption.FindOption(settingOption, "int_param") as ParamUnitSettingOption<int>;
			int mallID = paramUnitSettingOption.paramLists[0];
			PanelGacha panel = BR.GCorePanelMgr.GetPanel<PanelGacha>();
			panel.UnLockButton();
			panel.ExitGacha(AutoPayGoods, mallID);
			PanelMall.SetAfterCloseLaunch("panel_gacha");
		}

		private void AutoPayGoods()
		{
			if (_mallID != 0)
			{
				GoodsData goodsData = SingletonBase<PlayerMall>.Instance.MallData.GetGoodsData(_mallID);
				SingletonBase<PlayerMall>.Instance.RequestBuy(goodsData.Id, goodsData.BuyTimes, goodsData.Price, goodsData.CurrencyType);
				_mallID = 0;
			}
		}

		private void DoNothing()
		{
		}

		private void DoNothing(UnitSettingOption[] settingOption)
		{
		}
	}
}
