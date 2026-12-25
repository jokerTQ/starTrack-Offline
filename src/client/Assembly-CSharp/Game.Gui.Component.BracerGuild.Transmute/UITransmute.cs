#define LOG_DEBUG
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Orbment.Common;
using Game.Gui.Panel;
using Game.Item;
using Game.Player.Backpack;
using Game.Player.Currency;
using Game.Player.Guild;
using Game.Player.Orbment;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild.Transmute
{
	public class UITransmute : MonoBehaviour
	{
		private const int MAX_UPGRADE_CONSUME_ITEMS = 5;

		private const int UPGRADE_DONE = 501;

		private const int UPGRADE_DONE_LV_UP = 502;

		private const int RECREATE_DONE = 511;

		private const int UPGRADE_DONE_TEXT = 2001122;

		private const int UPGRADE_DONE_LV_UP_TEXT = 2001123;

		private const int RECREATE_DONE_TEXT = 2001125;

		private const int KEEP_ATTR_ITEM_ID = 96;

		public const int MAX_FREE_ENCHANT_TIMES = 5;

		[SerializeField]
		private PanelTransmute PanelParent;

		[SerializeField]
		private UITransmuteSelectItem _uiTransmuteSelectItem;

		[SerializeField]
		private UITransmuteInfo _upgradeInfo;

		[SerializeField]
		private UITransmuteInfo _recreateInfo;

		[SerializeField]
		private UITransmuteInfo _enchantInfo;

		[SerializeField]
		private UILabel _itemHint;

		[SerializeField]
		private UIQuartzHint _uiQuartzHint;

		[SerializeField]
		private UIButton _upgrade;

		[SerializeField]
		private UIButton _recreate;

		[SerializeField]
		private UIButton _enchant;

		[SerializeField]
		private GameObject _complete;

		[SerializeField]
		private UILabel _upgradeDoneText;

		[SerializeField]
		private UILabel _upgradeDoneLvUpText;

		[SerializeField]
		private UILabel _recreateDoneText;

		[SerializeField]
		private UIButton[] _enchantBtn;

		[SerializeField]
		private UILabel _transmuteLabel;

		[SerializeField]
		private UIAutoTransmuteList _uiAutoTransmuteList;

		[SerializeField]
		private UIPlayTween _manualTween;

		[SerializeField]
		private UIButton _manualBtn1;

		[SerializeField]
		private UIButton _manualBtn2;

		public TransmuteType TransmuteType;

		public EquipmentItemType EquipmentItemType;

		public Dictionary<string, ItemStruct> SelectedComsumeItems;

		public List<ItemStruct> ConsumeItemDataList;

		public List<int> ConsumeItemDataIdList;

		public List<string> ConsumeItemDataUidList;

		public ItemStruct SelectedEq;

		public RoleData SelectedRole;

		public bool IsLvMax;

		public bool IsRecreateFull;

		public Dictionary<int, int> NeedSyntheticRecource;

		public float ExpUpRate;

		public ItemStruct HoverConsumeItem;

		public bool ResourceEnough;

		private TransmuteClass transmuteClass;

		private bool _isUpgrade;

		private bool _isKeepAttr;

		private UITransmuteInfo _nowTransmuteInfo;

		private Dictionary<int, UIPlayTween> _completePt;

		private EnchantPart _enchantPart;

		private bool _clickEnchant;

		public EnchantPart EnchantPart => _enchantPart;

		private void Awake()
		{
			ConsumeItemDataList = new List<ItemStruct>();
			ConsumeItemDataIdList = new List<int>();
			ConsumeItemDataUidList = new List<string>();
			SelectedComsumeItems = new Dictionary<string, ItemStruct>();
			NeedSyntheticRecource = new Dictionary<int, int>();
			InitCompletePlayTween();
		}

		private void Start()
		{
			EventDelegate.Add(_upgrade.onClick, GoUpgrade);
			EventDelegate.Add(_recreate.onClick, GoRecreate);
			EventDelegate.Add(_enchant.onClick, GoEnchant);
			EventDelegate.Add(_manualBtn1.onClick, GoManual);
			EventDelegate.Add(_manualBtn2.onClick, GoManual);
			for (int i = 0; i < _enchantBtn.Length; i++)
			{
				EventDelegate eventDelegate = new EventDelegate(this, "Enchant");
				eventDelegate.parameters[0] = new EventDelegate.Parameter(i + 1);
				_enchantBtn[i].onClick.Add(eventDelegate);
				_enchantBtn[i].GetComponent<UIEventListener>().onHover = HoverEnchantPart;
			}
		}

		private void OnEnable()
		{
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(10, OnUpgradeEnhanceEquipmentDone);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(11, OnRecreateEquipmentDone);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(12, OnEnchantDone);
			Reset();
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(10, OnUpgradeEnhanceEquipmentDone);
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(11, OnRecreateEquipmentDone);
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(12, OnEnchantDone);
			}
		}

		private void OnDestroy()
		{
			if (SelectedComsumeItems != null && SelectedComsumeItems.Count > 0)
			{
				SelectedComsumeItems.Clear();
			}
			SelectedComsumeItems = null;
			if (ConsumeItemDataList != null && ConsumeItemDataList.Count > 0)
			{
				ConsumeItemDataList.Clear();
			}
			ConsumeItemDataList = null;
			ConsumeItemDataIdList = null;
			ConsumeItemDataUidList = null;
			SelectedEq = null;
			SelectedRole = null;
			HoverConsumeItem = null;
			_nowTransmuteInfo = null;
			if (_completePt != null && _completePt.Count > 0)
			{
				_completePt.Clear();
			}
			_completePt = null;
		}

		public void Reset()
		{
			ResetSelectData();
			ResetHint();
			if (_nowTransmuteInfo != null)
			{
				_nowTransmuteInfo.Reset();
			}
			_uiTransmuteSelectItem.Reset();
			ChangeTransmuteText();
			_uiAutoTransmuteList.Close(null);
		}

		public void SetTransmuteClass(bool isUpgrade)
		{
			_isUpgrade = isUpgrade;
			if (_isUpgrade)
			{
				_nowTransmuteInfo = _upgradeInfo;
			}
			else
			{
				_nowTransmuteInfo = _recreateInfo;
			}
		}

		public UITransmuteInfo GetUITransmuteInfo()
		{
			return _nowTransmuteInfo;
		}

		public void SetTransmuteClass(TransmuteClass transmuteClass)
		{
			this.transmuteClass = transmuteClass;
			switch (transmuteClass)
			{
			case TransmuteClass.Upgrade:
				_nowTransmuteInfo = _upgradeInfo;
				break;
			case TransmuteClass.Recreate:
				_nowTransmuteInfo = _recreateInfo;
				break;
			default:
				_nowTransmuteInfo = _enchantInfo;
				break;
			}
		}

		public bool IsUpgrade()
		{
			return _isUpgrade;
		}

		public TransmuteClass GetTransmuteClass()
		{
			return transmuteClass;
		}

		public void OpenEq()
		{
			_uiTransmuteSelectItem.OpenEq();
		}

		public void OpenQuartz()
		{
			_uiTransmuteSelectItem.OpenQuartz();
		}

		public void SelectEqItem(GameObject o)
		{
			ItemStruct itemStruct = o.GetComponent<ItemView>().ItemStruct;
			EnhancedItem enhancedItem = new EnhancedItem(itemStruct);
			if (GetTransmuteClass() == TransmuteClass.Recreate)
			{
				if (!enhancedItem.IsLvMax)
				{
					return;
				}
				NeedSyntheticRecource = enhancedItem.NeedSyntheticRecource(ConsumeItemDataIdList);
			}
			SelectedEq = itemStruct;
			if (GetTransmuteClass() != TransmuteClass.Enchant)
			{
				_uiTransmuteSelectItem.SetSelectItemState(SelectItemState.ConsumeItem);
				SelectedComsumeItems.Clear();
			}
			RoleData roleByItemUid = _uiTransmuteSelectItem.GetRoleByItemUid(SelectedEq.UId);
			_nowTransmuteInfo.SetSelectEq(SelectedEq, roleByItemUid);
			_uiTransmuteSelectItem.ShowItems();
			ChangeTransmuteText();
		}

		public int GetComsumeItemCount()
		{
			return SelectedComsumeItems.Count;
		}

		public void SelectConsumeItem(GameObject o)
		{
			ItemStruct itemStruct = o.GetComponent<ItemView>().ItemStruct;
			AddComsumeItem(itemStruct);
		}

		public void AddComsumeItem(ItemStruct item)
		{
			if (item != null)
			{
				if (!SelectedComsumeItems.ContainsKey(item.UId))
				{
					SelectedComsumeItems[item.UId] = new ItemStruct(item);
				}
				else
				{
					SelectedComsumeItems.Remove(item.UId);
				}
				_nowTransmuteInfo.UpdateInfo();
				ChangeTransmuteText();
			}
		}

		public void RemoveComsumeItem(ItemStruct item)
		{
			if (item.Id != 0)
			{
				bool flag = false;
				if (SelectedComsumeItems.ContainsKey(item.UId))
				{
					SelectedComsumeItems.Remove(item.UId);
					ChangeTransmuteText();
					flag = true;
				}
				if (flag)
				{
					_nowTransmuteInfo.UpdateInfo();
				}
			}
		}

		public void ClearComsumeItem()
		{
			SelectedComsumeItems.Clear();
			ChangeTransmuteText();
			_nowTransmuteInfo.UpdateInfo();
		}

		public void ChangeTransmuteText()
		{
			if (SelectedComsumeItems.Count == 0 && RTDesignUtil.SystemSwitcherForm.IsAutoUpgradeOn())
			{
				_transmuteLabel.text = CommonUtil.GetText(200003341);
			}
			else
			{
				_transmuteLabel.text = CommonUtil.GetText(200008256);
			}
		}

		public void UpdateConsumeItem()
		{
			_uiTransmuteSelectItem.SelectEqConsumeItems();
		}

		public void HoverItem(GameObject o, bool state)
		{
			if (state)
			{
				int id = o.GetComponent<ItemView>().ItemStruct.Id;
				ItemStruct itemStruct = (HoverConsumeItem = o.GetComponent<ItemView>().ItemStruct);
				if (id != 0)
				{
					if (OrbmentUtil.IsQuartz(id))
					{
						Quartz quartz = new Quartz(id);
						if (quartz != null)
						{
							if (_itemHint != null)
							{
								_itemHint.text = string.Empty;
							}
							if (_uiQuartzHint != null)
							{
								_uiQuartzHint.Show(quartz);
							}
						}
					}
					else if (itemStruct != null && _itemHint != null)
					{
						_itemHint.text = $"{itemStruct.Note1}\n{itemStruct.Note2}";
					}
					RoleData roleByItemUid = _uiTransmuteSelectItem.GetRoleByItemUid(itemStruct.UId);
					if (SelectedEq == null)
					{
						_nowTransmuteInfo.SetSelectEq(itemStruct, roleByItemUid, resetPage: false);
					}
					else
					{
						_nowTransmuteInfo.UpdateCost();
					}
				}
				else
				{
					ResetHint();
				}
			}
			else
			{
				HoverConsumeItem = null;
				if (SelectedEq != null)
				{
					_nowTransmuteInfo.UpdateCost();
				}
				ResetHint();
				if (SelectedEq == null && !_nowTransmuteInfo.IsSelectEqEmpty())
				{
					_nowTransmuteInfo.SetSelectEq(null, null, resetPage: false);
				}
			}
			if (_itemHint != null)
			{
				_itemHint.gameObject.SetGoActive(bActive: true);
			}
		}

		public void ResetSelectData()
		{
			SelectedEq = null;
			SelectedComsumeItems.Clear();
			NeedSyntheticRecource.Clear();
		}

		public void ResetConsumeData()
		{
			SelectedComsumeItems.Clear();
			ConsumeItemDataList.Clear();
			ConsumeItemDataIdList.Clear();
			ConsumeItemDataUidList.Clear();
		}

		public void ResetSelectEq()
		{
			ResetSelectData();
			_uiTransmuteSelectItem.SetSelectItemState(SelectItemState.EquipmentItem);
			_uiTransmuteSelectItem.ShowItems();
		}

		public List<ItemStruct> GetConsumeEqList()
		{
			return _uiTransmuteSelectItem.GetConsumeEqList();
		}

		public void ClickTransmute()
		{
			if (SelectedComsumeItems.Count == 0 && RTDesignUtil.SystemSwitcherForm.IsAutoUpgradeOn())
			{
				_uiAutoTransmuteList.OpenPanel(this);
			}
			else if (SelectedEq != null && SelectedEq.Id != 0 && ConsumeItemDataIdList.Count != 0)
			{
				if (GetTransmuteClass() == TransmuteClass.Upgrade)
				{
					Upgrade();
				}
				else if (GetTransmuteClass() == TransmuteClass.Recreate)
				{
					Recreate();
				}
			}
		}

		public int GetSyntheticGroup(int itemId)
		{
			if (!RTDesignUtil.ItemForm.HasRow(itemId))
			{
				return 0;
			}
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemId);
			if (!RTDesignUtil.EnhancedItemForm.HasRow(row.EnhancedItem))
			{
				return 0;
			}
			return RTDesignUtil.EnhancedItemForm.GetRow(row.EnhancedItem).Group;
		}

		public string GetSyntheticText(int itemId)
		{
			if (!RTDesignUtil.ItemForm.HasRow(itemId))
			{
				return null;
			}
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemId);
			if (!RTDesignUtil.EnhancedItemForm.HasRow(row.EnhancedItem))
			{
				return null;
			}
			int syntheticText = RTDesignUtil.EnhancedItemForm.GetRow(row.EnhancedItem).SyntheticText;
			return CommonUtil.GetText(syntheticText);
		}

		public bool CanUpgrade(int itemId)
		{
			if (!RTDesignUtil.ItemForm.HasRow(itemId))
			{
				return false;
			}
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemId);
			if (!RTDesignUtil.EnhancedItemForm.HasRow(row.EnhancedItem))
			{
				return false;
			}
			if (RTDesignUtil.EnhancedItemForm.GetRow(row.EnhancedItem).LevelGroup == 0)
			{
				return false;
			}
			if (RTDesignUtil.EnhancedItemForm.GetRow(row.EnhancedItem).UpgradePrice == 0)
			{
				return false;
			}
			return true;
		}

		public bool CanRecreate(int itemId)
		{
			if (!RTDesignUtil.ItemForm.HasRow(itemId))
			{
				return false;
			}
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemId);
			if (!RTDesignUtil.EnhancedItemForm.HasRow(row.EnhancedItem))
			{
				return false;
			}
			return RTDesignUtil.EnhancedItemForm.GetRow(row.EnhancedItem).SyntheticBox != 0;
		}

		public bool IsMaxConsume()
		{
			return SelectedComsumeItems.Count >= 5;
		}

		public bool IsMaxLv(ItemStruct item)
		{
			EnhancedItem enhancedItem = new EnhancedItem(item);
			return enhancedItem.IsLvMax;
		}

		public void SetTransmuteActive(bool active)
		{
			_uiTransmuteSelectItem.SetTransmuteActive(active);
		}

		public void ResetPage()
		{
			_uiTransmuteSelectItem.SetPage(1);
		}

		public void SetEnchantAttrDesc(ItemStruct item)
		{
			int buildLv = 1;
			if (item != null)
			{
				buildLv = GetEqGuildBuildLv(item);
			}
			for (int i = 0; i < _enchantBtn.Length; i++)
			{
				UITransmuteEnchantItem component = _enchantBtn[i].gameObject.GetComponent<UITransmuteEnchantItem>();
				if (item == null)
				{
					component.Reset();
					_enchantBtn[i].enabled = false;
					continue;
				}
				int enchantCostId = _enchantInfo.GetEnchantCostId(item, i + 1);
				int enchantPartNeedGuildBuildLv = GetEnchantPartNeedGuildBuildLv((EnchantPart)(i + 1));
				bool flag = component.SetData(item, i + 1, enchantCostId, buildLv, enchantPartNeedGuildBuildLv);
				_enchantBtn[i].enabled = flag;
			}
		}

		public void ResetEnchantAttrDesc()
		{
			for (int i = 0; i < _enchantBtn.Length; i++)
			{
				UITransmuteEnchantItem component = _enchantBtn[i].gameObject.GetComponent<UITransmuteEnchantItem>();
				component.Reset();
			}
		}

		private void InitCompletePlayTween()
		{
			if (_completePt != null)
			{
				return;
			}
			_completePt = new Dictionary<int, UIPlayTween>();
			UIPlayTween[] components = _complete.GetComponents<UIPlayTween>();
			foreach (UIPlayTween uIPlayTween in components)
			{
				if (!_completePt.ContainsKey(uIPlayTween.tweenGroup))
				{
					uIPlayTween.resetOnPlay = false;
					uIPlayTween.resetIfDisabled = true;
					_completePt[uIPlayTween.tweenGroup] = uIPlayTween;
				}
			}
		}

		private void Upgrade()
		{
			string roleUid = string.Empty;
			RoleData roleByItemUid = _uiTransmuteSelectItem.GetRoleByItemUid(SelectedEq.UId);
			if (roleByItemUid != null)
			{
				roleUid = roleByItemUid.uid;
			}
			if (_nowTransmuteInfo.IsResourceEnough())
			{
				SingletonBase<PlayerBackpack>.Instance.SendUpgradeEnhanceEquipment(SelectedEq.UId, (uint)TransmuteType, (uint)EquipmentItemType, ConsumeItemDataUidList, roleUid);
			}
		}

		private void Recreate()
		{
			if (!IsRecreateFull)
			{
				Log.Debug("consume not full");
			}
			else if (_nowTransmuteInfo.IsResourceEnough() && IsMaxLv(SelectedEq))
			{
				_isKeepAttr = false;
				int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(96);
				if (itemCount > 0)
				{
					int contentID = 2001126;
					ItemStruct itemStruct = new ItemStruct(96);
					List<string> list = new List<string>();
					list.Add(itemStruct.ItemName);
					BR.GSceneMgr.ShowConfirmCacelMsg(contentID, ConfirmCostToKeppAttr, AskRecreateMinusEquippedTimes, UnitSettingOption.TextFormatParam(list.ToArray()));
				}
				else
				{
					AskRecreateMinusEquippedTimes(null);
				}
			}
		}

		private void ConfirmCostToKeppAttr(UnitSettingOption[] param)
		{
			_isKeepAttr = true;
			AskRecreateMinusEquippedTimes(null);
		}

		private void CancelRecreate(UnitSettingOption[] param)
		{
		}

		private int GetEquippedTimesAfterRecreate(int rarity)
		{
			switch (rarity)
			{
			case 2:
				return 2;
			case 3:
			case 4:
				return 1;
			case 5:
			case 6:
				return 0;
			default:
				return 0;
			}
		}

		private void AskRecreateMinusEquippedTimes(UnitSettingOption[] param)
		{
			RoleData roleByItemUid = _uiTransmuteSelectItem.GetRoleByItemUid(SelectedEq.UId);
			if (roleByItemUid != null)
			{
				int contentID = 2000915;
				ItemStruct itemStruct = new ItemStruct(SelectedEq);
				int equippedTimesAfterRecreate = GetEquippedTimesAfterRecreate(itemStruct.Rarity + 1);
				List<string> list = new List<string>();
				list.Add(itemStruct.ItemName);
				list.Add(equippedTimesAfterRecreate.ToString());
				BR.GSceneMgr.ShowConfirmCacelMsg(contentID, SendRecreateRpc, CancelRecreate, UnitSettingOption.TextFormatParam(list.ToArray()));
			}
			else
			{
				SendRecreateRpc(null);
			}
		}

		private void SendRecreateRpc(UnitSettingOption[] param)
		{
			string role_uid = string.Empty;
			RoleData roleByItemUid = _uiTransmuteSelectItem.GetRoleByItemUid(SelectedEq.UId);
			if (roleByItemUid != null)
			{
				role_uid = roleByItemUid.uid;
			}
			uint keepAttr = 0u;
			if (_isKeepAttr)
			{
				keepAttr = 1u;
			}
			SingletonBase<PlayerBackpack>.Instance.SendRecreateEnhanceEquipment(SelectedEq.UId, (uint)TransmuteType, (uint)EquipmentItemType, keepAttr, ConsumeItemDataUidList, role_uid);
		}

		private void ResetHint()
		{
			if (_itemHint != null)
			{
				_itemHint.text = string.Empty;
			}
			if (_uiQuartzHint != null)
			{
				_uiQuartzHint.Reset();
			}
		}

		private void ShowUpgradeEnhanceDoneTween(int lvUp, ItemStruct newItem)
		{
			EnhancedItem enhancedItem = new EnhancedItem(newItem);
			int lv = enhancedItem.Lv;
			string arg = ((lv != 0) ? $"{newItem.ItemName}+{lv}" : newItem.ItemName);
			if (lvUp == 1)
			{
				_upgradeDoneLvUpText.text = string.Format(CommonUtil.GetText(2001123), arg);
				if (_completePt.ContainsKey(502))
				{
					_completePt[502].Play(forward: true);
				}
			}
			else
			{
				_upgradeDoneText.text = string.Format(CommonUtil.GetText(2001122), arg, ExpUpRate.ToString("0%"));
				if (_completePt.ContainsKey(501))
				{
					_completePt[501].Play(forward: true);
				}
			}
		}

		private void ShowRecreateDoneTween(int itemId)
		{
			if (itemId != 0)
			{
				ItemStruct itemStruct = new ItemStruct(itemId);
				_recreateDoneText.text = string.Format(CommonUtil.GetText(2001125), itemStruct.ItemName);
				if (_completePt.ContainsKey(511))
				{
					_completePt[511].Play(forward: true);
				}
			}
		}

		private void OnUpgradeEnhanceEquipmentDone(BackpackEvent evt)
		{
			ResetConsumeData();
			_uiTransmuteSelectItem.UpdateRole();
			_uiTransmuteSelectItem.UpdateRoleEquipment();
			RoleData roleByItemUid = _uiTransmuteSelectItem.GetRoleByItemUid(SelectedEq.UId);
			ItemStruct newItem = _uiTransmuteSelectItem.GetNewItem();
			_nowTransmuteInfo.SetSelectEq(newItem, roleByItemUid);
			_nowTransmuteInfo.UpdateInfo();
			int lvUp = (int)evt.EventArgs;
			ShowUpgradeEnhanceDoneTween(lvUp, newItem);
			Log.Debug("upgrade enhance equipment done");
		}

		private void OnRecreateEquipmentDone(BackpackEvent evt)
		{
			ResetConsumeData();
			_uiTransmuteSelectItem.UpdateRole();
			_uiTransmuteSelectItem.UpdateRoleEquipment();
			_nowTransmuteInfo.RemoveSelectEq(null);
			_nowTransmuteInfo.ResetButton();
			int itemId = (int)evt.EventArgs;
			ShowRecreateDoneTween(itemId);
			Log.Debug("recreate done:{0}", (int)evt.EventArgs);
		}

		private void OnEnchantDone(BackpackEvent evt)
		{
			_nowTransmuteInfo.RemoveSelectEq(null);
		}

		public void GoUpgrade()
		{
			_upgrade.GetComponent<UIToggle>().Set(state: true);
			_recreate.GetComponent<UIToggle>().Set(state: false);
			_enchant.GetComponent<UIToggle>().Set(state: false);
			_uiTransmuteSelectItem.SetItemTween(active: true);
			SetTransmuteClass(TransmuteClass.Upgrade);
			GoSubPanel();
		}

		public void GoRecreate()
		{
			_upgrade.GetComponent<UIToggle>().Set(state: false);
			_recreate.GetComponent<UIToggle>().Set(state: true);
			_enchant.GetComponent<UIToggle>().Set(state: false);
			_uiTransmuteSelectItem.SetItemTween(active: true);
			SetTransmuteClass(TransmuteClass.Recreate);
			GoSubPanel();
		}

		public void GoEnchant()
		{
			_upgrade.GetComponent<UIToggle>().Set(state: false);
			_recreate.GetComponent<UIToggle>().Set(state: false);
			_enchant.GetComponent<UIToggle>().Set(state: true);
			_uiTransmuteSelectItem.SetItemTween(active: false);
			SetTransmuteClass(TransmuteClass.Enchant);
			GoSubPanel();
		}

		private void GoSubPanel()
		{
			if (TransmuteType == TransmuteType.Equipment)
			{
				GoEquipment();
			}
			else
			{
				GoQuartz();
			}
		}

		private void GoEquipment()
		{
			TransmuteType = TransmuteType.Equipment;
			Reset();
			OpenEq();
		}

		private void GoQuartz()
		{
			TransmuteType = TransmuteType.Quartz;
			Reset();
			OpenQuartz();
		}

		public void ManualReturnEvent()
		{
			_manualTween.Play(forward: false);
		}

		public void GoManual()
		{
			BR.GPanelMgr.PushReturnEvent(ManualReturnEvent, _manualTween);
			_manualTween.Play(forward: true);
		}

		private int GetEqGuildBuildLv(ItemStruct item)
		{
			int param = RTDesignUtil.ItemForm.GetRow(item.Id).Param1;
			int subType = RTDesignUtil.EquipmentForm.GetRow(param).SubType;
			int key = 1;
			if (RTDesignUtil.GuildBuildEquipForm.EqSubTypeMap.ContainsKey(subType))
			{
				key = RTDesignUtil.GuildBuildEquipForm.EqSubTypeMap[subType];
			}
			switch (EquipmentItemType)
			{
			case EquipmentItemType.Weapon:
				if (SingletonBase<PlayerGuild>.Instance.MyGuild.buildsWeapon.ContainsKey(key))
				{
					return (int)SingletonBase<PlayerGuild>.Instance.MyGuild.buildsWeapon[key].level;
				}
				break;
			case EquipmentItemType.Armor:
				if (SingletonBase<PlayerGuild>.Instance.MyGuild.buildsArmor.ContainsKey(key))
				{
					return (int)SingletonBase<PlayerGuild>.Instance.MyGuild.buildsArmor[key].level;
				}
				break;
			}
			return 1;
		}

		private bool CheckGuildBuildLvValid(int part)
		{
			int eqGuildBuildLv = GetEqGuildBuildLv(SelectedEq);
			int enchantPartNeedGuildBuildLv = GetEnchantPartNeedGuildBuildLv((EnchantPart)part);
			return eqGuildBuildLv >= enchantPartNeedGuildBuildLv;
		}

		public int GetEnchantPartNeedGuildBuildLv(EnchantPart part)
		{
			switch (part)
			{
			case EnchantPart.alpha:
				return 2;
			case EnchantPart.beta:
				return 4;
			case EnchantPart.gamma:
				return 6;
			case EnchantPart.delta:
				return 8;
			default:
				return 1;
			}
		}

		private void Enchant(int part)
		{
			Log.Debug("part:{0}", part);
			if (SelectedEq == null)
			{
				return;
			}
			_clickEnchant = true;
			if (!CheckGuildBuildLvValid(part))
			{
				int contentID = 2001641;
				BR.GSceneMgr.ShowConfirmMsg(contentID, CancelEnchant);
				return;
			}
			if (!_nowTransmuteInfo.CheckEnchantCost(part, SelectedEq))
			{
				int contentID = 2001647;
				BR.GSceneMgr.ShowConfirmMsg(contentID, CancelEnchant);
				return;
			}
			int enchantTimes = SingletonBase<PlayerBackpack>.Instance.EnchantTimes;
			_enchantPart = (EnchantPart)part;
			if (enchantTimes >= 5)
			{
				int id = enchantTimes - 5 + 1;
				int enchantPrice = RTDesignUtil.ProgressivePriceForm.GetEnchantPrice(id);
				int contentID = 2001643;
				List<string> list = new List<string>();
				list.Add(enchantPrice.ToString());
				BR.GSceneMgr.ShowConfirmCacelMsg(contentID, ConfirmEnchantPayBc, CancelEnchant, UnitSettingOption.TextFormatParam(list.ToArray()));
			}
			else
			{
				int contentID = 2001642;
				BR.GSceneMgr.ShowConfirmCacelMsg(contentID, ConfirmEnchant, CancelEnchant);
			}
		}

		private void ConfirmEnchant(UnitSettingOption[] param)
		{
			string roleUid = string.Empty;
			RoleData roleByItemUid = _uiTransmuteSelectItem.GetRoleByItemUid(SelectedEq.UId);
			if (roleByItemUid != null)
			{
				roleUid = roleByItemUid.uid;
			}
			SingletonBase<PlayerBackpack>.Instance.SendEnchantEquipment(SelectedEq.UId, (uint)TransmuteType, (uint)EquipmentItemType, (uint)_enchantPart, roleUid);
			_clickEnchant = false;
		}

		private void ConfirmEnchantPayBc(UnitSettingOption[] param)
		{
			int iRowId = SingletonBase<PlayerBackpack>.Instance.EnchantTimes - 5 + 1;
			long amount = RTDesignUtil.ProgressivePriceForm.GetRow(iRowId).EnchantPrice;
			if (!SingletonBase<PlayerCurrency>.Instance.CanWithdraw(CurrencyType.Cash, amount))
			{
				CommonUtil.ShowPrepayMsg(null, null);
				CancelEnchant(null);
				return;
			}
			string roleUid = string.Empty;
			RoleData roleByItemUid = _uiTransmuteSelectItem.GetRoleByItemUid(SelectedEq.UId);
			if (roleByItemUid != null)
			{
				roleUid = roleByItemUid.uid;
			}
			SingletonBase<PlayerBackpack>.Instance.SendEnchantEquipment(SelectedEq.UId, (uint)TransmuteType, (uint)EquipmentItemType, (uint)_enchantPart, roleUid);
			_clickEnchant = false;
		}

		private void CancelEnchant(UnitSettingOption[] param)
		{
			_clickEnchant = false;
			_enchantInfo.HideCost();
		}

		private void HoverEnchantPart(GameObject o, bool state)
		{
			if (state)
			{
				UITransmuteEnchantItem component = o.GetComponent<UITransmuteEnchantItem>();
				int enchantPart = (int)component.EnchantPart;
				_enchantInfo.UpdateEnchantCost(enchantPart, SelectedEq);
			}
			else if (!_clickEnchant)
			{
				_enchantInfo.HideCost();
			}
		}
	}
}
