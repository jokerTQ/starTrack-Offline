using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Gui.UIBasse;
using Game.Player.Backpack;
using Game.Player.Currency;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild.EquipmentUpgrade
{
	public class UIEquipmentAutoUpgradeCost : UICustomListBase
	{
		private const int MAX_EQUIPMENTLV = 9;

		private const int AUTO_CREATE_ITEM_MAX = 10;

		[SerializeField]
		private GameObject confrimBtn;

		[SerializeField]
		private GameObject cancelBtn;

		[SerializeField]
		private UILabel _finalItemName;

		private UIEquipmentUpgradeCostItem[] _costItem;

		private List<EquipmentUpgradeCostItemData> _costItemDatas = new List<EquipmentUpgradeCostItemData>();

		private EquipmentType _nowEquipmentType;

		private RoleData _nowRole;

		private int _totalUpgradeCount;

		private void Awake()
		{
			UIEventListener.Get(confrimBtn).onClick = ConfrimBtnClick;
			UIEventListener.Get(cancelBtn).onClick = ClosePanel;
		}

		private void OnEnable()
		{
			Reset();
		}

		public void AutoShowUpgrade(RoleData role, EquipmentType nowEquipmentType)
		{
			if (role == null)
			{
				return;
			}
			_nowRole = role;
			base.gameObject.SetGoActive(bActive: true);
			Reset();
			_nowEquipmentType = nowEquipmentType;
			int nowEquipmentType2 = (int)_nowEquipmentType;
			int equipment = _nowRole.GetEquipment(_nowEquipmentType);
			int num = equipment;
			bool flag = true;
			int num2 = _nowRole.equipmentLv[nowEquipmentType2];
			int num3 = 0;
			int eqId = 0;
			int lv = 0;
			_totalUpgradeCount = 0;
			while (flag)
			{
				R_DesignEquipmentRow row = RTDesignUtil.EquipmentForm.GetRow(num);
				eqId = num;
				while (num2 <= 9)
				{
					int iRowId = row.EquipUpgrade + num2;
					if (num2 == 9)
					{
						int nextEquipmentId = SingletonBase<PlayerBackpack>.Instance.GetNextEquipmentId(num);
						num3 = RTDesignUtil.EquipmentForm.GetRow(nextEquipmentId).UpgradeRarityRequirement;
						if (_nowRole.Rarity < num3 || num3 == 0)
						{
							flag = false;
							break;
						}
					}
					R_DesignCostRow row2 = RTDesignUtil.CostForm.GetRow(iRowId);
					if (row2.IsAvailable())
					{
						bool flag2 = true;
						if (!ProcessCostItems(row2, isCurrency: true, isAddData: true))
						{
							flag = false;
						}
						if (!ProcessCostItems(row2, isCurrency: false, isAddData: true))
						{
							flag = false;
						}
						if (!flag)
						{
							ProcessCostItems(row2, isCurrency: true, isAddData: false);
							ProcessCostItems(row2, isCurrency: false, isAddData: false);
							break;
						}
						num2++;
						lv = ((num2 <= 9) ? num2 : 0);
						_totalUpgradeCount++;
					}
				}
				num2 = 0;
				if (flag)
				{
					num = SingletonBase<PlayerBackpack>.Instance.GetNextEquipmentId(num);
				}
			}
			SetFinalResult(eqId, lv);
			ShowData(_costItemDatas.Count, 10);
			confrimBtn.SetGoActive(_costItemDatas.Count != 0);
		}

		public void ClosePanel(GameObject go)
		{
			base.gameObject.SetGoActive(bActive: false);
		}

		private void Reset()
		{
			_costItemDatas.Clear();
		}

		private void ConfrimBtnClick(GameObject go)
		{
			if (_costItemDatas.Count != 0)
			{
				SingletonBase<PlayerBackpack>.Instance.SendUpgradeEquipmentReq(_nowRole.uid, _nowEquipmentType, _totalUpgradeCount);
				ClosePanel(null);
			}
		}

		private void SetFinalResult(int eqId, int lv = 0)
		{
			_finalItemName.text = string.Empty;
			if (eqId != 0)
			{
				R_DesignEquipmentRow row = RTDesignUtil.EquipmentForm.GetRow(eqId);
				_finalItemName.text = $"{row.Name} + {lv.ToString()}";
			}
		}

		private bool ProcessCostItems(R_DesignCostRow data, bool isCurrency, bool isAddData)
		{
			bool result = true;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = ((!isCurrency) ? 8 : 8);
			for (int i = 0; i < num4; i++)
			{
				if (isCurrency)
				{
					num = data.CurrType[i];
					num2 = data.CurrAmount[i];
				}
				else
				{
					num = data.ItemId[i];
					num2 = data.ItemAmount[i];
				}
				if (num == 0 || num2 == 0)
				{
					continue;
				}
				EquipmentUpgradeCostItemData equipmentUpgradeCostItemData = new EquipmentUpgradeCostItemData();
				if (isCurrency)
				{
					num3 = (int)SingletonBase<PlayerCurrency>.Instance.Balance((CurrencyType)num);
					equipmentUpgradeCostItemData.Set(UpgradeCostItemType.Currency, num, num3, num2);
				}
				else
				{
					num3 = SingletonBase<PlayerBackpack>.Instance.GetItemCount(num);
					equipmentUpgradeCostItemData.Set(UpgradeCostItemType.Item, num, num3, num2);
				}
				bool flag = true;
				for (int j = 0; j < _costItemDatas.Count; j++)
				{
					if (_costItemDatas[j].Id == equipmentUpgradeCostItemData.Id)
					{
						if (isAddData)
						{
							_costItemDatas[j].Add(equipmentUpgradeCostItemData);
						}
						else
						{
							_costItemDatas[j].Reduce(equipmentUpgradeCostItemData);
						}
						flag = false;
						if (!_costItemDatas[j].IsEnough())
						{
							result = false;
						}
					}
				}
				if (!flag)
				{
					continue;
				}
				if (isAddData)
				{
					_costItemDatas.Add(equipmentUpgradeCostItemData);
					if (!equipmentUpgradeCostItemData.IsEnough())
					{
						result = false;
					}
				}
				else if (_costItemDatas.Contains(equipmentUpgradeCostItemData))
				{
					_costItemDatas.Remove(equipmentUpgradeCostItemData);
				}
			}
			List<EquipmentUpgradeCostItemData> list = new List<EquipmentUpgradeCostItemData>();
			for (int k = 0; k < _costItemDatas.Count; k++)
			{
				if (_costItemDatas[k].Cost == 0)
				{
					list.Add(_costItemDatas[k]);
				}
			}
			for (int l = 0; l < list.Count; l++)
			{
				EquipmentUpgradeCostItemData item = list[l];
				if (_costItemDatas.Contains(item))
				{
					_costItemDatas.Remove(item);
				}
			}
			return result;
		}

		protected override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			UIEquipmentUpgradeCostItem component = scrollViewItem.transform.GetComponent<UIEquipmentUpgradeCostItem>();
			component.Set(_costItemDatas[idx]);
		}
	}
}
