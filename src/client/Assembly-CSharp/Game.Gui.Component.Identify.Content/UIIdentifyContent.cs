using System;
using System.Collections.Generic;
using Game.Common.Button;
using Game.Core.Common;
using Game.Core.Gui;
using Game.Gui.Component.Common;
using Game.Gui.Component.Common.Remote;
using Game.Player.Backpack;
using UnityEngine;

namespace Game.Gui.Component.Identify.Content
{
	public class UIIdentifyContent : UIIdentifyBase
	{
		[SerializeField]
		private GameObject coverOpenObj;

		[SerializeField]
		private UIPageSwitcher pageSwitcher;

		[SerializeField]
		private IdentifyPageContent pageContent;

		[SerializeField]
		private UIIdentifyHovering hoveringContent;

		[SerializeField]
		private ConfirmBtn confirmBtn;

		[SerializeField]
		private UIRemoteCtrl _remoteCtrl;

		[SerializeField]
		private UISprite[] _hightLight;

		private UITweener[] coverOpenTweeners;

		private GameObject lastHoveredUIObj;

		private void LateUpdate()
		{
			if (lastHoveredUIObj != UICamera.selectedObject)
			{
				lastHoveredUIObj = UICamera.selectedObject;
				hoveringContent.SetContent(pageContent.GetHoveringItemStruct(lastHoveredUIObj));
			}
		}

		private void OnEnable()
		{
			BR.GSwipeMgr.RegisterSwipeObject(base.gameObject, collideWithChild: true);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Down, pageSwitcher.DoBackwardPage);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Up, pageSwitcher.DoForwardPage);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				BR.GSwipeMgr.UnRegisterSwipeObject(base.gameObject);
			}
		}

		public void Init()
		{
			coverOpenObj.SetGoActive(bActive: true);
			coverOpenTweeners = coverOpenObj.GetComponents<UITweener>();
			SetHightLightClose();
			UITweener uITweener = FindLongestTweener(showTweeners);
			if (uITweener != null)
			{
				EventDelegate.Add(uITweener.onFinished, CbOpenCover);
			}
			pageSwitcher.AddPageClickCallback(pageContent.CbForwardPage, pageContent.CbBackWardPage);
			confirmBtn.Init();
		}

		public override void Show()
		{
			base.Show();
			pageContent.SetUnIdentifyContent(SingletonBase<PlayerBackpack>.Instance.EqRemainsList);
			pageContent.ShowUnidentifyItem();
			pageSwitcher.SetPageInfo(1, pageContent.MaxPages);
			SolveHoverUnusualForPs4();
			confirmBtn.IsEnable = SingletonBase<PlayerBackpack>.Instance.EqRemainsList.Count > 0;
		}

		public override void Hide()
		{
			base.Hide();
			for (int i = 0; i < coverOpenTweeners.Length; i++)
			{
				coverOpenTweeners[i].ResetToBeginning();
			}
		}

		public void AddOnClickIdentifyBottonCB(Action callback)
		{
			confirmBtn.AddOnClickBtnCB(callback);
		}

		public void SetIdentifyItem(Dictionary<int, int> role, Dictionary<int, int> currency, Dictionary<int, int> item)
		{
			pageContent.SetIdentifyContent(role, currency, item);
			pageSwitcher.SetPageInfo(1, pageContent.MaxPages);
		}

		public void DisableIdentifyButton()
		{
			confirmBtn.IsEnable = false;
		}

		private UITweener FindLongestTweener(UITweener[] tweeners)
		{
			float num = 0f;
			UITweener result = null;
			for (int i = 0; i < tweeners.Length; i++)
			{
				if (tweeners[i].duration > num)
				{
					num = tweeners[i].duration;
					result = tweeners[i];
				}
			}
			return result;
		}

		private void CbOpenCover()
		{
			for (int i = 0; i < coverOpenTweeners.Length; i++)
			{
				coverOpenTweeners[i].PlayForward();
			}
		}

		private void CbShowUnIdfItems()
		{
			pageContent.ShowUnidentifyItem();
		}

		private void SolveHoverUnusualForPs4()
		{
			SetHightLightClose();
			SetRemoteCtrlClose();
			Invoke("SetRemoteCtrlActive", 1f);
			Invoke("SetHightLightActive", 1.5f);
		}

		private void SetRemoteCtrlClose()
		{
			if (!(_remoteCtrl == null))
			{
				_remoteCtrl.enabled = false;
			}
		}

		private void SetRemoteCtrlActive()
		{
			if (!(_remoteCtrl == null))
			{
				_remoteCtrl.enabled = true;
			}
		}

		private void SetHightLightClose()
		{
			if (_hightLight != null)
			{
				for (int i = 0; i < _hightLight.Length; i++)
				{
					_hightLight[i].enabled = false;
				}
			}
		}

		private void SetHightLightActive()
		{
			if (_hightLight != null)
			{
				for (int i = 0; i < _hightLight.Length; i++)
				{
					_hightLight[i].enabled = true;
				}
			}
		}
	}
}
