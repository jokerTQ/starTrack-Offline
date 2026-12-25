using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui;
using Game.Design;
using Game.Player.Trigger;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Bulletin
{
	public class UIBulletin : MonoBehaviour
	{
		[SerializeField]
		private UISprite _spBanner;

		[SerializeField]
		private UILabel _lbDesc;

		[SerializeField]
		private UIButton[] _btnPage = new UIButton[10];

		[SerializeField]
		private UIButton _btnLink;

		[SerializeField]
		private UIButton _btnURL;

		[SerializeField]
		private UIButton _btnClose;

		[SerializeField]
		private UITable _uiTable;

		[SerializeField]
		private GameObject _bannerObj;

		public float changePeriod;

		private readonly float _DEFAULT_CHANGE_PERIOD = 5f;

		private readonly int _MAX_BULLETIN_COUNT = 10;

		private int _bulletinPage;

		private int _validBulletinCount;

		private Action<int> _triggerAction;

		private Action _closeAction;

		private List<R_DesignBulletinRow> _bulletinRowList;

		private void OnEnable()
		{
			Init();
			BR.GPanelMgr.SetBulletinNeedClear(bNeed: false);
			BR.GSwipeMgr.RegisterSwipeObject(base.gameObject, collideWithChild: true);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Right, ShowPreviousPage);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Left, ShowNextPage);
			UIEventListener.Get(_bannerObj).onClick = OnBannerClick;
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				CancelInvoke("ShowNextPage");
				BR.GPanelMgr.SetBulletinNeedClear(bNeed: true);
				BR.GSwipeMgr.UnRegisterSwipeObject(base.gameObject);
			}
		}

		private void OnDestroy()
		{
			if (!BR.IsShuttingdown)
			{
				CleanCache();
			}
		}

		public void ShowContent()
		{
			ShowPageContent();
		}

		public void SetTriggerButtonOnClickAction(Action<int> action)
		{
			_triggerAction = action;
		}

		public void SetCloseOnClickAction(Action action)
		{
			_closeAction = action;
		}

		private void ShowPageContent()
		{
			if (_validBulletinCount <= 0)
			{
				return;
			}
			if (_bulletinPage > _validBulletinCount)
			{
				ShowNextPage();
				return;
			}
			R_DesignBulletinRow r_DesignBulletinRow = _bulletinRowList[_bulletinPage - 1];
			if (_btnLink != null)
			{
				_btnLink.isEnabled = RTDesignUtil.TriggerForm.HasAction(r_DesignBulletinRow.OpenPanelTrigger, 61441);
			}
			if (_btnURL != null)
			{
				_btnURL.isEnabled = RTDesignUtil.TriggerForm.HasAction(r_DesignBulletinRow.OpenUrlTrigger, 8368);
			}
			AtlasUtil.LoadAtlas(r_DesignBulletinRow.Banner, _spBanner, LoadAtlasOptions.None, SpriteNotifyFinish);
			if (_lbDesc != null)
			{
				_lbDesc.text = r_DesignBulletinRow.Desc;
			}
			int num = _bulletinPage - 1;
			UIToggle component = _btnPage[num].gameObject.GetComponent<UIToggle>();
			if (component != null)
			{
				component.Set(state: true);
			}
			else
			{
				Log.Warn("Component 'UIToggle' not found");
			}
			CancelInvoke("ShowNextPage");
			Invoke("ShowNextPage", changePeriod);
		}

		private void ShowNextPage()
		{
			_bulletinPage++;
			if (_bulletinPage > _validBulletinCount)
			{
				_bulletinPage = 1;
			}
			ShowPageContent();
		}

		private void ShowPreviousPage()
		{
			_bulletinPage--;
			if (_bulletinPage < 1)
			{
				_bulletinPage = _validBulletinCount;
			}
			ShowPageContent();
		}

		private void LinkToSystem()
		{
			if (_bulletinPage > _validBulletinCount)
			{
				return;
			}
			R_DesignBulletinRow r_DesignBulletinRow = _bulletinRowList[_bulletinPage - 1];
			if (r_DesignBulletinRow.OpenPanelTrigger != 0)
			{
				if (_triggerAction != null)
				{
					_triggerAction(r_DesignBulletinRow.OpenPanelTrigger);
				}
				else
				{
					Log.Warn("Null link action to execute");
				}
			}
		}

		private void OpenURL()
		{
			if (_bulletinPage > _validBulletinCount)
			{
				return;
			}
			R_DesignBulletinRow r_DesignBulletinRow = _bulletinRowList[_bulletinPage - 1];
			if (r_DesignBulletinRow.OpenUrlTrigger != 0)
			{
				if (_triggerAction != null)
				{
					_triggerAction(r_DesignBulletinRow.OpenUrlTrigger);
				}
				else
				{
					Log.Warn("Null link action to execute");
				}
			}
		}

		private void OnBannerClick(GameObject go)
		{
			if (_bulletinPage - 1 < _bulletinRowList.Count)
			{
				R_DesignBulletinRow r_DesignBulletinRow = _bulletinRowList[_bulletinPage - 1];
				SingletonBase<PlayerTrigger>.Instance.SendTriggerCmd(r_DesignBulletinRow.OpenPanelTrigger);
			}
		}

		private void BannerOnClick(GameObject go)
		{
			OpenURL();
		}

		private void PageOnClick(GameObject go)
		{
			for (int i = 0; i < _btnPage.Length; i++)
			{
				if (_btnPage[i].gameObject == go)
				{
					_bulletinPage = i + 1;
					ShowPageContent();
					break;
				}
			}
		}

		private void ButtonLinkOnClick(GameObject go)
		{
			LinkToSystem();
		}

		private void ButtonURLOnClick(GameObject go)
		{
			OpenURL();
		}

		private void ButtonCloseOnClick(GameObject go)
		{
			_closeAction();
		}

		private void Init()
		{
			if (changePeriod <= 0f)
			{
				changePeriod = _DEFAULT_CHANGE_PERIOD;
			}
			_bulletinRowList = RTDesignUtil.BulletinForm.GetSortedBulletinRowsInDuration();
			_validBulletinCount = Math.Min(_MAX_BULLETIN_COUNT, _bulletinRowList.Count);
			for (int i = 0; i < _btnPage.Length; i++)
			{
				_btnPage[i].gameObject.SetGoActive(i < _validBulletinCount);
			}
			_uiTable.Reposition();
			_bulletinPage = 1;
			if (_spBanner != null)
			{
				_spBanner.gameObject.GetOrAddComponent<UIEventListener>().onClick = BannerOnClick;
			}
			if (_btnLink != null)
			{
				_btnLink.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonLinkOnClick;
			}
			if (_btnURL != null)
			{
				_btnURL.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonURLOnClick;
			}
			if (_btnClose != null)
			{
				_btnClose.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonCloseOnClick;
			}
			for (int j = 0; j < _btnPage.Length; j++)
			{
				_btnPage[j].gameObject.GetOrAddComponent<UIEventListener>().onClick = PageOnClick;
			}
		}

		public void CleanCache()
		{
			_spBanner.atlas = null;
			if ((bool)BR.GResMgr)
			{
				BR.GResMgr.UnloadUnusedResources();
			}
		}

		private void SpriteNotifyFinish(UISprite uiSprite)
		{
			uiSprite.MakePixelPerfect();
		}
	}
}
