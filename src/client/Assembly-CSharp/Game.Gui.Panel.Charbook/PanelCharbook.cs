using System;
using System.Collections.Generic;
using BiliSdk;
using Defines;
using Game.Common;
using Game.Core.Gui.Panel;
using Game.Core.Res;
using Game.Design;
using Game.Res;
using Game.Res.Charbook;
using MovementEffects;
using UnityEngine;
using cn.sharesdk.unity3d;

namespace Game.Gui.Panel.Charbook
{
	public class PanelCharbook : PanelBase
	{
		[Header("UICharbook")]
		[SerializeField]
		private UICharbook[] _uiCharbook = new UICharbook[3];

		[SerializeField]
		[Header("Button")]
		private UIButton _btnAkatsuki;

		[SerializeField]
		private UIButton _btnSora;

		[SerializeField]
		private UIButton _btnZero;

		[SerializeField]
		private UIButton _btnNext;

		[SerializeField]
		private UIButton _btnPrevious;

		[SerializeField]
		private UIButton _btnOpenSharePanel;

		[SerializeField]
		private CharBookExport _charBookExport;

		[SerializeField]
		private UIGrid _grid;

		[SerializeField]
		private UIScrollView _scrollView;

		[SerializeField]
		private GameObject _sharePanel;

		[SerializeField]
		private UIButton _btnShareQQ;

		[SerializeField]
		private UIButton _btnShareSinaWeibo;

		[SerializeField]
		private UIButton _btnShareWeChat;

		private int _showItemNum = 1;

		private float _strength = 13f;

		private float _allRowsNum;

		private float _allPagesNum;

		private float _pageOffset;

		private CharbookType _currentType;

		private Bounds _bounds;

		private Vector2 _initialPosition;

		private ResAgent _resAgent;

		private string[] _uiCharbookName = new string[3] { "uiCharbook_Akatsuki", "uiCharbook_Sora", "uiCharbook_Zero" };

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		public ResAgent CharbookResAgent
		{
			get
			{
				if (_resAgent == null)
				{
					_resAgent = new GameObject("CharbookResAgent").AddComponent<ResAgent>();
					_resAgent.transform.SetParent(base.transform, worldPositionStays: false);
				}
				return _resAgent;
			}
		}

		public CharbookType CharBookType
		{
			get
			{
				return _currentType;
			}
			set
			{
				if (_uiCharbook[(int)value] == null)
				{
					GameObject @object = CharbookResAgent.GetObject<GameObject>(Game.Res.ResType.Charbook, _uiCharbookName[(int)value]);
					@object.transform.SetParent(_grid.transform, worldPositionStays: false);
					@object.transform.localScale = Vector3.one;
					_uiCharbook[(int)value] = @object.GetComponent<UICharbook>();
				}
				_currentType = value;
				SwitchCharBook((int)value);
			}
		}

		protected override void OnPanelAwake()
		{
			LoadUiCharBook();
			if ((bool)_btnOpenSharePanel)
			{
				GameInterface gameInterface = PlatformGame.game();
				_btnOpenSharePanel.gameObject.SetGoActive(gameInterface.GameSdkType != GameSdkType.BiliUO && RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("CharBookShare"));
			}
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(ClosePanel, this);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			EventDelegate.Add(_btnAkatsuki.onClick, OpenAkatsukiBook);
			EventDelegate.Add(_btnSora.onClick, OpenSoraBook);
			EventDelegate.Add(_btnZero.onClick, OpenZeroBook);
			EventDelegate.Add(_btnOpenSharePanel.onClick, OpenSharePicture);
			EventDelegate.Add(_btnShareQQ.onClick, ShareQQ);
			EventDelegate.Add(_btnShareSinaWeibo.onClick, ShareSinaWeibo);
			EventDelegate.Add(_btnShareWeChat.onClick, ShareWeChat);
			CloseSharePicture();
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			EventDelegate.Remove(_btnAkatsuki.onClick, OpenAkatsukiBook);
			EventDelegate.Remove(_btnSora.onClick, OpenSoraBook);
			EventDelegate.Remove(_btnZero.onClick, OpenZeroBook);
			EventDelegate.Remove(_btnOpenSharePanel.onClick, OpenSharePicture);
			EventDelegate.Remove(_btnShareQQ.onClick, ShareQQ);
			EventDelegate.Remove(_btnShareSinaWeibo.onClick, ShareSinaWeibo);
			EventDelegate.Remove(_btnShareWeChat.onClick, ShareWeChat);
		}

