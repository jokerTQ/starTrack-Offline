using System;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Battle.ContinueMenu.Checker;
using Game.Gui.Component.Common;
using Game.Gui.Panel;
using Game.Player.Battle;
using Game.Player.Currency;
using Game.Player.Level;
using UnityEngine;

namespace Game.Gui.Component.Battle.ContinueMenu
{
	public class UIContinueMenu : MonoBehaviour
	{
		[SerializeField]
		private GameObject _notify;

		[SerializeField]
		private GameObject _confrim;

		[SerializeField]
		private GameObject _selectUpgrade;

		[SerializeField]
		private GameObject _spendInfo;

		[SerializeField]
		private GameObject _freeInfo;

		[SerializeField]
		private UILabel _spendLabel;

		[SerializeField]
		private UILabel _cashLabel;

		[SerializeField]
		private UILabel _remnantTimesLabel;

		[SerializeField]
		private UIClick _nextBtn;

		[SerializeField]
		private UIConfirm _yes;

		[SerializeField]
		private UIClick _no;

		[SerializeField]
		private UIClick _equipment;

		[SerializeField]
		private UIClick _orbment;

		[SerializeField]
		private UIClick _gacha;

		[SerializeField]
		private UIClick _train;

		[SerializeField]
		private UIClick _selectUpgrdeExit;

		private ContinueChecker _continueChecker;

		private float _nextUpdate;

		private long Cash => SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash);

		private int PlayerLv => SingletonBase<PlayerLevel>.Instance.GetUniqueLevel(LevelType.Player).Lv;

		private bool IsFree
		{
			get
			{
				return _freeInfo.activeInHierarchy;
			}
			set
			{
				_spendInfo.SetGoActive(!value);
				_freeInfo.SetGoActive(value);
			}
		}

		private ContinueChecker Checker
		{
			get
			{
				if (!_continueChecker)
				{
					_continueChecker = base.gameObject.AddComponent<ContinueChecker>();
				}
				return _continueChecker;
			}
		}

		private int ContinueTimesMax => RTDesignUtil.ProgressivePriceForm.ContinueMax;

		private bool IsContinueTimesLegal => SingletonBase<PlayerBattle>.Instance.ContinuedTimes < ContinueTimesMax;

		private int PriceRowID => (!IsContinueTimesLegal) ? SingletonBase<PlayerBattle>.Instance.ContinuedTimes : (SingletonBase<PlayerBattle>.Instance.ContinuedTimes + 1);

		private int ContinuePrice => RTDesignUtil.ProgressivePriceForm.GetRow(PriceRowID).ContinuePrice;

		private string SpendPrice => string.Format(RTDesignUtil.TextForm.GetText(9502), ContinuePrice);

		private string RemnantTimes
		{
			get
			{
				int num = ContinueTimesMax - SingletonBase<PlayerBattle>.Instance.ContinuedTimes;
				return $"{num}/{ContinueTimesMax}";
			}
		}

		public Action<bool> OnClickCB { get; set; }

		public void Show()
		{
			Play(_notify, 0, forward: true);
		}

		private void Awake()
		{
			_nextBtn.Event.AddNotExistListener(1, OnNextClick);
			_nextBtn.Event.AddNotExistListener(3, OnNextClick);
			_nextBtn.Event.AddNotExistListener(2, OnNextClick);
			_no.Event.AddNotExistListener(1, OnNoClick);
			_yes.OnClickCb = OnYesClick;
			_equipment.Event.AddNotExistListener(1, OnEquipmentClick);
			_orbment.Event.AddNotExistListener(1, OnOrbmentClick);
			_gacha.Event.AddNotExistListener(1, OnGachaClick);
			_train.Event.AddNotExistListener(1, OnTrainClick);
			_selectUpgrdeExit.Event.AddNotExistListener(1, OnSelectUpgradeExit);
		}

		private void Update()
		{
			if (Time.time >= _nextUpdate)
			{
				_nextUpdate = Time.time + 0.1f;
				_cashLabel.text = Cash.ToString();
			}
		}

		private void OnDestroy()
		{
			_nextBtn.Event.ClearListeners();
			_no.Event.ClearListeners();
			_yes.OnClickCb = null;
		}

		private void OnNextClick(UIClickEvent e)
		{
			if (Checker.CheckContinue())
			{
				ShowConfrim();
			}
			else
			{
				DoClickCB(value: false);
			}
		}

		private void ShowConfrim()
		{
			_spendLabel.text = SpendPrice;
			IsFree = PlayerLv <= 5;
			_remnantTimesLabel.text = RemnantTimes;
			_yes.BtnEnabled = IsContinueTimesLegal;
			Play(_confrim, 0, forward: true);
		}

		private void DoClickCB(bool value)
		{
			if (OnClickCB != null)
			{
				OnClickCB(value);
			}
		}

		private void OnYesClick()
		{
			if (!IsFree && Cash < ContinuePrice)
			{
				CommonUtil.ShowPrepayMsg(ShowConfrim, ShowConfrim);
			}
			else
			{
				DoClickCB(value: true);
			}
		}

		private void OnNoClick(UIClickEvent e)
		{
			Play(_confrim, 0, forward: false);
			ShowSelectUpgrade();
		}

		private void ShowSelectUpgrade()
		{
			_selectUpgrade.SetGoActive(bActive: true);
		}

		private void OnEquipmentClick(UIClickEvent e)
		{
			PanelBattle.BackPanelType = BattleBackPanelType.Equipment;
			DoClickCB(value: false);
		}

		private void OnOrbmentClick(UIClickEvent e)
		{
			PanelBattle.BackPanelType = BattleBackPanelType.Orbment;
			DoClickCB(value: false);
		}

		private void OnGachaClick(UIClickEvent e)
		{
			PanelBattle.BackPanelType = BattleBackPanelType.Gacha;
			DoClickCB(value: false);
		}

		private void OnTrainClick(UIClickEvent e)
		{
			PanelBattle.BackPanelType = BattleBackPanelType.Train;
			DoClickCB(value: false);
		}

		private void OnSelectUpgradeExit(UIClickEvent e)
		{
			PanelBattle.BackPanelType = BattleBackPanelType.QuickBattle;
			DoClickCB(value: false);
		}

		private void Play(GameObject target, int id, bool forward)
		{
			UITweener[] componentsInChildren = target.GetComponentsInChildren<UITweener>();
			if (componentsInChildren == null)
			{
				return;
			}
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].tweenGroup == id)
				{
					componentsInChildren[i].ResetToBeginning();
					componentsInChildren[i].Play(forward);
				}
			}
		}
	}
}
