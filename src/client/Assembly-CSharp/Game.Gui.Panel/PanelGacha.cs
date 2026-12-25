#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Defines;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.BracerGuild;
using Game.Gui.Component.Common;
using Game.Item;
using Game.Player.Currency;
using Game.Player.Gacha;
using Game.Player.LoginBonus;
using Game.Player.Role;
using Game.Player.RoleShop;
using Game.Res;
using Game.Res.Audio;
using Game.Utility;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelGacha : PanelBase
	{
		public enum GachaShowStatus
		{
			Lobby,
			Book,
			Gacha,
			SpTicketUI
		}

		private static PanelGacha _instance;

		private static ResAgent _fTmpAgent;

		private ResAgent _fResAgent;

		public UIGachaLetterCtrl uiGachaLetterCtrl;

		public UISupportBookCtrl uiSupportBookCtrl;

		public UISupportBookIntro uiSupportBookIntro;

		public UIGachaLotteryButton creditMultiple;

		public UIGachaLotteryButton creditSingle;

		public UIGachaLotteryButton otherMultiple;

		public UIGachaLotteryButton otherSingle;

		public UIGachaLotteryButton againMultiple;

		public UIGachaLotteryButton againSingle;

		public UIGachaLotteryButton spTicketHigh;

		public UIGachaLotteryButton spTicketLow;

		public UIGachaLotteryButton spTicketNormal;

		[SerializeField]
		private UIPlayTween _ptBackButtonGoIn;

		[SerializeField]
		private UIPlayTween _ptReturnButton;

		[SerializeField]
		private UIPlayTween _ptBookGoOut;

		[SerializeField]
		private UIPlayTween _tipGoIn;

		[SerializeField]
		private UIClick _resetBtn;

		[SerializeField]
		private UILabel _resetCost;

		[SerializeField]
		private UISprite _resetBg;

		[SerializeField]
		private UIClick _boxRolesInfoBtn;

		[SerializeField]
		private UIClick _precautionsBtn;

		[SerializeField]
		private UILabel _batchBonus;

		[SerializeField]
		private UILabel _roleBonus;

		[SerializeField]
		private GameObject _batchBonusObj;

		[SerializeField]
		private GameObject _roleBonusObj;

		[SerializeField]
		private GameObject _precautionsObj;

		[SerializeField]
		private UIButton _skipBtn;

		[SerializeField]
		private GameObject spTicketBg;

		[SerializeField]
		private UIClick spTicketMask;

		[SerializeField]
		private UIButton _btnDraft;

		[SerializeField]
		private GameObject _notifierDraft;

		[SerializeField]
		private GameObject _shiningDraft;

		[SerializeField]
		private UIRecruit _uiRecruit;

		private bool isAgainBtn = true;

		public List<string> tempRoleUids;

		public bool IsPrecautionShow;

		public bool IsBoxInfoShow;

		private bool _lockButton;

		public bool GachaAgain;

		public bool PreGachaFinish;

		private int _lastSelectGachaBoxID;

		private Dictionary<int, List<int>> _sortBoxsID;

		private GachaShowStatus _step;

		private GachaShowStatus _lastStep;

		public Dictionary<string, Texture2D> celebrationTextures = new Dictionary<string, Texture2D>();

		private Queue<ItemStruct> _batchBonusLogQueue = new Queue<ItemStruct>();

		private Queue<ItemStruct> _roleBonusLogQueue = new Queue<ItemStruct>();

		private bool _autoExit;

		private Action _exitCallBack;

		public bool OpenSpTicketUI;

		private Vector3 OpenSpTicketUiPosInBook = Vector3.zero;

		private Vector3 OpenSpTicketUiPosInGacha = Vector3.zero;

		private Dictionary<int, UIPlayTween> _audioTweens;

		private readonly int _gachaBgm = 50;

		private readonly int _tweenBonusLog = 105;

		private readonly int _tweenBatchBonusLog = 106;

		private readonly int _3dCameraPosX = 5000;

		private bool _needHideAgainButtonOnce;

		public static ResAgent FTmpAgent
		{
			get
			{
				return _fTmpAgent;
			}
			set
			{
				if ((bool)_instance)
				{
					_instance.ResAgent = value;
					_fTmpAgent = null;
				}
				else
				{
					_fTmpAgent = value;
				}
			}
		}

		public ResAgent ResAgent
		{
			get
			{
				if (_fResAgent == null && _fTmpAgent != null)
				{
					_fResAgent = _fTmpAgent;
				}
				return _fResAgent;
			}
			set
			{
				_fResAgent = value;
			}
		}

		public int LastGachaBoxID => _lastSelectGachaBoxID;

		public bool GetLockButton => _lockButton;

		public GachaShowStatus Step => _step;

		public UIPanel uiPanel { get; private set; }

		public static void ClearStaticRef()
		{
			_fTmpAgent = null;
		}

		private void InitUiTweens()
		{
			if (_audioTweens != null)
			{
				return;
			}
			_audioTweens = new Dictionary<int, UIPlayTween>();
			UIPlayTween[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIPlayTween>();
			foreach (UIPlayTween uIPlayTween in componentsInChildren)
			{
				if (!_audioTweens.ContainsKey(uIPlayTween.tweenGroup))
				{
					if (uIPlayTween.tweenGroup == _tweenBonusLog || uIPlayTween.tweenGroup == _tweenBatchBonusLog)
					{
						uIPlayTween.resetOnPlay = true;
					}
					else
					{
						uIPlayTween.resetOnPlay = false;
					}
					uIPlayTween.resetIfDisabled = true;
					_audioTweens[uIPlayTween.tweenGroup] = uIPlayTween;
				}
			}
		}

		public void PlayAudio(int tweenGroup)
		{
			if (_audioTweens.ContainsKey(tweenGroup))
			{
				_audioTweens[tweenGroup].Play(forward: true);
			}
		}

		public void StopAudio(int tweenGroup)
		{
			if (_audioTweens.ContainsKey(tweenGroup))
			{
				_audioTweens[tweenGroup].Stop();
			}
		}

		public void PlayBonusLog(bool forward)
		{
			if (_audioTweens.ContainsKey(_tweenBonusLog))
			{
				_audioTweens[_tweenBonusLog].resetOnPlay = true;
				_audioTweens[_tweenBonusLog].Play(forward);
			}
		}

		public void PlayBatchBonusLog(bool forward)
		{
			if (_audioTweens.ContainsKey(_tweenBatchBonusLog))
			{
				_audioTweens[_tweenBatchBonusLog].resetOnPlay = true;
				_audioTweens[_tweenBatchBonusLog].Play(forward);
			}
		}

		public void SetStep(GachaShowStatus step)
		{
			_step = step;
			RefreshShowDraftBtn();
		}

		public GachaShowStatus GetLastStep()
		{
			return _lastStep;
		}

		public void SetLastStep(GachaShowStatus lastStep)
		{
			_lastStep = lastStep;
		}

		public void StartPanel()
		{
			SetBgm();
			SingletonBase<PlayerGacha>.Instance.SendGetValidBoxIDsReq();
			BR.GPanelMgr.RegPureNeedShow("Gacha");
		}

		public void ClearBook(int bookType)
		{
			if (_sortBoxsID.ContainsKey(bookType))
			{
				_sortBoxsID[bookType].Clear();
			}
		}

		public void OpenGemBook()
		{
			OpenBook(UISupportBookCtrl.BookType.Gem);
			_tipGoIn.Play(forward: false);
		}

		public void OpenBook(UISupportBookCtrl.BookType bookType)
		{
			uiSupportBookCtrl.SetOpenBook(bookType);
		}

		public void SetLastSelectGachaBoxID(int gachaBoxID)
		{
			_lastSelectGachaBoxID = gachaBoxID;
			SetLotteryButton(gachaBoxID);
			SetResetButton(gachaBoxID);
		}

		public void SetBookIntroData(UISupportBookCtrl.BookType bookType)
		{
			if (_sortBoxsID != null)
			{
				int num = Convert.ToInt32(bookType);
				if (!_sortBoxsID.ContainsKey(num))
				{
					Log.Debug("Gacha Box No bookType: " + num);
					return;
				}
				List<R_DesignGachaBoxRow> list = new List<R_DesignGachaBoxRow>();
				List<int> list2 = _sortBoxsID[num];
				for (int i = 0; i < list2.Count; i++)
				{
					if ((!SingletonBase<PlayerGacha>.Instance.IsLimitedBoxFull(list2[i]) || SingletonBase<PlayerGacha>.Instance.GetResetCost(list2[i]) > 0) && !SingletonBase<PlayerGacha>.Instance.IsBoxPregachaed(list2[i]))
					{
						list.Add(RTDesignUtil.GachaBoxForm.GetRow(list2[i]));
					}
				}
				uiSupportBookIntro.SetGachaBoxRow(list);
			}
			else
			{
				Log.Debug("Gacha Box No Data");
			}
		}

		public void ExitGacha(Action callBack)
		{
			_autoExit = true;
			_exitCallBack = delegate
			{
				if (callBack != null)
				{
					callBack();
				}
			};
			OnPrevious();
		}

		public void ExitGacha(Action callBack, int mallID)
		{
			_autoExit = true;
			_exitCallBack = delegate
			{
				if (mallID != 0)
				{
					CommonUtil.LaunchMall(MallPageType.NONE, bIsDupOpen: false, mallID);
				}
				if (callBack != null)
				{
					callBack();
				}
			};
			OnPrevious();
		}

		public void ExitGacha(Action callBack, MallPageType mallType)
		{
			_autoExit = true;
			_exitCallBack = delegate
			{
				if (callBack != null)
				{
					callBack();
				}
				if (mallType != MallPageType.NONE)
				{
					CommonUtil.LaunchMall(mallType);
				}
			};
			OnPrevious();
		}

		private void SetLotteryButton(int gachaBoxID)
		{
			GachaMethodType gachaMethodType = GachaMethodType.A;
			GachaMethodType gachaMethodType2 = GachaMethodType.B;
			bool isCredit = true;
			creditSingle.UpdateLotteryButton(gachaBoxID, gachaMethodType, isCredit);
			creditMultiple.UpdateLotteryButton(gachaBoxID, gachaMethodType2, isCredit);
			isCredit = false;
			otherSingle.UpdateLotteryButton(gachaBoxID, gachaMethodType, isCredit);
			otherMultiple.UpdateLotteryButton(gachaBoxID, gachaMethodType2, isCredit);
			if (!_needHideAgainButtonOnce)
			{
				againSingle.UpdateLotteryButton(gachaBoxID, gachaMethodType, isCredit, isAgainBtn);
				againMultiple.UpdateLotteryButton(gachaBoxID, gachaMethodType2, isCredit, isAgainBtn);
			}
			else
			{
				againSingle.gameObject.SetGoActive(bActive: false);
				againMultiple.gameObject.SetGoActive(bActive: false);
			}
			SingletonBase<PlayerGacha>.Instance.HighSpTicketItemId = 0;
			SingletonBase<PlayerGacha>.Instance.LowSpTicketItemId = 0;
			spTicketHigh.UpdateSpTicketButton(gachaBoxID, SpTicketButtonType.high);
			spTicketLow.UpdateSpTicketButton(gachaBoxID, SpTicketButtonType.low);
			spTicketNormal.UpdateLotteryButton(gachaBoxID, gachaMethodType, isCredit, isAgainBtn);
			spTicketHigh.SetIsSpTicketBtn(isSpTicket: true);
			spTicketLow.SetIsSpTicketBtn(isSpTicket: true);
			spTicketNormal.SetIsSpTicketBtn(isSpTicket: true);
			uiSupportBookIntro.UpdateToken();
		}

		private void HideAgainButton()
		{
			againSingle.gameObject.SetGoActive(bActive: false);
			againMultiple.gameObject.SetGoActive(bActive: false);
			if (_step == GachaShowStatus.Gacha)
			{
				_needHideAgainButtonOnce = true;
			}
		}

		private void SetResetButton(int boxID)
		{
			if (!PreCheckShowResetButton())
			{
				_resetBtn.gameObject.SetGoActive(bActive: false);
				return;
			}
			_resetBtn.gameObject.SetGoActive(bActive: true);
			SetResetCost(boxID);
			SetResetButtonCurrencyEnough();
			SetResetButtonLimitedAndLastOne(boxID);
			SetResetButtonFull(boxID);
		}

		private bool PreCheckShowResetButton()
		{
			if (SingletonBase<PlayerGacha>.Instance.IsProbabilityBox(_lastSelectGachaBoxID))
			{
				return false;
			}
			int resetCost = SingletonBase<PlayerGacha>.Instance.GetResetCost(_lastSelectGachaBoxID);
			if (resetCost <= 0)
			{
				return false;
			}
			return true;
		}

		private void SetResetButtonCurrencyEnough()
		{
			int num = (int)SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash);
			int resetCost = SingletonBase<PlayerGacha>.Instance.GetResetCost(_lastSelectGachaBoxID);
			if (num >= resetCost)
			{
				SetResetButtonEnabled(enabled: true);
			}
			else
			{
				SetResetButtonEnabled(enabled: false);
			}
		}

		private void SetResetButtonFull(int boxID)
		{
			int ownGachaRoleNumber = SingletonBase<PlayerGacha>.Instance.GetOwnGachaRoleNumber(boxID);
			if (ownGachaRoleNumber <= 0)
			{
				SetResetButtonEnabled(enabled: false);
			}
		}

		private void SetResetButtonProbability(int boxID)
		{
			if (SingletonBase<PlayerGacha>.Instance.IsProbabilityBox(boxID))
			{
				_resetBtn.gameObject.SetGoActive(bActive: false);
			}
		}

		private void SetResetButtonLimitedAndLastOne(int boxID)
		{
			bool flag = SingletonBase<PlayerGacha>.Instance.IsLimitedBox(boxID);
			bool flag2 = SingletonBase<PlayerGacha>.Instance.HasLastOne(boxID);
			if (flag && flag2)
			{
				_resetBtn.gameObject.SetGoActive(bActive: false);
			}
		}

		private void SetResetCost(int boxID)
		{
			int resetCost = SingletonBase<PlayerGacha>.Instance.GetResetCost(boxID);
			if (resetCost > 0)
			{
				_resetCost.text = resetCost.ToString();
			}
		}

		private void SetResetButtonEnabled(bool enabled)
		{
			_resetBtn.GetComponent<UIButton>().isEnabled = enabled;
			if (enabled)
			{
				_resetBg.color = new Color(0f, 0f, 0f, 0f);
			}
			else
			{
				_resetBg.color = new Color(0f, 0f, 0f, 0.5f);
			}
		}

		private void SetBgm()
		{
			SetResumeBgm(_gachaBgm);
			AudioUtil.LoadBgm(_gachaBgm);
		}

		private void SetResumeBgm(int bgm)
		{
			AudioChannel channel = BR.GAudioMgr.GetChannel(Game.Res.Audio.AudioType.Bgm, 0);
			string[] array = RTDesignUtil.BgmForm.GetRow(bgm).BgmName.Split(new string[1] { "." }, StringSplitOptions.None);
			string text = array[0];
			if (channel.PlayingCmd != null && channel.PlayingCmd.Clip.name != text)
			{
				AudioUtil.SetResumeBgm();
			}
		}

		private void ResumeBgm()
		{
			AudioUtil.ResumeBgm();
		}

		private void AskResetBox(UIClickEvent e)
		{
			if (Step == GachaShowStatus.Book)
			{
				if (SingletonBase<PlayerGacha>.Instance.IsLimitedBoxFull(_lastSelectGachaBoxID))
				{
					BR.GSceneMgr.ShowConfirmMsg(200002773, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				}
				else
				{
					uiSupportBookIntro.ShowResetMsg();
				}
			}
		}

		private void BoxInfo(UIClickEvent e)
		{
			if (Step == GachaShowStatus.Book)
			{
				uiSupportBookIntro.bookCamera.enabled = false;
				uiSupportBookIntro.uiCamera.enabled = false;
				uiSupportBookIntro.OpenDetailPage();
				IsBoxInfoShow = true;
			}
		}

		private void ShowPrecautions(UIClickEvent e)
		{
			if (Step == GachaShowStatus.Book)
			{
				uiSupportBookIntro.bookCamera.enabled = false;
				uiSupportBookIntro.uiCamera.enabled = false;
				_precautionsObj.SetGoActive(bActive: true);
				BR.GPanelMgr.PushReturnEvent(ClosePrecautions);
				IsPrecautionShow = true;
			}
		}

		private void ClosePrecautions()
		{
			uiSupportBookIntro.bookCamera.enabled = true;
			uiSupportBookIntro.uiCamera.enabled = true;
			_precautionsObj.SetGoActive(bActive: false);
			IsPrecautionShow = false;
		}

		private void ClickSpTicketMask(UIClickEvent e)
		{
			ShowSpTicketButton(active: false);
			SetStep(_lastStep);
		}

		public void ShowSpTicketButton(bool active)
		{
			spTicketBg.SetGoActive(active);
			OpenSpTicketUI = active;
			if (active)
			{
				if (spTicketBg.layer != 9)
				{
					NGUITools.SetLayer(spTicketBg, 9);
				}
				if (_step == GachaShowStatus.Gacha)
				{
					spTicketBg.transform.localPosition = OpenSpTicketUiPosInGacha;
				}
				else
				{
					spTicketBg.transform.localPosition = OpenSpTicketUiPosInBook;
				}
				SetLastStep(_step);
				SetStep(GachaShowStatus.SpTicketUI);
			}
		}

		private void PlayGoIn(List<UISupportBookCtrl.BookType> bookTyoeID)
		{
			if (!_lockButton)
			{
				LockButton();
				_ptBackButtonGoIn.Play(forward: true);
				if (uiSupportBookCtrl != null)
				{
					uiSupportBookCtrl.InitBooks(bookTyoeID);
					uiSupportBookCtrl.BookGoIn();
				}
				else
				{
					Log.Debug("Gacha No Mount UISupprtBookCtrl");
				}
			}
		}

		public void OnPrevious()
		{
			switch (_step)
			{
			case GachaShowStatus.Lobby:
				uiSupportBookCtrl.HoverBook(hover: false);
				if (!_lockButton)
				{
					ClosePanel();
				}
				break;
			case GachaShowStatus.Book:
				if (!_lockButton)
				{
					StepBookPrevious();
					SetStep(GachaShowStatus.Lobby);
					_tipGoIn.Play(forward: true);
				}
				break;
			case GachaShowStatus.Gacha:
				uiSupportBookIntro.uiCamera.enabled = true;
				PreGachaFinish = false;
				PlayGachaGoOut();
				uiSupportBookIntro.UpdateRoleInfo();
				uiSupportBookCtrl.SendBookReturn();
				uiGachaLetterCtrl.UIReset();
				_needHideAgainButtonOnce = false;
				SetStep(GachaShowStatus.Book);
				break;
			case GachaShowStatus.SpTicketUI:
				ShowSpTicketButton(active: false);
				SetStep(_lastStep);
				break;
			}
		}

		public void AutoExitBook()
		{
			if (_autoExit)
			{
				_lockButton = false;
				OnPrevious();
			}
		}

		private void StepBookPrevious()
		{
			LockButton();
			uiSupportBookCtrl.CloseBook();
		}

		private void PlayGachaGoOut()
		{
			LockButton();
			_ptBackButtonGoIn.Play(forward: true);
		}

		private void ClosePanel()
		{
			ResumeBgm();
			BR.GCorePanelMgr.ClosePanel("panel_gacha");
			UnLockButton();
			_autoExit = false;
			if (_exitCallBack != null)
			{
				_exitCallBack();
				_exitCallBack = null;
			}
		}

		public void LockButton()
		{
			_lockButton = true;
			_ptReturnButton.Play(forward: false);
		}

		public void UnLockButton()
		{
			_lockButton = false;
			_ptReturnButton.Play(forward: true);
		}

		public List<int> GetValidBoxIds(UISupportBookCtrl.BookType bookType)
		{
			return _sortBoxsID[(int)bookType];
		}

		private void RegisterEvent()
		{
			SingletonBase<PlayerGacha>.Instance.Event.AddNotExistListener(1, GachaComplete);
			SingletonBase<PlayerGacha>.Instance.Event.AddNotExistListener(2, GetGachaBoxsID);
			SingletonBase<PlayerGacha>.Instance.Event.AddNotExistListener(3, GetLastOne);
			SingletonBase<PlayerGacha>.Instance.Event.AddNotExistListener(4, ResetBoxComplete);
			SingletonBase<PlayerGacha>.Instance.Event.AddNotExistListener(5, ResetBoxInfo);
			SingletonBase<PlayerGacha>.Instance.Event.AddNotExistListener(6, _ResetProgressTimes);
			SingletonBase<PlayerGacha>.Instance.Event.AddNotExistListener(255, _HandleError);
			SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(2, OnBalanceChange);
			SingletonBase<PlayerRoleShop>.Instance.Event.AddNotExistListener(3, RefreshShowDraftBtn);
			_resetBtn.Event.AddNotExistListener(1, AskResetBox);
			_boxRolesInfoBtn.Event.AddNotExistListener(1, BoxInfo);
			_precautionsBtn.Event.AddNotExistListener(1, ShowPrecautions);
			spTicketMask.Event.AddNotExistListener(1, ClickSpTicketMask);
		}

		private void RemoveEvent()
		{
			SingletonBase<PlayerGacha>.Instance.Event.RemoveExistListener(1, GachaComplete);
			SingletonBase<PlayerGacha>.Instance.Event.RemoveExistListener(2, GetGachaBoxsID);
			SingletonBase<PlayerGacha>.Instance.Event.RemoveExistListener(3, GetLastOne);
			SingletonBase<PlayerGacha>.Instance.Event.RemoveExistListener(4, ResetBoxComplete);
			SingletonBase<PlayerGacha>.Instance.Event.RemoveExistListener(6, _ResetProgressTimes);
			SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(2, OnBalanceChange);
			SingletonBase<PlayerGacha>.Instance.Event.RemoveExistListener(5, ResetBoxInfo);
			SingletonBase<PlayerGacha>.Instance.Event.RemoveExistListener(255, _HandleError);
			SingletonBase<PlayerRoleShop>.Instance.Event.RemoveExistListener(3, RefreshShowDraftBtn);
			_resetBtn.Event.RemoveExistListener(1, AskResetBox);
			_boxRolesInfoBtn.Event.RemoveExistListener(1, BoxInfo);
			_precautionsBtn.Event.RemoveExistListener(1, ShowPrecautions);
			spTicketMask.Event.RemoveExistListener(1, ClickSpTicketMask);
		}

		private void GachaComplete(GachaEvent e)
		{
			if (e.Errno != 0)
			{
				Log.Debug("Gacha Failure!!!  Code: " + e.Errno);
				if (e.Errno == GachaErrno.NotInTime)
				{
					BR.GSceneMgr.ShowConfirmMsg(1351, null);
				}
				UnLockButton();
				return;
			}
			List<bool> list = new List<bool>();
			List<string> roleUids = e.RoleUids;
			List<int> roleIds = e.RoleIds;
			tempRoleUids = roleUids;
			List<RoleData> list2 = new List<RoleData>();
			if (RTDesignUtil.GachaBoxForm.GetRow(_lastSelectGachaBoxID).PregachaVersion != 0)
			{
				for (int i = 0; i < roleIds.Count; i++)
				{
					RoleData roleData = SingletonBase<PlayerRole>.Instance.CreateDummyRole(roleIds[i], 1);
					if (roleData.ShowHalf)
					{
						list.Add(SingletonBase<PlayerGacha>.Instance.IsShowRole(_lastSelectGachaBoxID, roleData.id));
					}
					else
					{
						list.Add(item: false);
					}
					for (int j = 0; j < list2.Count; j++)
					{
						if (roleData.id == list2[j].id)
						{
							list[i] = false;
						}
					}
					list2.Add(roleData);
				}
			}
			else
			{
				for (int k = 0; k < roleUids.Count; k++)
				{
					RoleData roleData = SingletonBase<PlayerRole>.Instance.GetRole(roleUids[k]);
					if (roleData.ShowHalf)
					{
						list.Add(SingletonBase<PlayerGacha>.Instance.IsShowRole(_lastSelectGachaBoxID, roleData.id));
					}
					else
					{
						list.Add(item: false);
					}
					for (int l = 0; l < list2.Count; l++)
					{
						if (roleData.id == list2[l].id)
						{
							list[k] = false;
						}
					}
					list2.Add(roleData);
				}
			}
			GachaGift roleBonus = e.RoleBonus;
			if (roleBonus != null)
			{
				using (Dictionary<int, int>.Enumerator enumerator = roleBonus.item.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ItemStruct itemStruct = new ItemStruct(enumerator.Current.Key);
						itemStruct.Amount = enumerator.Current.Value;
						_roleBonusLogQueue.Enqueue(itemStruct);
					}
				}
			}
			GachaGift batchBonus = e.BatchBonus;
			if (batchBonus != null)
			{
				using (Dictionary<int, int>.Enumerator enumerator2 = batchBonus.item.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						ItemStruct itemStruct2 = new ItemStruct(enumerator2.Current.Key);
						itemStruct2.Amount = enumerator2.Current.Value;
						_batchBonusLogQueue.Enqueue(itemStruct2);
					}
				}
			}
			uiGachaLetterCtrl.roles = list2;
			uiGachaLetterCtrl.rolesShow = list;
			ShowSpTicketButton(active: false);
			_uiRecruit.ButtonReset();
			SetStep(GachaShowStatus.Gacha);
			if (!GachaAgain)
			{
				uiGachaLetterCtrl.ResetPosition();
				uiSupportBookCtrl.SendBook();
			}
			else
			{
				uiGachaLetterCtrl.LettersShowAgain();
			}
			if (list2.Count > 1 && !GachaAgain)
			{
				ShowOrHideSkipButton();
			}
			SingletonBase<PlayerGacha>.Instance.AddEverGet();
		}

		public void StartShowBatchBonusLog()
		{
			Timing.RunCoroutine(ShowBatchBonusLog());
		}

		private IEnumerator<float> ShowBatchBonusLog()
		{
			while (_batchBonusLogQueue.Count > 0)
			{
				ItemStruct item = _batchBonusLogQueue.Dequeue();
				string msg = CommonUtil.GetText(25);
				_batchBonusObj.SetGoActive(bActive: true);
				_batchBonus.text = string.Format(msg, item.ItemName2, item.Amount);
				PlayBatchBonusLog(forward: true);
				_batchBonusLogQueue.Clear();
				yield return Timing.WaitForSeconds(1.5f);
			}
		}

		public void StartShowRoleBonusLog()
		{
			ShowRoleBonusLog();
		}

		private void ShowRoleBonusLog()
		{
			if (_roleBonusLogQueue.Count != 0)
			{
				string empty = string.Empty;
				string text = string.Empty;
				string text2 = CommonUtil.GetText(24);
				while (_roleBonusLogQueue.Count > 0)
				{
					ItemStruct itemStruct = _roleBonusLogQueue.Dequeue();
					empty = string.Format(text2, itemStruct.ItemName2, itemStruct.Amount);
					text = ((!(text == string.Empty)) ? $"{text}\n{empty}" : empty);
				}
				_roleBonus.text = text;
				_roleBonusObj.SetGoActive(bActive: true);
				PlayBonusLog(forward: true);
				_roleBonusLogQueue.Clear();
			}
		}

		public void CloseBonusObj()
		{
			_batchBonusObj.gameObject.SetGoActive(bActive: false);
			_roleBonusObj.gameObject.SetGoActive(bActive: false);
		}

		public void ResetBonusLog()
		{
			_batchBonusObj.gameObject.SetGoActive(bActive: false);
			_roleBonusObj.gameObject.SetGoActive(bActive: false);
			_batchBonusLogQueue.Clear();
			_roleBonusLogQueue.Clear();
		}

		public void ShowOrHideSkipButton(bool show = true)
		{
			_skipBtn.gameObject.SetGoActive(show);
		}

		public void SkipPlayGacha()
		{
			uiSupportBookCtrl.SkipPlaySendBook();
			ShowOrHideSkipButton(show: false);
		}

		private void GetGachaBoxsID(GachaEvent e)
		{
			BR.GPanelMgr.UnRegPureNeedShow("Gacha");
			List<int> list = (List<int>)e.EventArgs;
			if (list.Count > 0)
			{
				if (_sortBoxsID == null)
				{
					_sortBoxsID = new Dictionary<int, List<int>>();
				}
				else
				{
					_sortBoxsID.Clear();
				}
				for (int i = 0; i < list.Count; i++)
				{
					R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(list[i]);
					if (!_sortBoxsID.ContainsKey(row.GachaType))
					{
						List<int> list2 = new List<int>();
						list2.Add(list[i]);
						_sortBoxsID.Add(row.GachaType, list2);
					}
					else
					{
						_sortBoxsID[row.GachaType].Add(list[i]);
					}
				}
				if (!_sortBoxsID.ContainsKey(1))
				{
					List<int> value = new List<int>();
					_sortBoxsID.Add(1, value);
				}
				PlayGoIn(GetGachaBoxsType(_sortBoxsID));
			}
			else
			{
				Log.Debug("!!!!! No Gacha Tale !!!!!!");
				ClosePanel();
			}
		}

		private static int BookIDComparer(int x, int y)
		{
			return x.CompareTo(y);
		}

		private List<UISupportBookCtrl.BookType> GetGachaBoxsType(Dictionary<int, List<int>> sortBoxsID)
		{
			List<int> list = new List<int>();
			List<UISupportBookCtrl.BookType> list2 = new List<UISupportBookCtrl.BookType>();
			foreach (KeyValuePair<int, List<int>> item in sortBoxsID)
			{
				list.Add(item.Key);
			}
			list.Sort(BookIDComparer);
			for (int i = 0; i < list.Count; i++)
			{
				list2.Add((UISupportBookCtrl.BookType)list[i]);
			}
			return list2;
		}

		private void GetLastOne(GachaEvent e)
		{
			if (e.Errno == GachaErrno.Success)
			{
				uiSupportBookIntro.GetLastOneRole(e);
			}
		}

		private void ResetBoxComplete(GachaEvent e)
		{
			if (e.Errno == GachaErrno.Success)
			{
				uiSupportBookIntro.ResetBoxComplete(e);
			}
		}

		private void ResetBoxInfo(GachaEvent e)
		{
			int iRowId = (int)e.EventArgs;
			int gachaType = RTDesignUtil.GachaBoxForm.GetRow(iRowId).GachaType;
			SetBookIntroData((UISupportBookCtrl.BookType)gachaType);
			HideAgainButton();
		}

		private void OnBalanceChange(CurrencyEvent evt)
		{
			if (base.IsActive)
			{
				SetResetButton(uiSupportBookIntro.NowGachaBoxId);
				SetLotteryButton(uiSupportBookIntro.NowGachaBoxId);
			}
		}

		private void _ResetProgressTimes(GachaEvent evt)
		{
			if (uiSupportBookIntro.GachaBoxRows != null)
			{
				SetLotteryButton(uiSupportBookIntro.NowGachaBoxId);
			}
		}

		private void _HandleError(GachaEvent evt)
		{
			UnLockButton();
		}

		public void Hide()
		{
			uiPanel.alpha = 0f;
		}

		public void Show()
		{
			uiPanel.alpha = 1f;
		}

		protected override void OnPanelAwake()
		{
			_instance = this;
			OpenSpTicketUiPosInBook = spTicketBg.transform.localPosition;
			uiPanel = GetComponent<UIPanel>();
			InitUiTweens();
			ResetBonusLog();
			_precautionsBtn.gameObject.SetGoActive(BR.Edition == E_Edition.JAPAN);
			_precautionsObj.SetGoActive(bActive: false);
			Camera componentInChildren = GetComponentInChildren<Camera>();
			if (componentInChildren != null && GScreenCamAdjustor.FullUIShrinkScale > 1f)
			{
				componentInChildren.fieldOfView *= GScreenCamAdjustor.FullUIShrinkScale;
			}
		}

		protected override void OnPanelStart()
		{
			ShowOrHideSkipButton(show: false);
			_skipBtn.AddOnClickEvent(SkipPlayGacha);
			_btnDraft.AddOnClickEvent(CloseToRoleShopPanel);
			_needHideAgainButtonOnce = false;
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			if (NGUITools.fullScreen)
			{
				uiPanel.SetRect(0f, 0f, Camera.main.aspect * 720f, 720f);
			}
			else
			{
				uiPanel.SetRect(0f, 0f, 1280f, 720f);
			}
			RegisterEvent();
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: false);
			SingletonBase<PlayerGacha>.Instance.GetTimesRecordList();
			RefreshShowDraftBtn();
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			RemoveEvent();
			SingletonBase<PlayerLoginBonus>.Instance.SendSyncReq(0f);
		}

		protected override void OnPanelDestroy()
		{
			_sortBoxsID = null;
			_instance = null;
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (!pauseStatus)
			{
				Timing.RunCoroutine(CheckRigidbody());
			}
		}

		private IEnumerator<float> CheckRigidbody()
		{
			int checkCount = 10;
			int count = checkCount;
			while (count-- > 0)
			{
				if (base.rigidbody != null && float.IsNaN(base.rigidbody.position.x))
				{
					if (BR.GDeveLog)
					{
						Debug.Log("rigidbody.position is NaN in frame " + (checkCount - count));
					}
					base.transform.position = Vector3.zero;
				}
				yield return Timing.WaitForOneFrame;
			}
		}

		private void RefreshShowDraftBtn(RoleShopEvent evt = null)
		{
			if ((bool)_btnDraft)
			{
				if (!RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerRoleShop"))
				{
					_btnDraft.isEnabled = false;
				}
				bool flag = false;
				GachaShowStatus step = _step;
				if (step == GachaShowStatus.Lobby || step == GachaShowStatus.Book)
				{
					flag = true;
				}
				GlobalFunc.SetGOActive(_btnDraft, flag);
				if (flag)
				{
					RefreshDraftNotify();
					RefreshDraftShining();
				}
			}
		}

		private void RefreshDraftNotify()
		{
			if ((bool)_notifierDraft)
			{
				GlobalFunc.SetGOActive(_notifierDraft, PlayerRoleShop.CanExchange);
			}
		}

		private void RefreshDraftShining()
		{
			if ((bool)_shiningDraft)
			{
				GlobalFunc.SetGOActive(_shiningDraft, PlayerRoleShop.CanSSRExchange);
			}
		}

		private void CloseToRoleShopPanel()
		{
			ExitGacha(LaunchRoleShopPanel);
		}

		private void DoBeforeLaunchRoleShopPanel()
		{
			if (IsBoxInfoShow && uiSupportBookIntro != null)
			{
				uiSupportBookIntro.CloseUIDetail();
			}
			if (IsPrecautionShow)
			{
				ClosePrecautions();
			}
		}

		private void LaunchRoleShopPanel()
		{
			DoBeforeLaunchRoleShopPanel();
			PanelCharExchange.SetAfterCloseLaunch("panel_gacha");
			PanelUtil.LaunchPanel("panel_charexchange", PanelAnchor.Center, SingletonBase<PlayerRoleShop>.FInstanced.cb_OpenCharExchangePanel, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}
	}
}