		protected override void OnPanelDestroy()
		{
			if ((bool)_resAgent)
			{
				_resAgent.ReleaseAllRes();
				UnityEngine.Object.Destroy(_resAgent.gameObject);
			}
			_resAgent = null;
		}

		private void LoadUiCharBook()
		{
			for (int i = 0; i < _uiCharbookName.Length; i++)
			{
				ResAgentCmd<GameObject> resAgentCmd = new ResAgentCmd<GameObject>();
				resAgentCmd.Spec = new CharbookResSpec("prefabs", _uiCharbookName[i]);
				CharbookResAgent.AddCommand(Game.Res.ResType.Charbook, _uiCharbookName[i], resAgentCmd);
			}
			BR.GPanelMgr.AddToPnlOnLoadingList(base.name);
			_resAgent.CallBack = LoadCharbookCB;
			_resAgent.ExecuteAllCmd(0f);
		}

		private void LoadCharbookCB()
		{
			InitPanel();
			BR.GPanelMgr.RemoveFromPnlLoadingList(base.name);
			_resAgent.CallBack = null;
		}

		private void OpenAkatsukiBook()
		{
			CharBookType = CharbookType.AKATSUKI;
		}

		private void OpenSoraBook()
		{
			CharBookType = CharbookType.SORA;
		}

		private void OpenZeroBook()
		{
			CharBookType = CharbookType.ZERO;
		}

		private void SwitchCharBook(int index)
		{
			for (int i = 0; i < _uiCharbook.Length; i++)
			{
				if (_uiCharbook[i] != null)
				{
					_uiCharbook[i].gameObject.SetGoActive(i == index);
				}
			}
			_scrollView.ResetPosition();
		}

		private void InitCharBook()
		{
			Timing.RunCoroutine(DelayInit());
		}

		public IEnumerator<float> DelayInit()
		{
			yield return Timing.WaitForOneFrame;
			OnInit();
		}

		public void OnInit()
		{
			_initialPosition = _scrollView.transform.localPosition;
			_grid = _scrollView.GetComponent<UIGrid>();
			if (!(_grid == null))
			{
				float num = 0f;
				switch (_scrollView.movement)
				{
				case UIScrollView.Movement.Horizontal:
					_bounds = NGUIMath.CalculateRelativeWidgetBounds(_grid.GetChild(0).transform);
					num = _grid.cellWidth - _bounds.size.x;
					_allRowsNum = (_scrollView.bounds.size.x + num) / _grid.cellWidth;
					_allPagesNum = _allRowsNum / (float)_showItemNum;
					_pageOffset = (_scrollView.bounds.size.x + num) / _allRowsNum * (float)_showItemNum;
					break;
				case UIScrollView.Movement.Vertical:
					_bounds = NGUIMath.CalculateRelativeWidgetBounds(_grid.GetChild(0).transform);
					num = _grid.cellHeight - _bounds.size.y;
					_allRowsNum = (_scrollView.bounds.size.y + num) / _grid.cellHeight;
					_allPagesNum = _allRowsNum / (float)_showItemNum;
					_pageOffset = (_scrollView.bounds.size.y + num) / _allRowsNum * (float)_showItemNum;
					break;
				}
			}
		}

		private void NextPage()
		{
			FlipPage(forward: true);
		}

		private void PreviousPage()
		{
			FlipPage(forward: false);
		}

