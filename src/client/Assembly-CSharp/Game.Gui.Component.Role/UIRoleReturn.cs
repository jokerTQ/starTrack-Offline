using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Design;
using Game.Gui.Component.BracerGuild;
using Game.Gui.Component.RewardReport;
using Game.Gui.Component.Role.Rule;
using Game.Player.Backpack;
using Game.Player.Common;
using Game.Player.Currency;
using Game.Player.Orbment;
using Game.Player.Role;
using Game.Player.Session;
using TitanStack;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleReturn : MonoBehaviour
	{
		public struct RewardItem
		{
			public RewardReportItemType RType;

			public int ID;

			public int Amount;

			public RewardItem(RewardReportItemType type, int id, int amount)
			{
				RType = type;
				ID = id;
				Amount = amount;
			}
		}

		private const int FAKE_FIVE_STAR = 0;

		private const int REAL_FIVE_STAR = 1;

		private readonly Dictionary<ElementType, int> WeaponElementGiftDict = new Dictionary<ElementType, int>
		{
			{
				ElementType.Earth,
				100010200
			},
			{
				ElementType.Water,
				100010300
			},
			{
				ElementType.Fire,
				100010400
			},
			{
				ElementType.Wind,
				100010500
			},
			{
				ElementType.Time,
				100010600
			},
			{
				ElementType.Space,
				100010700
			},
			{
				ElementType.Mirage,
				100010800
			}
		};

		private readonly Dictionary<ElementType, int> ArmorElementGiftDict = new Dictionary<ElementType, int>
		{
			{
				ElementType.Earth,
				100010900
			},
			{
				ElementType.Water,
				100011000
			},
			{
				ElementType.Fire,
				100011100
			},
			{
				ElementType.Wind,
				100011200
			},
			{
				ElementType.Time,
				100011300
			},
			{
				ElementType.Space,
				100011400
			},
			{
				ElementType.Mirage,
				100011500
			}
		};

		[HideInInspector]
		public UIRoleMenu uiRoleMenu;

		[Header("UI")]
		[SerializeField]
		private UIRoleReturnCharInfo _charInfo;

		[SerializeField]
		private UITrainingFx _trainingFx;

		[SerializeField]
		private TweenAlpha _onSelect;

		[SerializeField]
		private UIPlayTween _ptButtonConfirm;

		[SerializeField]
		private UILabel _lbMira;

		[SerializeField]
		private UIButton _btnConfirm;

		[SerializeField]
		private UIButton _btnCheckReward;

		[SerializeField]
		private UIButton _btnCloseReward;

		[SerializeField]
		private UIRoleReturnReward _returnReward;

		private UIRoleReturnStep _step;

		private RoleReturnRule _rule = new RoleReturnRule();

		private List<RewardItem> _returnRewards = new List<RewardItem>();

		private void Awake()
		{
			_btnConfirm.gameObject.GetOrAddComponent<UIEventListener>().onClick = ConfirmButtonOnClick;
			_btnCheckReward.gameObject.GetOrAddComponent<UIEventListener>().onClick = CheckRewardOnClick;
			_btnCloseReward.gameObject.GetOrAddComponent<UIEventListener>().onClick = CloseRewardOnClick;
		}

		private void Start()
		{
			_charInfo.SetRoleOnClickAction(OnCharInfoClick);
		}

		private void OnEnable()
		{
			ResetUI();
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(11, SetLockedReceived);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(36, ReturnRoleReceived);
			SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(2, EventUpdateReturnRoleResult);
			SingletonBase<PlayerSession>.Instance.Event.AddNotExistListener(2, OnSessionLoggedInEvent);
			uiRoleMenu.RoleSlotHandler.AddEventListener(EventType.Press, (UIRoleSlot.BoolDelegate)UIRoleSlotOnPress);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(11, SetLockedReceived);
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(36, ReturnRoleReceived);
				SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(2, EventUpdateReturnRoleResult);
				SingletonBase<PlayerSession>.Instance.Event.RemoveExistListener(2, OnSessionLoggedInEvent);
				uiRoleMenu.RoleSlotHandler.RemoveEventListener(EventType.Press, (UIRoleSlot.BoolDelegate)UIRoleSlotOnPress);
			}
		}

		public void SetBaseRole(RoleData role)
		{
			if (_step != UIRoleReturnStep.ReadyRole)
			{
				_charInfo.SetRole(role);
				_charInfo.SetUISelecting(selecting: false);
				_returnRewards = GetReturnRoleRewards(role);
				SetUISelecting(selecting: false);
				SetCostBC(0, Color.white);
				ActiveConfirmButton(active: false);
				SetUISelecting(selecting: true);
				_rule.SelectingBase = false;
				UpdateReturnRoleResult(refresh: true);
				_step = UIRoleReturnStep.ReadyRole;
			}
		}

		private void UIRoleSlotOnPress(UIRoleSlot uiRoleSlot, bool pressed)
		{
			if (pressed)
			{
				return;
			}
			if (uiRoleMenu.LockStatus)
			{
				uiRoleMenu.ChangeRoleLockStatus(uiRoleSlot);
				return;
			}
			RoleData role = uiRoleSlot.UIRole.Role;
			if (_step == UIRoleReturnStep.NoRole)
			{
				RoleReturnRule.OperationStatus baseOperationStatus = _rule.GetBaseOperationStatus(role);
				if (CheckStatusAndShowMessage(baseOperationStatus))
				{
					SetBaseRole(role);
				}
			}
			else if (_step == UIRoleReturnStep.ReadyRole)
			{
				RoleReturnRule.OperationStatus baseOperationStatus2 = _rule.GetBaseOperationStatus(role);
				if (baseOperationStatus2 == RoleReturnRule.OperationStatus.IsBaseRole)
				{
					OnCharInfoClick();
				}
			}
			else
			{
				Log.Warn("Unexpected step {0}", _step);
			}
		}

		private List<int> GetRoleCraftData(RoleData role)
		{
			if (role == null)
			{
				return new List<int>();
			}
			Craft craft = SingletonBase<PlayerRole>.Instance.GetCraft(role.CraftGroup);
			if (craft == null)
			{
				return new List<int>();
			}
			return craft.GetPureCraft();
		}

		private void CheckRolesAreLegal()
		{
			RoleData role = _charInfo.Role;
			RoleReturnResult roleReturnResult = SingletonBase<PlayerRole>.Instance.CalcReturnRoleResult(role);
			_charInfo.UpdateReturnRoleResult(roleReturnResult);
			int num = roleReturnResult?.costBC ?? 0;
			if (roleReturnResult == null)
			{
				ActiveConfirmButton(active: false);
			}
			else if (role.Rarity < 5)
			{
				BR.GSceneMgr.ShowConfirmMsg(200003259, null);
			}
			else if (num > (int)SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash))
			{
				BR.GSceneMgr.ShowConfirmMsg(1017, null);
			}
			else if (_rule.BaseRole != null && _rule.BaseRole.Role != null && SingletonBase<PlayerRole>.Instance.HasRole(_rule.BaseRole.Role.uid))
			{
				CheckBackpack();
			}
		}

		private void CheckBackpack()
		{
			RoleData role = _charInfo.Role;
			if ((role.HasAnyQuartz() || role.HasEquipmentItem()) && SingletonBase<PlayerBackpack>.Instance.IsBackpackFull(2))
			{
				BR.GSceneMgr.ShowConfirmMsg(7624, (Action<UnitSettingOption[]>)ReturnCancel, (UnitSettingOption[])null);
			}
			else
			{
				CheckHasAvatar(null);
			}
		}

		private void CheckHasAvatar(UnitSettingOption[] settingOption)
		{
			RoleData role = _charInfo.Role;
			List<string> list = new List<string>();
			if (role.AvatarId != 0)
			{
				list.Add(role.Name);
			}
			if (list.Count > 0)
			{
				string text = list[0];
				string text2 = ((list.Count <= 1) ? string.Empty : string.Format(CommonUtil.GetText(7623), list.Count - 1));
				BR.GSceneMgr.ShowConfirmCacelMsg(2001341, ShowReturnReward, ReturnCancel, UnitSettingOption.TextFormatParam(text, text2));
			}
			else
			{
				ShowReturnReward(null);
			}
		}

		private void ReturnCancel(UnitSettingOption[] settingOption)
		{
		}

		private void OpenLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("RoleReturn");
		}

		private void CloseLoadingMinor()
		{
			BR.GPanelMgr.UnRegPureNeedShow("RoleReturn");
		}

		private bool CheckStatusAndShowMessage(RoleReturnRule.OperationStatus status)
		{
			switch (status)
			{
			case RoleReturnRule.OperationStatus.Locked:
				BR.GSceneMgr.ShowConfirmMsg(1222, null);
				break;
			case RoleReturnRule.OperationStatus.InTeam:
				BR.GSceneMgr.ShowConfirmMsg(1221, null);
				break;
			case RoleReturnRule.OperationStatus.InExpedition:
				BR.GSceneMgr.ShowConfirmMsg(1223, null);
				break;
			case RoleReturnRule.OperationStatus.InProduction:
			case RoleReturnRule.OperationStatus.InCabin:
				BR.GSceneMgr.ShowConfirmMsg(1225, null);
				break;
			case RoleReturnRule.OperationStatus.NonRegular:
				BR.GSceneMgr.ShowConfirmMsg(1231, null);
				break;
			case RoleReturnRule.OperationStatus.IsKizunaMember:
			case RoleReturnRule.OperationStatus.HasKizunaMember:
				BR.GSceneMgr.ShowConfirmMsg(1224, null);
				break;
			case RoleReturnRule.OperationStatus.IsLegend:
				BR.GSceneMgr.ShowConfirmMsg(100020038, null);
				break;
			}
			return status == RoleReturnRule.OperationStatus.Pass;
		}

		private void ResetUI()
		{
			_step = UIRoleReturnStep.NoRole;
			_charInfo.Reset();
			_charInfo.SetUISelecting(selecting: true);
			SetUISelecting(selecting: false);
			SetCostBC(0, Color.white);
			ActiveConfirmButton(active: false);
			_returnRewards.Clear();
			_rule.Reset();
			uiRoleMenu.RoleSlotHandler.isSlotDraggable = false;
			uiRoleMenu.SetFilterChecker(isShowAllRole: true);
			uiRoleMenu.RefreshMenu(_rule);
		}

		private void UpdateReturnRoleResult(bool refresh = false)
		{
			RoleData role = _charInfo.Role;
			if (role != null)
			{
				RoleReturnResult roleReturnResult = SingletonBase<PlayerRole>.Instance.CalcReturnRoleResult(role);
				_charInfo.UpdateReturnRoleResult(roleReturnResult);
				int num = roleReturnResult?.costBC ?? 0;
				Color color = ((num > (int)SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash) || 1 == 0) ? Color.red : Color.white);
				SetCostBC(num, color);
				bool flag = roleReturnResult != null && _returnRewards.Count > 0;
				ActiveConfirmButton(flag);
				UIRoleData uIRoleData = uiRoleMenu.GetUIRoleData(_charInfo.Role.uid);
				_rule.BaseRole = uIRoleData;
				uiRoleMenu.RefreshMenu(_rule, null, refresh);
				_rule.NextRole = ((roleReturnResult == null || roleReturnResult.role == null) ? null : roleReturnResult.role);
			}
		}

		private Dictionary<RewardReportItemType, Dictionary<int, int>> GetReturnRoleGiftIDs(RoleData role)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
			ReturnLevelReward(role, dictionary, dictionary2);
			ReturnEquipReward(role, dictionary, dictionary2);
			ReturnCraftReward(role, dictionary, dictionary2);
			ReturnOrbmentReward(role, dictionary, dictionary2);
			ReturnAttrBonusReward(role, dictionary, dictionary2);
			Dictionary<RewardReportItemType, Dictionary<int, int>> dictionary3 = new Dictionary<RewardReportItemType, Dictionary<int, int>>();
			RewardReportItemType type;
			using (Dictionary<int, int>.Enumerator enumerator = dictionary.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					List<RRewardReport> giftBoxReward = RewardUtil.GetGiftBoxReward(enumerator.Current.Key);
					int value = enumerator.Current.Value;
					for (int i = 0; i < giftBoxReward.Count; i++)
					{
						RRewardReport rRewardReport = giftBoxReward[i];
						type = rRewardReport.Type;
						int iD = rRewardReport.ID;
						if (!dictionary3.ContainsKey(type))
						{
							dictionary3[type] = new Dictionary<int, int>();
						}
						dictionary3[type][iD] = GetDictCount(dictionary3[type], iD) + rRewardReport.Amount * value;
					}
				}
			}
			type = RewardReportItemType.Role;
			if (!dictionary3.ContainsKey(type))
			{
				dictionary3[type] = new Dictionary<int, int>();
			}
			using (Dictionary<int, int>.Enumerator enumerator2 = dictionary2.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					int key = enumerator2.Current.Key;
					int value = enumerator2.Current.Value;
					dictionary3[type][key] = GetDictCount(dictionary3[type], key) + value;
				}
				return dictionary3;
			}
		}

		private List<RewardItem> GetReturnRoleRewards(RoleData role)
		{
			if (role == null)
			{
				return new List<RewardItem>();
			}
			Dictionary<RewardReportItemType, Dictionary<int, int>> returnRoleGiftIDs = GetReturnRoleGiftIDs(role);
			List<RewardItem> list = new List<RewardItem>();
			using (Dictionary<RewardReportItemType, Dictionary<int, int>>.Enumerator enumerator = returnRoleGiftIDs.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					RewardReportItemType key = enumerator.Current.Key;
					using (Dictionary<int, int>.Enumerator enumerator2 = enumerator.Current.Value.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							list.Add(new RewardItem(key, enumerator2.Current.Key, enumerator2.Current.Value));
						}
					}
				}
				return list;
			}
		}

		private int GetDictCount(Dictionary<int, int> dict, int key)
		{
			return dict.ContainsKey(key) ? dict[key] : 0;
		}

		private void AddDictGiftItem(Dictionary<int, int> dict, int giftID)
		{
			R_DesignGiftboxForm giftboxForm = RTDesignUtil.GiftboxForm;
			if (giftboxForm.HasRow(giftID))
			{
				dict[giftID] = GetDictCount(dict, giftID) + 1;
			}
			else
			{
				Debug.LogError("Add gifft not exists:" + giftID);
			}
		}

		private void AddDictRoleItem(Dictionary<int, int> dict, int roleID)
		{
			R_DesignRoleForm roleForm = RTDesignUtil.RoleForm;
			if (roleForm.HasRow(roleID))
			{
				dict[roleID] = GetDictCount(dict, roleID) + 1;
			}
			else
			{
				Debug.LogError("Add role not exists:" + roleID);
			}
		}

		private void ReturnLevelReward(RoleData role, Dictionary<int, int> rewards, Dictionary<int, int> roles)
		{
			int id = role.id;
			if (role.Rarity == 5)
			{
				if (role.level <= 1)
				{
					return;
				}
				int giftID = 100010000 + role.level;
				AddDictGiftItem(rewards, giftID);
			}
			else if (role.Rarity == 6)
			{
				int giftID = 100010030 + role.level;
				AddDictGiftItem(rewards, giftID);
			}
			int num = 6;
			int num2 = id % 100;
			int num3 = num2 - num;
			if (num3 <= 0)
			{
				return;
			}
			if (role.ReturnType == 0)
			{
				int giftID = 100010110 + num3;
				AddDictGiftItem(rewards, giftID);
				int roleID = id - num2 + num;
				for (int i = 0; i < num3; i++)
				{
					AddDictRoleItem(roles, roleID);
				}
			}
			else if (role.ReturnType == 1)
			{
				int giftID = 100010100 + num3;
				AddDictGiftItem(rewards, giftID);
			}
		}

		private void ReturnEquipReward(RoleData role, Dictionary<int, int> rewards, Dictionary<int, int> roles)
		{
			if (WeaponElementGiftDict.ContainsKey(role.Element))
			{
				int num = WeaponElementGiftDict[role.Element];
				int equipUpgradeCount = role.GetEquipUpgradeCount(EquipmentType.Weapon);
				if (equipUpgradeCount > 0)
				{
					int giftID = num + equipUpgradeCount + 1;
					AddDictGiftItem(rewards, giftID);
				}
			}
			if (ArmorElementGiftDict.ContainsKey(role.Element))
			{
				int num = ArmorElementGiftDict[role.Element];
				int equipUpgradeCount = role.GetEquipUpgradeCount(EquipmentType.Armor);
				if (equipUpgradeCount > 0)
				{
					int giftID = num + equipUpgradeCount + 1;
					AddDictGiftItem(rewards, giftID);
				}
			}
		}

		private void ReturnCraftReward(RoleData role, Dictionary<int, int> rewards, Dictionary<int, int> roles)
		{
			int num = 0;
			int num2 = 0;
			List<int> roleCraftData = GetRoleCraftData(role);
			for (int i = 0; i < roleCraftData.Count; i++)
			{
				int num3 = roleCraftData[i];
				if (RTDesignUtil.SkillForm.HasRow(num3))
				{
					int skillLV = RTDesignUtil.SkillForm.GetRow(num3).SkillLV;
					if (RTDesignUtil.CraftLearningForm.IsAuraSkill(num3) && skillLV > 0)
					{
						num2++;
					}
					if (skillLV > 1)
					{
						num += skillLV - 1;
					}
				}
				else
				{
					Debug.LogWarning("craft id not exists:" + num3);
				}
			}
			for (int j = 0; j < num2; j++)
			{
				int giftID = 100013000;
				AddDictGiftItem(rewards, giftID);
			}
			if (num <= 0)
			{
				return;
			}
			if (role.ReturnType == 0)
			{
				int giftID = 100012800 + num;
				AddDictGiftItem(rewards, giftID);
				int id = role.id;
				int roleReturnBaseRoleID = PlayerRole.GetRoleReturnBaseRoleID(id, 1);
				for (int k = 0; k < num; k++)
				{
					AddDictRoleItem(roles, roleReturnBaseRoleID);
				}
			}
			else if (role.ReturnType == 1)
			{
				int giftID = 100012600 + num;
				AddDictGiftItem(rewards, giftID);
			}
		}

		private void ReturnOrbmentReward(RoleData role, Dictionary<int, int> rewards, Dictionary<int, int> roles)
		{
			OrbmentLinkType orbmentLinkType = GetOrbmentLinkType(role.OrbmentId);
			R_DesignOrbmentRow row = RTDesignUtil.OrbmentForm.GetRow(role.OrbmentId);
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			for (int i = 1; i < role.orbment.Length; i++)
			{
				int slotDefaultRank = row.GetSlotDefaultRank(i);
				int num = role.orbment[i];
				if (slotDefaultRank == 0 && num > 0)
				{
					list.Add(i);
				}
				if (slotDefaultRank <= 1 && num > 1)
				{
					list2.Add(i);
				}
			}
			switch (orbmentLinkType)
			{
			case OrbmentLinkType.Link_6_0:
				AddOrbmentGift(rewards, list, 100011800);
				AddOrbmentGift(rewards, list2, 100011900);
				break;
			case OrbmentLinkType.Link_5_1:
				AddOrbmentGift(rewards, list, 100011810);
				AddOrbmentGift(rewards, list2, 100011910);
				break;
			case OrbmentLinkType.Link_4_2:
				AddOrbmentGift(rewards, list, 100011820);
				AddOrbmentGift(rewards, list2, 100011920);
				break;
			case OrbmentLinkType.Link_4_1_1:
				AddOrbmentGift(rewards, list, 100011840);
				AddOrbmentGift(rewards, list2, 100011940);
				break;
			case OrbmentLinkType.Link_3_3:
				AddOrbmentGift(rewards, list, 100011830);
				AddOrbmentGift(rewards, list2, 100011930);
				break;
			case OrbmentLinkType.Link_3_2_1:
				AddOrbmentGift(rewards, list, 100011850);
				AddOrbmentGift(rewards, list2, 100011950);
				break;
			case OrbmentLinkType.Link_3_1_1_1:
				AddOrbmentGift(rewards, list, 100011870);
				AddOrbmentGift(rewards, list2, 100011970);
				break;
			case OrbmentLinkType.Link_2_2_2:
				AddOrbmentGift(rewards, list, 100011860);
				AddOrbmentGift(rewards, list2, 100011960);
				break;
			case OrbmentLinkType.Link_2_2_1_1:
				AddOrbmentGift(rewards, list, 100011880);
				AddOrbmentGift(rewards, list2, 100011980);
				break;
			default:
				Debug.LogWarning("orbment type unknow:" + role.OrbmentId);
				break;
			}
		}

		private void ReturnAttrBonusReward(RoleData role, Dictionary<int, int> rewards, Dictionary<int, int> roles)
		{
			List<int> attrIDs = RTDesignUtil.RoleAttrBonusForm.GetRow(2).AttrIDs;
			List<int> attrIDs2 = RTDesignUtil.RoleAttrBonusForm.GetRow(3).AttrIDs;
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < attrIDs.Count; i++)
			{
				int attrID = attrIDs[i];
				int attrBonusPoint = role.GetAttrBonusPoint(attrID);
				if (attrBonusPoint > 0)
				{
					num += attrBonusPoint;
				}
			}
			for (int j = 0; j < attrIDs2.Count; j++)
			{
				int attrID = attrIDs2[j];
				int attrBonusPoint = role.GetAttrBonusPoint(attrID);
				if (attrBonusPoint > 0)
				{
					num2 += attrBonusPoint;
				}
			}
			if (num > 0)
			{
				int giftID = 100012000 + num;
				AddDictGiftItem(rewards, giftID);
			}
			if (num2 > 0)
			{
				int giftID = 100012300 + num2;
				AddDictGiftItem(rewards, giftID);
			}
		}

		private void AddOrbmentGift(Dictionary<int, int> ids, List<int> slots, int startID)
		{
			int count = slots.Count;
			for (int i = 1; i <= count; i++)
			{
				AddDictGiftItem(ids, startID + i);
			}
		}

		private OrbmentLinkType GetOrbmentLinkType(int orbmentID)
		{
			R_DesignOrbmentRow row = RTDesignUtil.OrbmentForm.GetRow(orbmentID);
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			for (int i = 0; i < 4; i++)
			{
				if (row.HasLink(i))
				{
					int[] link = row.GetLink(i);
					switch (link.Length - 1)
					{
					case 6:
						return OrbmentLinkType.Link_6_0;
					case 5:
						return OrbmentLinkType.Link_5_1;
					case 4:
						num++;
						break;
					case 3:
						num2++;
						break;
					case 2:
						num3++;
						break;
					case 1:
						num4++;
						break;
					}
				}
			}
			if (num == 1)
			{
				if (num3 == 1)
				{
					return OrbmentLinkType.Link_4_2;
				}
				if (num4 == 2)
				{
					return OrbmentLinkType.Link_4_1_1;
				}
			}
			else
			{
				switch (num2)
				{
				case 2:
					return OrbmentLinkType.Link_3_3;
				case 1:
					if (num3 == 1 && num4 == 1)
					{
						return OrbmentLinkType.Link_3_2_1;
					}
					if (num4 == 3)
					{
						return OrbmentLinkType.Link_3_1_1_1;
					}
					break;
				default:
					switch (num3)
					{
					case 3:
						return OrbmentLinkType.Link_2_2_2;
					case 2:
						if (num4 == 2)
						{
							return OrbmentLinkType.Link_2_2_1_1;
						}
						break;
					}
					break;
				}
			}
			return OrbmentLinkType.Unknown;
		}

		private void ShowFx(bool success)
		{
			_trainingFx.PlayFX(success, new List<int> { 0, 1, 2, 3, 4 }, OnFxPlayingFinished);
		}

		private void OnFxPlayingFinished()
		{
			ResetUI();
		}

		private void SendReturnReward()
		{
			OpenLoadingMinor();
			RoleData role = _charInfo.Role;
			List<string> list = new List<string>();
			list.Add(role.uid);
			ServerRpc.PlayerRoleServerCmd(274u, null, list);
		}

		private void ShowReturnReward(UnitSettingOption[] settingOption)
		{
			List<RewardItem> returnRewards = _returnRewards;
			if (returnRewards.Count > 0)
			{
				_returnReward.UpdateList(returnRewards);
				_returnReward.Show();
			}
			else
			{
				Debug.LogWarning("no return rewards");
			}
		}

		private void SetLockedReceived(RoleEvent evt)
		{
			UpdateReturnRoleResult();
		}

		private void ReturnRoleReceived(RoleEvent evt)
		{
			CloseLoadingMinor();
			ServerReturnRoleEventArgs serverReturnRoleEventArgs = (ServerReturnRoleEventArgs)evt.EventArgs;
			ShowFx(serverReturnRoleEventArgs.Success);
		}

		private void EventUpdateReturnRoleResult(CurrencyEvent evt)
		{
			UpdateReturnRoleResult();
		}

		private void OnSessionLoggedInEvent(SessionEvent e)
		{
			if (_charInfo.Role != null)
			{
				UpdateReturnRoleResult();
			}
			CloseLoadingMinor();
		}

		private void OnCharInfoClick()
		{
			if (_step != UIRoleReturnStep.NoRole)
			{
				_charInfo.SetUISelecting(selecting: true);
				SetUISelecting(selecting: false);
				SetCostBC(0, Color.white);
				ActiveConfirmButton(active: false);
				_returnRewards.Clear();
				_rule.Reset();
				_step = UIRoleReturnStep.NoRole;
				uiRoleMenu.RefreshMenu(_rule);
			}
		}

		private void ConfirmButtonOnClick(GameObject go)
		{
			if (_step == UIRoleReturnStep.ReadyRole)
			{
				CheckRolesAreLegal();
			}
		}

		private void CheckRewardOnClick(GameObject go)
		{
			_returnReward.Hide();
			if (SingletonBase<PlayerBackpack>.Instance.IsBackpackFull(2))
			{
				BR.GSceneMgr.ShowConfirmMsg(7624, null);
			}
			else if (!SingletonBase<PlayerRole>.Instance.IsRoleOverflow(showMsg: true))
			{
				SendReturnReward();
			}
		}

		private void CloseRewardOnClick(GameObject go)
		{
			_returnReward.Hide();
		}

		public void SetUISelecting(bool selecting)
		{
			_onSelect.Play(selecting);
		}

		public void ActiveConfirmButton(bool active)
		{
			_ptButtonConfirm.Play(active);
			_btnConfirm.isEnabled = active;
		}

		public void SetCostBC(int costMira, Color color)
		{
			_lbMira.text = $"{costMira}";
			_lbMira.color = color;
		}
	}
}
