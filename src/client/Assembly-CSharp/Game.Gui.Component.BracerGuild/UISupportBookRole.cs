using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Panel;
using Game.Player.Gacha;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UISupportBookRole : UIPageViewItemBase<RoleData>
	{
		private const int _NON_INDEX_VALUE = -1;

		[SerializeField]
		private UISprite _picture;

		[SerializeField]
		private UILabel _name;

		[SerializeField]
		private RarityComponent _rarity;

		[SerializeField]
		private UILabel _countTitle;

		[SerializeField]
		private UILabel _count;

		[SerializeField]
		private UILabel _class;

		[SerializeField]
		private UISprite _elementIcon;

		[SerializeField]
		private GameObject _notOpen;

		[SerializeField]
		private UILabel _lastOne;

		[SerializeField]
		private GameObject _legend;

		private bool _roleInfo;

		private bool _closed;

		private TweenAlpha _tweenAlpha;

		private TweenScale _tweenScale;

		private int _fxSrID = -1;

		private int _fxSSrID = -1;

		private static List<GameObject> _fxSRPool = new List<GameObject>();

		private static List<GameObject> _fxSSRPool = new List<GameObject>();

		private static GameObject _fxSr;

		private static GameObject _fxSSr;

		private static Transform _poolRoot;

		private void Awake()
		{
			_tweenAlpha = GetComponent<TweenAlpha>();
			_tweenScale = GetComponent<TweenScale>();
			if (_tweenScale != null)
			{
				_tweenScale.AddOnFinished(SetFx);
			}
		}

		public override void OnSetData()
		{
			_rarity.gameObject.SetGoActive(bActive: true);
			int portrait = Data.Portrait256;
			_closed = false;
			AtlasUtil.LoadAtlas(portrait, _picture, LoadAtlasOptions.ClearSpriteAtlas, PictureNotifyFinish);
		}

		public void SetHeadData(RoleData data)
		{
			Data = data;
			_rarity.gameObject.SetGoActive(bActive: true);
			_closed = false;
			AtlasUtil.LoadAtlas(Data.Portrait110, _picture, LoadAtlasOptions.ClearSpriteAtlas, PictureNotifyFinish);
		}

		private void PictureNotifyFinish(UISprite uiSprite)
		{
			uiSprite.MakePixelPerfect();
			SetRoleInfo();
			if (_closed)
			{
				OnCancelData();
			}
		}

		private void SetRoleInfo()
		{
			if (_name != null)
			{
				_name.text = Data.Name;
			}
			GetComponent<UIButton>().isEnabled = true;
			int lastGachaBoxID = BR.GCorePanelMgr.GetPanel<PanelGacha>().LastGachaBoxID;
			int reserveRoleNumber = SingletonBase<PlayerGacha>.Instance.GetReserveRoleNumber(lastGachaBoxID, Data.id);
			if (_rarity != null)
			{
				_rarity.SetRarity(Data);
			}
			if (_legend != null && Data.Rank == RoleRank.LE)
			{
				_legend.SetGoActive(bActive: true);
			}
			else
			{
				_legend.SetGoActive(bActive: false);
			}
			if (_elementIcon != null)
			{
				CommonUtil.SetElementSprite(_elementIcon, Data.Element);
				_elementIcon.gameObject.SetGoActive(bActive: true);
			}
			if (_class != null)
			{
				_class.text = CommonUtil.GetRoleClassTextString(Data.Class);
				_class.gameObject.SetGoActive(bActive: true);
			}
			if (_lastOne != null)
			{
				_lastOne.gameObject.SetGoActive(bActive: false);
			}
			if (SingletonBase<PlayerGacha>.Instance.IsProbabilityBox(lastGachaBoxID))
			{
				if (_countTitle != null)
				{
					_countTitle.text = CommonUtil.GetText(200002716);
					_countTitle.gameObject.SetGoActive(bActive: true);
				}
				if (_count != null)
				{
					int roleRarity = SingletonBase<PlayerGacha>.Instance.GetRoleRarity(lastGachaBoxID, Data.id);
					float boxRarityProbability = SingletonBase<PlayerGacha>.Instance.GetBoxRarityProbability(lastGachaBoxID, roleRarity);
					float boxRoleProbability = SingletonBase<PlayerGacha>.Instance.GetBoxRoleProbability(lastGachaBoxID, Data.id);
					float num = boxRarityProbability * boxRoleProbability;
					_count.text = $"{num:0.00%}";
					_count.gameObject.SetGoActive(bActive: true);
				}
			}
			else
			{
				if (_countTitle != null)
				{
					_countTitle.text = CommonUtil.GetText(200002721);
					_countTitle.gameObject.SetGoActive(bActive: true);
				}
				if (_count != null)
				{
					_count.text = $"{reserveRoleNumber}/{SingletonBase<PlayerGacha>.Instance.GetTotalRoleNumber(lastGachaBoxID, Data.id)}";
					_count.gameObject.SetGoActive(bActive: true);
				}
				if (_lastOne != null)
				{
					int lastOne = RTDesignUtil.GachaBoxForm.GetRow(lastGachaBoxID).LastOne;
					if (Data.id == lastOne)
					{
						_countTitle.gameObject.SetGoActive(bActive: false);
						_count.gameObject.SetGoActive(bActive: false);
						_lastOne.gameObject.SetGoActive(bActive: true);
					}
				}
			}
			if (reserveRoleNumber >= 0)
			{
				_picture.color = Color.white;
				_roleInfo = true;
				if (_notOpen != null)
				{
					_notOpen.SetGoActive(bActive: false);
				}
			}
			else
			{
				CloseRoleInfo();
				_roleInfo = false;
				if (_notOpen != null)
				{
					_notOpen.SetGoActive(bActive: true);
				}
			}
		}

		public void RoleInfoPlayForward()
		{
			base.gameObject.SetGoActive(bActive: true);
			_tweenAlpha.PlayForward();
			if ((bool)_tweenScale)
			{
				_tweenScale.ResetToBeginning();
				_tweenScale.PlayForward();
			}
		}

		public void RoleInfoPlayReverse()
		{
			base.gameObject.SetGoActive(bActive: true);
			_tweenAlpha.PlayReverse();
			ClearAllFx();
		}

		public override void OnCancelData()
		{
			_picture.gameObject.SetGoActive(bActive: false);
			_rarity.gameObject.SetGoActive(bActive: false);
			_legend.SetGoActive(bActive: false);
			GetComponent<UIButton>().isEnabled = false;
			CloseRoleInfo();
			_closed = true;
		}

		private void CloseRoleInfo()
		{
			if (_name != null)
			{
				_name.text = "------";
			}
			if (_count != null)
			{
				_count.text = "--/--";
			}
			_picture.color = Color.black;
			if (_elementIcon != null)
			{
				_elementIcon.gameObject.SetGoActive(bActive: false);
			}
			if (_class != null)
			{
				_class.gameObject.SetGoActive(bActive: false);
			}
		}

		private string GetRaritySpriteName(int rarity)
		{
			switch (rarity)
			{
			case 1:
				return "ui_common_icon_rarity_n";
			case 2:
				return "ui_common_icon_rarity_hn";
			case 3:
				return "ui_common_icon_rarity_r";
			case 4:
				return "ui_common_icon_rarity_sr";
			case 5:
				return "ui_common_icon_rarity_ssr";
			case 6:
				return "ui_common_icon_rarity_ur";
			case 7:
				return "ui_common_icon_rarity_le";
			default:
				return string.Empty;
			}
		}

		private void OnPanelCharInfoClose()
		{
			PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
			if (panel != null)
			{
				panel.transform.localPosition = Vector3.zero;
				panel.transform.localScale = Vector3.one;
			}
		}

		private void SetBeforeEnablePanelCharInfo()
		{
			PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
			panel.SetRole(Data, DisplayType.Gacha);
			panel.OnClosePanel = OnPanelCharInfoClose;
		}

		private void SetAfterEnablePanelCharInfo()
		{
			PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
			BR.GPanelMgr.PushReturnEvent(panel.ClosePanel, panel);
		}

		private void SetFx()
		{
			if (Data.Rarity < 4)
			{
				ClearSrFx();
				ClearSSrFx();
			}
			else if (Data.Rarity == 4)
			{
				AddSrFx();
				ClearSSrFx();
			}
			else if (Data.Rarity >= 5)
			{
				ClearSrFx();
				AddSSrFx();
			}
		}

		private void ClearAllFx()
		{
			ClearSrFx();
			ClearSSrFx();
		}

		private void AddSrFx()
		{
			_fxSrID = GetFxSrRes(_fxSrID, out var go);
			if ((bool)go)
			{
				go.transform.SetParent(base.transform, worldPositionStays: false);
			}
		}

		private void ClearSrFx()
		{
			ReturnFxSrRes(_fxSrID);
			_fxSrID = -1;
		}

		private void AddSSrFx()
		{
			_fxSSrID = GetFxSSrRes(_fxSSrID, out var go);
			if ((bool)go)
			{
				go.transform.SetParent(base.transform, worldPositionStays: false);
			}
		}

		private void ClearSSrFx()
		{
			ReturnFxSSrRes(_fxSSrID);
			_fxSSrID = -1;
		}

		private void OnClick()
		{
			if (_roleInfo)
			{
				PanelUtil.CheckLaunchPanelBeforeDo("panel_charinfo", PanelAnchor.Center, PanelControlOption.ActivePanel, SetBeforeEnablePanelCharInfo, SetAfterEnablePanelCharInfo);
				return;
			}
			int roleUnlockMsgId = SingletonBase<PlayerGacha>.Instance.GetRoleUnlockMsgId(BR.GCorePanelMgr.GetPanel<PanelGacha>().LastGachaBoxID, Data.id);
			if (roleUnlockMsgId != 0)
			{
				BR.GSceneMgr.ShowConfirmMsg(roleUnlockMsgId, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		public static void SetFxRes(GameObject fxSr, GameObject fxSSr, Transform poolRoot)
		{
			_fxSr = fxSr;
			_fxSSr = fxSSr;
			_poolRoot = poolRoot;
		}

		protected static int GetFxSrRes(int id, out GameObject go)
		{
			return GetFxRes(_fxSRPool, _fxSr, id, out go);
		}

		protected static void ReturnFxSrRes(int id)
		{
			ReturnFxRes(_fxSRPool, id);
		}

		protected static int GetFxSSrRes(int id, out GameObject go)
		{
			return GetFxRes(_fxSSRPool, _fxSSr, id, out go);
		}

		protected static void ReturnFxSSrRes(int id)
		{
			ReturnFxRes(_fxSSRPool, id);
		}

		public static void ClearAllFxRes()
		{
			_fxSr = null;
			_fxSSr = null;
			_poolRoot = null;
			for (int i = 0; i < _fxSRPool.Count; i++)
			{
				if ((bool)_fxSRPool[i])
				{
					UnityEngine.Object.Destroy(_fxSRPool[i]);
				}
			}
			_fxSRPool.Clear();
			for (int j = 0; j < _fxSSRPool.Count; j++)
			{
				if ((bool)_fxSSRPool[j])
				{
					UnityEngine.Object.Destroy(_fxSSRPool[j]);
				}
			}
			_fxSSRPool.Clear();
		}

		private static int GetFxRes(List<GameObject> pool, GameObject template, int id, out GameObject go)
		{
			if (id >= 0 && id < pool.Count)
			{
				go = pool[id];
				return id;
			}
			for (int i = 0; i < pool.Count; i++)
			{
				if (pool[i].transform.parent == _poolRoot)
				{
					go = pool[i];
					return i;
				}
			}
			if ((bool)template)
			{
				go = UnityEngine.Object.Instantiate(template) as GameObject;
				pool.Add(go);
				return pool.Count - 1;
			}
			go = null;
			return -1;
		}

		private static void ReturnFxRes(List<GameObject> pool, int id)
		{
			if (id >= 0 && id < pool.Count)
			{
				pool[id].transform.SetParent(_poolRoot, worldPositionStays: false);
			}
		}
	}
}
