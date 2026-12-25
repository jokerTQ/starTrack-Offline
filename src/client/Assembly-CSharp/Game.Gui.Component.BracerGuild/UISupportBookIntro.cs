using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Panel;
using Game.Player.Gacha;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UISupportBookIntro : MonoBehaviour
	{
		private const int BOX_BANNER_SLOT_NUMBER = 4;

		private const float UPDATE_SUMMERY_SEC = 10f;

		public Camera bookCamera;

		public UICamera uiCamera;

		[SerializeField]
		private PanelGacha _panelGacha;

		private List<R_DesignGachaBoxRow> _gachaBoxRows;

		[SerializeField]
		private GameObject _token1;

		[SerializeField]
		private UISprite _tokenUISprite1;

		[SerializeField]
		private UILabel _tokenUILabel1;

		[SerializeField]
		private GameObject _token2;

		[SerializeField]
		private UISprite _tokenUISprite2;

		[SerializeField]
		private UILabel _tokenUILabel2;

		[SerializeField]
		private UIScrollView _boxScrollView;

		[SerializeField]
		private UIGrid _boxGrid;

		[SerializeField]
		private List<UIToggle> _boxBanners;

		[SerializeField]
		private List<UISprite> _boxBannersSp;

		[SerializeField]
		private UIToggle _boxBannerToggle;

		private readonly string _cashSpriteName = "ui_lobby_data_gold";

		private readonly string _fpSpriteName = "ui_lobby_data_FP";

		private readonly string _miraSpriteName = "ui_lobby_mira";

		private int _boxRowsIdx;

		private int _gachaType;

		[SerializeField]
		private GameObject _nextPage;

		[SerializeField]
		private GameObject _targetRole;

		[SerializeField]
		private UISprite _summeryRolePicture;

		[SerializeField]
		private UILabel _summeryName;

		[SerializeField]
		private RarityComponent _summeryRarity;

		[SerializeField]
		private UILabel _summeryClass;

		[SerializeField]
		private UISprite _summeryElementIcon;

		[SerializeField]
		private GameObject _summeryClassObj;

		[SerializeField]
		private UILabel _summeryMaxCombat;

		[SerializeField]
		private UILabel _summeryRemaining;

		[SerializeField]
		private GameObject _summeryRemainingObj;

		[SerializeField]
		private List<UIToggle> _summeryToggle;

		[SerializeField]
		private UISupportBookIntroDetail _uiDetail;

		[SerializeField]
		private GameObject _dailyLimitedObj;

		[SerializeField]
		private UILabel _dailyLimitedLabel;

		private bool IsSummeryPage = true;

		private int _summerySlot;

		private List<R_DesignRoleRow> _summeryRoles;

		private GameObject _lastPageObj;

		private float lastUpdateSummeryTime;

		private bool summeryUpdated;

		private UIPlayTween _targetTween;

		[SerializeField]
		private TweenAlpha _giftRoleUiTween;

		[SerializeField]
		private UISupportBookRole _UISupportBookGiftRole;

		public List<R_DesignGachaBoxRow> GachaBoxRows => _gachaBoxRows;

		public int NowGachaBoxId => _gachaBoxRows[_boxRowsIdx].Id;

		public void SetGachaBoxRow(List<R_DesignGachaBoxRow> gachaBoxRows)
		{
			_gachaBoxRows = gachaBoxRows;
			InitGachaBoxInfo();
			UpdateRoleInfo();
		}

		private void Awake()
		{
			lastUpdateSummeryTime = 0f;
			_targetTween = _nextPage.GetComponent<UIPlayTween>();
			_targetTween.resetOnPlay = true;
		}

		private void Update()
		{
			if (!IsSummeryPage || _panelGacha.Step != PanelGacha.GachaShowStatus.Book)
			{
				return;
			}
			float time = Time.time;
			if (time - lastUpdateSummeryTime > 10f)
			{
				if (!summeryUpdated)
				{
					summeryUpdated = true;
					lastUpdateSummeryTime = Time.time;
				}
				else
				{
					AutoNextPage();
				}
			}
		}

		private void OnEnable()
		{
			BR.GSwipeMgr.RegisterSwipeObject(_targetRole, collideWithChild: true);
			BR.GSwipeMgr.SetSwipeEvent(_targetRole, DragGuesture.Right, PreviousPage);
			BR.GSwipeMgr.SetSwipeEvent(_targetRole, DragGuesture.Left, AutoNextPage);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				BR.GSwipeMgr.UnRegisterSwipeObject(_targetRole);
			}
		}

		public void InitGachaBoxInfo()
		{
			ResetGachaBoxInfo();
			for (int i = 0; i < _gachaBoxRows.Count; i++)
			{
				if (i < _boxBanners.Count)
				{
					AtlasUtil.LoadAtlas(_gachaBoxRows[i].BoxCover, _boxBannersSp[i]);
					_boxBanners[i].gameObject.SetGoActive(bActive: true);
				}
				else
				{
					UIToggle uIToggle = (UIToggle)UnityEngine.Object.Instantiate(_boxBannerToggle);
					uIToggle.value = false;
					uIToggle.transform.SetParent(_boxGrid.transform);
					uIToggle.transform.localScale = Vector3.one;
					uIToggle.transform.localPosition = Vector3.zero;
					AtlasUtil.LoadAtlas(_gachaBoxRows[i].BoxCover, uIToggle.GetComponentInChildren<UISprite>());
					uIToggle.gameObject.SetGoActive(bActive: true);
					_boxBanners.Add(uIToggle);
					_boxBannersSp.Add(uIToggle.GetComponentInChildren<UISprite>());
				}
				_boxBanners[i].gameObject.name = i.ToString();
				_boxBannersSp[i].gameObject.name = i.ToString();
				_boxBannersSp[i].GetComponent<UIClickObjName>().DoLeftClick = BannerOnClick;
				_gachaType = _gachaBoxRows[i].GachaType;
			}
			if (GachaBoxRows.Count < _boxBanners.Count)
			{
				int spriteRowID = 1071003;
				for (int j = GachaBoxRows.Count; j < _boxBanners.Count; j++)
				{
					AtlasUtil.LoadAtlas(spriteRowID, _boxBannersSp[j]);
				}
			}
			_boxGrid.Reposition();
			_boxScrollView.ResetPosition();
			SetSelectGachaBoxID();
		}

		private void ResetGachaBoxInfo()
		{
			for (int i = 0; i < _boxBanners.Count; i++)
			{
				_boxBanners[i].gameObject.name = i.ToString();
				_boxBannersSp[i].gameObject.name = i.ToString();
				if (i >= 4)
				{
					_boxBanners[i].gameObject.SetGoActive(bActive: false);
				}
				else
				{
					_boxBanners[i].gameObject.SetGoActive(bActive: true);
				}
			}
			_boxRowsIdx = 0;
			_boxBanners[_boxRowsIdx].value = true;
		}

		private void BannerOnClick(string name)
		{
			if (!_panelGacha.OpenSpTicketUI)
			{
				int num = Convert.ToInt32(name);
				if (num >= 0 && _gachaBoxRows.Count > num)
				{
					_boxRowsIdx = num;
					_boxBanners[num].value = true;
					UpdateRoleInfo();
				}
				_panelGacha.uiSupportBookCtrl.PlayShowGachaButton(forward: true);
			}
		}

		private void SetSelectGachaBoxID()
		{
			if (_gachaBoxRows.Count == 0)
			{
				_panelGacha.ClearBook(_gachaType);
				_panelGacha.OnPrevious();
			}
			else if (_gachaBoxRows[_boxRowsIdx].IsAvailable())
			{
				BR.GCorePanelMgr.GetPanel<PanelGacha>().SetLastSelectGachaBoxID(_gachaBoxRows[_boxRowsIdx].Id);
			}
		}

		public void UpdateToken()
		{
			int id = _gachaBoxRows[_boxRowsIdx].Id;
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(id);
			int gachaMethod = row.GachaMethod;
			int priceType = RTDesignUtil.GachaMethodForm.GetRow(gachaMethod).PriceType;
			bool isHide = row.PregachaVersion != 0 && SingletonBase<PlayerGacha>.Instance.PayPregachaType == PayPregachaType.Cash;
			SetToken1Sprite(priceType, isHide);
			gachaMethod = row.GachaMethod2;
			priceType = 0;
			if (gachaMethod != 0)
			{
				priceType = RTDesignUtil.GachaMethodForm.GetRow(gachaMethod).PriceType;
			}
			SetToken2Sprite(priceType, isHide);
		}

		private void SetToken1Sprite(int priceType, bool isHide = false)
		{
			_token1.SetGoActive(!isHide);
			_tokenUILabel1.text = SingletonBase<PlayerGacha>.Instance.GetGachaPriceNumber(_gachaBoxRows[_boxRowsIdx].Id).ToString();
			string pathWithFileName = string.Format("{0}/{1}", "ui_commons", "main_base2");
			switch (priceType)
			{
			case -5:
			case -4:
			case -1:
				AtlasUtil.LoadAtlas(pathWithFileName, _cashSpriteName, _tokenUISprite1, LoadAtlasOptions.MakePixelPerfect);
				break;
			case -2:
			{
				int icon2 = RTDesignUtil.ItemForm.GetRow(121).Icon;
				AtlasUtil.LoadAtlas(icon2, _tokenUISprite1, LoadAtlasOptions.MakePixelPerfect);
				break;
			}
			case -3:
				AtlasUtil.LoadAtlas(pathWithFileName, _fpSpriteName, _tokenUISprite1, LoadAtlasOptions.MakePixelPerfect);
				break;
			case -6:
				AtlasUtil.LoadAtlas(pathWithFileName, _miraSpriteName, _tokenUISprite1, LoadAtlasOptions.MakePixelPerfect);
				break;
			default:
			{
				int icon = RTDesignUtil.ItemForm.GetRow(priceType).Icon;
				AtlasUtil.LoadAtlas(icon, _tokenUISprite1, LoadAtlasOptions.MakePixelPerfect);
				break;
			}
			}
		}

		private void SetToken2Sprite(int priceType, bool isHide = false)
		{
			if (priceType == 0)
			{
				_token2.SetGoActive(bActive: false);
				return;
			}
			_token2.SetGoActive(!isHide);
			_tokenUILabel2.text = SingletonBase<PlayerGacha>.Instance.GetGachaPriceNumber(_gachaBoxRows[_boxRowsIdx].Id, method1: false).ToString();
			string pathWithFileName = string.Format("{0}/{1}", "ui_commons", "main_base2");
			switch (priceType)
			{
			case -5:
			case -4:
			case -1:
				AtlasUtil.LoadAtlas(pathWithFileName, _cashSpriteName, _tokenUISprite2, LoadAtlasOptions.MakePixelPerfect);
				break;
			case -2:
			{
				int icon2 = RTDesignUtil.ItemForm.GetRow(121).Icon;
				AtlasUtil.LoadAtlas(icon2, _tokenUISprite2, LoadAtlasOptions.MakePixelPerfect);
				break;
			}
			case -3:
				AtlasUtil.LoadAtlas(pathWithFileName, _fpSpriteName, _tokenUISprite2, LoadAtlasOptions.MakePixelPerfect);
				break;
			case -6:
				AtlasUtil.LoadAtlas(pathWithFileName, _miraSpriteName, _tokenUISprite1, LoadAtlasOptions.MakePixelPerfect);
				break;
			default:
			{
				int icon = RTDesignUtil.ItemForm.GetRow(priceType).Icon;
				AtlasUtil.LoadAtlas(icon, _tokenUISprite2, LoadAtlasOptions.MakePixelPerfect);
				break;
			}
			}
		}

		public void UpdateRoleInfo()
		{
			SetSelectGachaBoxID();
			InitSummeryRole(_boxRowsIdx);
			UpdateSummeryInfo(_summerySlot);
			if (_gachaBoxRows.Count > _boxRowsIdx)
			{
				int boxReserveRoleNumber = SingletonBase<PlayerGacha>.Instance.GetBoxReserveRoleNumber(_gachaBoxRows[_boxRowsIdx].Id);
				if (boxReserveRoleNumber <= 0)
				{
					GiftRole();
				}
			}
		}

		private void InitSummeryRole(int boxRowsIdx)
		{
			if (_summeryRoles == null)
			{
				_summeryRoles = new List<R_DesignRoleRow>();
			}
			else
			{
				_summeryRoles.Clear();
			}
			if (_gachaBoxRows.Count <= boxRowsIdx)
			{
				return;
			}
			int[] gachaTarget = _gachaBoxRows[boxRowsIdx].GachaTarget;
			for (int i = 0; i < gachaTarget.Length; i++)
			{
				if (gachaTarget[i] != 0 && SingletonBase<PlayerGacha>.Instance.GetReserveRoleNumber(_gachaBoxRows[_boxRowsIdx].Id, gachaTarget[i]) >= 0)
				{
					_summeryRoles.Add(RTDesignUtil.RoleForm.GetRow(gachaTarget[i]));
				}
			}
			SetSummeryToggle(0);
			UpdateSummeryInfo(0);
			for (int j = 0; j < _summeryToggle.Count; j++)
			{
				if (j < _summeryRoles.Count)
				{
					_summeryToggle[j].name = j.ToString();
					_summeryToggle[j].gameObject.SetGoActive(bActive: true);
					_summeryToggle[j].GetComponent<UIClickObjName>().DoLeftClick = OnPage;
				}
				else
				{
					_summeryToggle[j].gameObject.SetGoActive(bActive: false);
				}
			}
		}

		private void UpdateSummeryInfo(int slotId)
		{
			_dailyLimitedObj.SetGoActive(bActive: false);
			if (_summeryRoles.Count <= slotId)
			{
				return;
			}
			R_DesignRoleRow r_DesignRoleRow = _summeryRoles[slotId];
			RoleData roleData = SingletonBase<PlayerRole>.Instance.CreateDummyRole(r_DesignRoleRow.Id, 1);
			if (_summeryRarity != null)
			{
				_summeryRarity.SetRarity(roleData);
			}
			_summeryRolePicture.spriteName = null;
			int[] gachaTargetPic = RTDesignUtil.GachaBoxForm.GetRow(NowGachaBoxId).GachaTargetPic;
			if (gachaTargetPic[slotId] != 0)
			{
				AtlasUtil.LoadAtlas(gachaTargetPic[slotId], _summeryRolePicture, LoadAtlasOptions.None, PictureNotifyFinish);
			}
			else
			{
				AtlasUtil.LoadAtlas(roleData.CharGachaCard, _summeryRolePicture, LoadAtlasOptions.None, PictureNotifyFinish);
			}
			_summeryName.text = roleData.Name;
			if (_summeryElementIcon != null)
			{
				CommonUtil.SetElementSprite(_summeryElementIcon, roleData.Element);
				_summeryElementIcon.gameObject.SetGoActive(bActive: true);
			}
			if (_summeryClass != null)
			{
				_summeryClass.text = CommonUtil.GetRoleClassTextString(roleData.Class);
			}
			int[] gachaTargetInfo = RTDesignUtil.GachaBoxForm.GetRow(NowGachaBoxId).GachaTargetInfo;
			if (gachaTargetInfo[slotId] != 0)
			{
				if (_summeryRarity != null)
				{
					_summeryRarity.gameObject.SetGoActive(bActive: true);
				}
				if (_summeryClassObj != null)
				{
					_summeryClassObj.SetGoActive(bActive: true);
				}
			}
			else
			{
				if (_summeryRarity != null)
				{
					_summeryRarity.gameObject.SetGoActive(bActive: false);
				}
				if (_summeryClassObj != null)
				{
					_summeryClassObj.SetGoActive(bActive: false);
				}
			}
			int maxRankId = RTDesignUtil.RoleForm.GetMaxRankId(r_DesignRoleRow.Id);
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(maxRankId);
			R_DesignLevelRow row2 = RTDesignUtil.LevelForm.GetRow(row.LevelGroup);
			roleData = SingletonBase<PlayerRole>.Instance.CreateDummyRole(row.Id, row2.LvMax);
			_summeryMaxCombat.text = roleData.GetRoleScore().ToString();
			int reserveRoleNumber = SingletonBase<PlayerGacha>.Instance.GetReserveRoleNumber(_gachaBoxRows[_boxRowsIdx].Id, r_DesignRoleRow.Id);
			if (reserveRoleNumber >= 0)
			{
				_summeryRemaining.text = reserveRoleNumber.ToString();
				_summeryRolePicture.color = Color.white;
			}
			else
			{
				_summeryRemaining.text = "--";
				_summeryRolePicture.color = Color.black;
			}
			if (_summeryRemainingObj != null)
			{
				if (SingletonBase<PlayerGacha>.Instance.IsProbabilityBox(_gachaBoxRows[_boxRowsIdx].Id))
				{
					_summeryRemainingObj.SetGoActive(bActive: false);
				}
				else
				{
					_summeryRemainingObj.SetGoActive(bActive: true);
				}
			}
			SetDailyLimitedUI();
		}

		private void SetDailyLimitedUI()
		{
			_dailyLimitedObj.SetGoActive(bActive: true);
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(NowGachaBoxId);
			if (!row.IsAvailable())
			{
				Debug.LogError($"Design is null, boxID = {NowGachaBoxId}");
				_dailyLimitedObj.SetGoActive(bActive: false);
			}
			else if (row.DailyLimited == 0)
			{
				_dailyLimitedObj.SetGoActive(bActive: false);
			}
			else
			{
				int num = row.DailyLimited - SingletonBase<PlayerGacha>.Instance.GetGachaNowTimes(NowGachaBoxId);
				_dailyLimitedLabel.text = string.Format(CommonUtil.GetText(200002776), num.ToString());
			}
		}

		private void UpdateDetailInfo(int boxRowsIdx)
		{
			_uiDetail.SetLastOneData(_gachaBoxRows[boxRowsIdx].Id);
			_uiDetail.SetData(SingletonBase<PlayerGacha>.Instance.GetBoxRoleList(_gachaBoxRows[boxRowsIdx].Id));
			_uiDetail.SetReserveRoleNumber(_gachaBoxRows[boxRowsIdx].Id);
		}

		private void PictureNotifyFinish(UISprite uiSprite)
		{
			uiSprite.MakePixelPerfect();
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

		private void SetSummeryToggle(int number)
		{
			_summerySlot = number;
			_summeryToggle[number].value = true;
			_summeryToggle[number].gameObject.SetGoActive(bActive: true);
		}

		public void ShowResetMsg()
		{
			BR.GSceneMgr.ShowConfirmCacelMsg(1177, ConfirmResetBox, null, UnitSettingOption.TextFormatParam(SingletonBase<PlayerGacha>.Instance.GetResetCost(NowGachaBoxId).ToString(), CommonUtil.GetText(1000)));
		}

		private void ConfirmResetBox(UnitSettingOption[] settingOption)
		{
			int id = _gachaBoxRows[_boxRowsIdx].Id;
			SingletonBase<PlayerGacha>.Instance.SendResetBoxReq(id);
		}

		public void ResetBoxComplete(GachaEvent e)
		{
			if (e.Errno == GachaErrno.Success)
			{
				UpdateRoleInfo();
				BR.GSceneMgr.ShowConfirmMsg(1178, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		public void OpenSummeryPage()
		{
			IsSummeryPage = true;
			ResetUpdateSummeryTime();
			_uiDetail.gameObject.SetGoActive(bActive: false);
			_panelGacha.uiSupportBookCtrl.GetLastUISupportBook().SetPaperClip(active: true);
			_targetRole.SetGoActive(bActive: true);
			SetSummeryToggle(0);
			UpdateSummeryInfo(_summerySlot);
		}

		public void CloseUIDetail()
		{
			bookCamera.enabled = true;
			uiCamera.enabled = true;
			_panelGacha.IsBoxInfoShow = false;
			OpenSummeryPage();
		}

		public void OpenDetailPage()
		{
			IsSummeryPage = false;
			_uiDetail.gameObject.SetGoActive(bActive: true);
			UpdateDetailInfo(_boxRowsIdx);
			_targetRole.SetGoActive(bActive: false);
			_panelGacha.uiSupportBookCtrl.GetLastUISupportBook().SetPaperClip(active: false);
		}

		private void ResetUpdateSummeryTime()
		{
			lastUpdateSummeryTime = Time.time;
		}

		private void OnPage(string name)
		{
			int num = Convert.ToInt32(name);
			if (num != _summerySlot)
			{
				_summerySlot = num;
				NextPageFx(_targetRole);
				_summeryToggle[_summerySlot].value = true;
			}
			ResetUpdateSummeryTime();
		}

		private void AutoNextPage()
		{
			if (_gachaBoxRows.Count != 0 && _summeryRoles != null)
			{
				int num = _summerySlot + 1;
				if (num >= _summeryRoles.Count)
				{
					num %= _summeryRoles.Count;
				}
				OnPage(num.ToString());
			}
		}

		public void OnPageEnd()
		{
			if (_lastPageObj != null)
			{
				UnityEngine.Object.Destroy(_lastPageObj);
			}
		}

		private void PreviousPage()
		{
			if (_summeryRoles != null)
			{
				int num = _summerySlot - 1;
				if (num < 0)
				{
					num = _summeryRoles.Count - 1;
				}
				OnPage(num.ToString());
			}
		}

		private void NextPageFx(GameObject Obj)
		{
			if (_lastPageObj != null)
			{
				UnityEngine.Object.Destroy(_lastPageObj);
			}
			_lastPageObj = (GameObject)UnityEngine.Object.Instantiate(Obj);
			_lastPageObj.transform.SetParent(_nextPage.transform);
			_lastPageObj.transform.localPosition = Vector3.zero;
			_lastPageObj.transform.localEulerAngles = Vector3.zero;
			_lastPageObj.transform.localScale = Vector3.one;
			UIPanel[] componentsInChildren = _lastPageObj.GetComponentsInChildren<UIPanel>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].depth += 10;
			}
			UpdateSummeryInfo(_summerySlot);
			_targetTween.Play(forward: true);
		}

		public void GiftRole()
		{
			if (_gachaBoxRows[_boxRowsIdx].LastOne != 0)
			{
				SingletonBase<PlayerGacha>.Instance.SendLastOneReq(_gachaBoxRows[_boxRowsIdx].Id);
			}
		}

		public void GetLastOneRole(GachaEvent e)
		{
			for (int i = 0; i < e.RoleIds.Count; i++)
			{
				R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(e.RoleIds[i]);
				R_DesignLevelRow row2 = RTDesignUtil.LevelForm.GetRow(row.LevelGroup);
				_UISupportBookGiftRole.SetHeadData(SingletonBase<PlayerRole>.Instance.CreateDummyRole(row.Id, row2.LvMin));
				_giftRoleUiTween.Play(forward: true);
			}
		}

		public void OnClickGiftRole()
		{
			_giftRoleUiTween.Play(forward: false);
			UpdateRoleInfo();
		}
	}
}
