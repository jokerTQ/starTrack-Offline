using Defines;
using Game.BiliSdk;
using Game.Common;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Player.Backpack;
using Game.Player.Currency;
using Game.Player.Energy;
using Game.Player.Gacha;
using Game.Player.General;
using Game.Player.Level;
using Game.Utility;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelTitleList : PanelBase
	{
		private struct LevelData
		{
			public int LevelID;

			public int Level;

			public int Exp;

			public int ExpCap;

			public int NextLevelExp;
		}

		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _boxNow;

		[SerializeField]
		private UILabel _boxMax;

		[SerializeField]
		private UILabel _mira;

		[SerializeField]
		private UILabel _friendship;

		[SerializeField]
		private UILabel _cash;

		[SerializeField]
		private UILabel _energyCountDown;

		[SerializeField]
		private UILabel _energyNow;

		[SerializeField]
		private UILabel _energyCap;

		[SerializeField]
		private UILabel _expLevelPercent;

		[SerializeField]
		private UILabel _sepithEarth;

		[SerializeField]
		private UILabel _sepithWater;

		[SerializeField]
		private UILabel _sepithFire;

		[SerializeField]
		private UILabel _sepithWind;

		[SerializeField]
		private UILabel _sepithTime;

		[SerializeField]
		private UILabel _sepithSpace;

		[SerializeField]
		private UILabel _sepithMirage;

		[SerializeField]
		private UISprite _energyBar;

		[SerializeField]
		private UISprite _expBar;

		[SerializeField]
		private UISprite _lvDigitInOnes;

		[SerializeField]
		private UISprite _lvDigitInTens;

		[SerializeField]
		private UIButton _btnAp;

		[SerializeField]
		private UIButton _btnIAPMenu;

		[SerializeField]
		private UIButton _btnCashAdd;

		[SerializeField]
		private UIButton _btnMiraAdd;

		[SerializeField]
		private GameObject _mishiChat;

		[SerializeField]
		private UIButton _serviceCenter;

		[SerializeField]
		private UIButton _userCenter;

		[SerializeField]
		private UIButton _getGoods;

		[SerializeField]
		private UIButton _payGoods;

		[SerializeField]
		private UIButton _logout;

		[SerializeField]
		private UIButton _exit;

		[SerializeField]
		private UIButton _switchUser;

		public string[] NumSpriteNameList;

		private int _engeryCountDownTime = 10;

		private float _nowEngery;

		private float _capEngery;

		private EventDispatcher<PanelTitleListEvent> _event;

		private LevelData _levelData;

		public EventDispatcher<PanelTitleListEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelTitleListEvent>();
				}
				return _event;
			}
		}

		public void ModifyMishiChat(bool enable)
		{
			_mishiChat.SetGoActive(enable);
		}

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
			UIEventListener.Get(_btnAp.gameObject).onClick = OnClick_Ap;
			UIEventListener.Get(_serviceCenter.gameObject).onClick = OpenServiceCenter;
			UIEventListener.Get(_userCenter.gameObject).onClick = OpenUserCenter;
			UIEventListener.Get(_getGoods.gameObject).onClick = GetGoods;
			UIEventListener.Get(_logout.gameObject).onClick = Logout;
			UIEventListener.Get(_exit.gameObject).onClick = Exit;
			UIEventListener.Get(_switchUser.gameObject).onClick = SwitchUser;
			UIEventListener.Get(_btnAp.gameObject).onClick = OnClick_Ap;
			UIEventListener.Get(_btnIAPMenu.gameObject).onClick = onClick_IAPMenu;
			UIEventListener.Get(_btnCashAdd.gameObject).onClick = OnClickCashAdd;
			UIEventListener.Get(_btnMiraAdd.gameObject).onClick = OnClickMiraAdd;
			UIEventListener.Get(_cash.gameObject).onClick = OnClickCashInfo;
			if ((bool)SingletonBase<PlayerEnergy>.FInstanced && SingletonBase<PlayerEnergy>.FInstanced.Event != null)
			{
				SingletonBase<PlayerEnergy>.FInstanced.Event.AddNotExistListener(2, UpdateEnergy);
			}
		}

		private void Update()
		{
			UpdateEnergy(null);
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(1, OnUpdateBackpack);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(2, OnUpdateBackpack);
			SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(2, OnBlanceChange);
			SingletonBase<PlayerLevel>.Instance.Event.AddNotExistListener(1, OnLevelUpdate);
			SingletonBase<PlayerLevel>.Instance.Event.AddNotExistListener(2, OnLevelUpdate);
			// 最后再刷新界面：Init 只是把当前数据填进控件，任何一处显示刷新出错都不该
			// 打断上面的订阅，否则顶栏会永远收不到背包/货币/等级事件（见 UpdateLevelDigits）。
			Init();
		}

		protected override void OnPanelDisable()
		{
			CancelInvoke();
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: false);
			SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(1, OnUpdateBackpack);
			SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(2, OnUpdateBackpack);
			SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(2, OnBlanceChange);
			SingletonBase<PlayerLevel>.Instance.Event.RemoveExistListener(1, OnLevelUpdate);
			SingletonBase<PlayerLevel>.Instance.Event.RemoveExistListener(2, OnLevelUpdate);
		}

		protected override void OnPanelDestroy()
		{
			if ((bool)SingletonBase<PlayerEnergy>.FInstanced && SingletonBase<PlayerEnergy>.FInstanced.Event != null)
			{
				SingletonBase<PlayerEnergy>.FInstanced.Event.RemoveExistListener(2, UpdateEnergy);
			}
			NumSpriteNameList = null;
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
		}

		private void Init()
		{
			_title.text = SingletonBase<PlayerGeneral>.Instance.TeamName;
			_levelData = default(LevelData);
			UpdateBlanceUI();
			UpdateEnergy(null);
			OnLevelUpdate(null);
			UpdateRemains();
			SetCyTestUI();
		}

		private void OnBlanceChange(CurrencyEvent evt)
		{
			UpdateBlanceUI();
		}

		private void subSetLabelTxt(UILabel cLab, string txt)
		{
			if ((bool)cLab)
			{
				cLab.text = txt;
			}
			else if (GameRuntime.IsDevelopmentMode)
			{
				Log.Warn("Label物件內預設需求的物件不存在,設定文字={0}", txt);
			}
		}

		private void UpdateBlanceUI()
		{
			subSetLabelTxt(_cash, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash).ToString());
			subSetLabelTxt(_friendship, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Friendship).ToString());
			subSetLabelTxt(_mira, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Mira).ToString());
			subSetLabelTxt(_sepithEarth, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithEarth).ToString());
			subSetLabelTxt(_sepithWater, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithWater).ToString());
			subSetLabelTxt(_sepithFire, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithFire).ToString());
			subSetLabelTxt(_sepithMirage, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithMirage).ToString());
			subSetLabelTxt(_sepithSpace, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithSpace).ToString());
			subSetLabelTxt(_sepithTime, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithTime).ToString());
			subSetLabelTxt(_sepithWind, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithWind).ToString());
		}

		private void UpdateEnergy(EventBase evt)
		{
			int energy = SingletonBase<PlayerEnergy>.Instance.GetEnergy(EnergyType.Action);
			int energyCap = SingletonBase<PlayerEnergy>.Instance.GetEnergyCap(EnergyType.Action);
			_nowEngery = energy;
			_capEngery = energyCap;
			_engeryCountDownTime = SingletonBase<PlayerEnergy>.Instance.GetCountdown(EnergyType.Action);
			_energyNow.text = GlobalFunc.MemSafeToString(_energyNow.text, energy);
			_energyCap.text = GlobalFunc.MemSafeToString(_energyCap.text, energyCap);
			_energyCountDown.text = GlobalFunc.MemSafeToString(_energyCountDown.text, _engeryCountDownTime);
			_energyBar.fillAmount = _nowEngery / _capEngery;
		}

		private void UpdateRemains()
		{
			int quantity = SingletonBase<PlayerBackpack>.Instance.BackpackInfo[6].quantity;
			int capacity = SingletonBase<PlayerBackpack>.Instance.BackpackInfo[6].capacity;
			if ((bool)_boxNow)
			{
				_boxNow.text = quantity.ToString();
			}
			if ((bool)_boxMax)
			{
				_boxMax.text = capacity.ToString();
			}
		}

		private void OnLevelUpdate(LevelEvent evt)
		{
			Level uniqueLevel = SingletonBase<PlayerLevel>.Instance.GetUniqueLevel(LevelType.Player);
			_levelData.Exp = uniqueLevel.Xp;
			_levelData.ExpCap = uniqueLevel.XpCap;
			_levelData.Level = uniqueLevel.Lv;
			_levelData.LevelID = uniqueLevel.Id;
			_levelData.NextLevelExp = uniqueLevel.XpRequiredForLevelUp;
			UpdateLevelUI();
		}

		private void OnUpdateBackpack(BackpackEvent evt)
		{
			if ((int)evt.EventArgs == 6)
			{
				UpdateRemains();
			}
		}

		private void UpdateLevelUI()
		{
			UpdateLevelDigits(_levelData.Level);
			if (_levelData.Exp < _levelData.ExpCap)
			{
				float num = _levelData.Exp;
				float num2 = _levelData.ExpCap;
				float fillAmount = num / num2;
				_expBar.fillAmount = fillAmount;
				_expLevelPercent.text = (_levelData.ExpCap - _levelData.Exp).ToString();
			}
			else
			{
				_expBar.fillAmount = 0f;
				_expLevelPercent.text = (_levelData.ExpCap - _levelData.Exp).ToString();
			}
		}

		/// <summary>
		/// 顶栏预制体只带了 10 张数字图（ui_lobby_data_LV_num_00..09）分别挂在十位、个位两个
		/// 精灵上，等级曲线 lv_max=100，到 100 级时 Level / 10 下标越界抛异常，把 Init 之后的
		/// 界面刷新全打断。这里把所有下标限制在图集范围内，并在 100 级起把个位精灵克隆一份
		/// 放到十位精灵左侧当作百位（克隆体不序列化，挂在 Level 节点下按名字找回）。
		/// </summary>
		private void UpdateLevelDigits(int level)
		{
			if (level < 0)
			{
				level = 0;
			}
			if (NumSpriteNameList == null || NumSpriteNameList.Length == 0 || _lvDigitInTens == null || _lvDigitInOnes == null)
			{
				return;
			}
			int max = NumSpriteNameList.Length - 1;
			Transform hundreds = _lvDigitInTens.transform.parent.Find("Sprite_bitmap_lvnum_h");
			if (level < 100)
			{
				if (hundreds != null)
				{
					hundreds.gameObject.SetActive(false);
				}
				_lvDigitInTens.spriteName = NumSpriteNameList[Mathf.Min(level / 10, max)];
				_lvDigitInOnes.spriteName = NumSpriteNameList[Mathf.Min(level % 10, max)];
				return;
			}
			if (hundreds == null)
			{
				UISprite created = EnsureHundredsDigit();
				hundreds = (created != null) ? created.transform : null;
			}
			if (hundreds != null)
			{
				hundreds.gameObject.SetActive(true);
				UISprite hundredsSprite = hundreds.GetComponent<UISprite>();
				if (hundredsSprite != null)
				{
					hundredsSprite.spriteName = NumSpriteNameList[Mathf.Min(level / 100, max)];
				}
			}
			_lvDigitInTens.spriteName = NumSpriteNameList[Mathf.Min(level / 10 % 10, max)];
			_lvDigitInOnes.spriteName = NumSpriteNameList[Mathf.Min(level % 10, max)];
		}

		private UISprite EnsureHundredsDigit()
		{
			// 个位精灵是十位精灵的子节点（局部 x=+18.1），克隆它可沿用同一图集、字号与深度，
			// 再挂回十位精灵的父节点（Level），沿十位→个位的间距镜像放到十位左侧。
			// 注意必须先 Instantiate 再无父节点状态下 SetParent(tens.parent, false)：克隆体刚生成时
			// 没有父节点，世界缩放是 1（不是 UI 根节点的缩放）；若用 worldPositionStays=true 挂过去，
			// 会把这个放大几百倍的世界缩放保留下来，数字变成二十多个单位宽（约八千像素）的巨大
			// 四边形糊住整个屏幕。按局部挂载（false）则继承父节点缩放，再改世界坐标定位即可。
			Transform tens = _lvDigitInTens.transform;
			Transform ones = _lvDigitInOnes.transform;
			GameObject clone = UnityEngine.Object.Instantiate(ones.gameObject) as GameObject;
			if (clone == null)
			{
				return null;
			}
			clone.name = "Sprite_bitmap_lvnum_h";
			clone.transform.SetParent(tens.parent, false);
			Vector3 mirrored = new Vector3(tens.position.x + (tens.position.x - ones.position.x), ones.position.y, ones.position.z);
			clone.transform.position = mirrored;
			return clone.GetComponent<UISprite>();
		}

		private void SetCyTestUI()
		{
		}

		private void OnClickCashAdd(GameObject go)
		{
			CommonUtil.LaunchMall();
		}

		private void OnClickMiraAdd(GameObject go)
		{
			CommonUtil.LaunchMall(MallPageType.MIRA);
		}

		private void OnClickCashInfo(GameObject go)
		{
			if (BR.Edition == E_Edition.JAPAN)
			{
				BR.GCorePanelMgr.LaunchPanel("panel_bc_info", PanelControlOption.ActivePanel);
			}
			else
			{
				CommonUtil.LaunchMall();
			}
		}

		private void OnClick_Ap(GameObject go)
		{
			CommonUtil.ShowApPanel();
		}

		private void onClick_IAPMenu(GameObject go)
		{
			SingletonBase<PlayerGacha>.Instance.SendGetValidBoxIDsReq(iap: true);
		}

		private void OpenUserCenter(GameObject go)
		{
			BiliApis.ShowUserCenter();
		}

		private void OpenServiceCenter(GameObject go)
		{
			BiliApis.ShowServiceCenter();
		}

		private void GetGoods(GameObject go)
		{
			CommonUtil.LaunchMall();
		}

		private void Logout(GameObject go)
		{
			BiliApis.AskLogout();
		}

		private void Exit(GameObject go)
		{
			BiliApis.AskExit();
		}

		private void SwitchUser(GameObject go)
		{
			BiliApis.AskSwitchUser();
		}
	}
}