		private void FlipPage(bool forward)
		{
			switch (_scrollView.movement)
			{
			case UIScrollView.Movement.Horizontal:
			{
				float currPage = GetCurrPage(forward, _scrollView.transform.localPosition.x);
				float allPagesNum = _allPagesNum;
				allPagesNum -= currPage;
				if (allPagesNum < 1f)
				{
					float num = (_allRowsNum - (float)_showItemNum) * _grid.cellWidth;
					Vector3 pos3 = new Vector3(0f - num, _scrollView.transform.localPosition.y, _scrollView.transform.localPosition.z);
					SpringPanel.Begin(_scrollView.panel.cachedGameObject, pos3, _strength);
					_scrollView.panel.clipOffset.Set(0f - _scrollView.transform.localPosition.x, _scrollView.panel.clipOffset.y);
				}
				else
				{
					float num2 = currPage * _grid.cellWidth * (float)_showItemNum;
					Vector3 pos4 = new Vector3(0f - num2, _scrollView.transform.localPosition.y, _scrollView.transform.localPosition.z);
					SpringPanel.Begin(_scrollView.panel.cachedGameObject, pos4, _strength);
					_scrollView.panel.clipOffset.Set(0f - _scrollView.transform.localPosition.x, _scrollView.panel.clipOffset.y);
				}
				break;
			}
			case UIScrollView.Movement.Vertical:
			{
				float currPage = GetCurrPage(forward, _scrollView.transform.localPosition.y);
				float allPagesNum = _allPagesNum;
				allPagesNum -= currPage;
				if (allPagesNum < 1f)
				{
					float y = (_allRowsNum - (float)_showItemNum) * _grid.cellHeight;
					Vector3 pos = new Vector3(_scrollView.transform.localPosition.x, y, _scrollView.transform.localPosition.z);
					SpringPanel.Begin(_scrollView.panel.cachedGameObject, pos, _strength);
					_scrollView.panel.clipOffset.Set(_scrollView.transform.localPosition.x, 0f - _scrollView.panel.clipOffset.y);
				}
				else
				{
					float y2 = currPage * _grid.cellHeight * (float)_showItemNum;
					Vector3 pos2 = new Vector3(_scrollView.transform.localPosition.x, y2, _scrollView.transform.localPosition.z);
					SpringPanel.Begin(_scrollView.panel.cachedGameObject, pos2, _strength);
					_scrollView.panel.clipOffset.Set(_scrollView.transform.localPosition.x, 0f - _scrollView.panel.clipOffset.y);
				}
				break;
			}
			}
		}

		private float GetCurrPage(bool forward, float positionValue)
		{
			float num = Mathf.Abs(positionValue / _pageOffset);
			if (forward)
			{
				num += 1f;
			}
			else
			{
				num -= 1f;
				if (num < 0f)
				{
					num = 0f;
				}
			}
			return num;
		}

		private void OpenSharePicture()
		{
			if (!RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("CharBookShare"))
			{
				BR.GSceneMgr.ShowConfirmMsg(250, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			GameInterface gameInterface = PlatformGame.game();
			if (GameSdkTypeUtil.IsUsingMars(gameInterface.GameSdkType))
			{
				SharePicture(PlatformType.Facebook);
				return;
			}
			BR.GPanelMgr.PushReturnEvent(CloseSharePicture, _sharePanel);
			_sharePanel.SetGoActive(bActive: true);
		}

		private void CloseSharePicture()
		{
			_sharePanel.SetGoActive(bActive: false);
		}

		private void ShareQQ()
		{
			SharePicture(PlatformType.QQ);
		}

		private void ShareSinaWeibo()
		{
			SharePicture(PlatformType.SinaWeibo);
		}

		private void ShareWeChat()
		{
			SharePicture(PlatformType.WeChat);
		}

		private void SharePicture(PlatformType platformType)
		{
			CloseSharePicture();
			_charBookExport.CapturePage(platformType);
		}

		public void InitPanel()
		{
			CharBookType = CharbookType.AKATSUKI;
		}

		public void ClosePanel()
		{
			BR.GCorePanelMgr.RemovePanel("panel_charbook");
		}
	}
}
