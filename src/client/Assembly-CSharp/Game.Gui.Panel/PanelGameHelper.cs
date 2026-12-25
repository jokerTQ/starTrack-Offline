using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.WebApi;
using Kogarasi.WebView;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelGameHelper : PanelBase, IWebViewCallback
	{
		private const float _WEBVIEW_RATIO_TOP = 31f / 180f;

		private const float _WEBVIEW_RATIO_BOTTON = 7f / 72f;

		private const float _WEBVIEW_RATIO_HORIZONTAL = 3f / 32f;

		private const float _SCREEN_RATIO = 1.7777778f;

		private float _checkBackForwardButtonTime = 0.1f;

		[SerializeField]
		private WebViewBehavior _webViewBehavior;

		[SerializeField]
		private UIButton _btnClosePanel;

		[SerializeField]
		private UIButton _btnForward;

		[SerializeField]
		private UIButton _btnNext;

		[SerializeField]
		private UITweener _openTweener;

		private bool _requestUrlDown;

		private bool _initDone;

		private bool _webViewDone;

		private string _nowUrl = string.Empty;

		private string _homeUrl = string.Empty;

		private int _preDectorDepth;

		protected override void OnPanelAwake()
		{
			if (_webViewBehavior == null)
			{
				_webViewBehavior = GetComponent<WebViewBehavior>();
			}
		}

		protected override void OnPanelStart()
		{
			Debug.Log(" [GamerHelper] ## Start OnPanelStart ");
			_webViewBehavior.setCallback(this);
			Timing.RunCoroutine(GetGameHelperUrlReq());
			int num = Screen.height;
			int num2 = Screen.width;
			int num3 = 0;
			int num4 = 0;
			float num5 = (float)num2 / (float)num;
			if (num5 > 1.7777778f)
			{
				num2 = (int)((float)num * 1.7777778f);
				num4 = (Screen.width - num2) / 2;
			}
			else
			{
				num = (int)((float)num2 / 1.7777778f);
				num3 = (Screen.height - num) / 2;
			}
			int num6 = (int)((float)num2 * (3f / 32f) + (float)num4);
			int top = (int)((float)num * (31f / 180f) + (float)num3);
			int bottom = (int)((float)num * (7f / 72f) + (float)num3);
			_webViewBehavior.SetMargins(num6, top, num6, bottom);
			UIEventListener.Get(_btnClosePanel.gameObject).onClick = FunctionCloseButtonOnClick;
			UIEventListener.Get(_btnForward.gameObject).onClick = FunctionForwardButtonOnClick;
			UIEventListener.Get(_btnNext.gameObject).onClick = FunctionNextButtonOnClick;
			_initDone = true;
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			if ((bool)_openTweener)
			{
				_openTweener.ResetToBeginning();
				_openTweener.PlayForward();
			}
			if (_webViewDone)
			{
				LoadDefaultUrl();
				_webViewBehavior.SetVisibility(state: true);
			}
			_preDectorDepth = BR.GPanelMgr.GetCommObjDepth(PanelCommObj.Dector);
			UIPanel component = GetComponent<UIPanel>();
			if (component != null)
			{
				BR.GPanelMgr.SetCommObjDepth(PanelCommObj.Dector, component.depth - 1);
			}
			InvokeRepeating("CheckAndSetButtonEnable", _checkBackForwardButtonTime, _checkBackForwardButtonTime);
		}

		protected override void OnPanelDisable()
		{
			if (_initDone)
			{
				_webViewBehavior.SetVisibility(state: false);
				BR.GPanelMgr.SetCommObjDepth(PanelCommObj.Dector, _preDectorDepth);
			}
			CancelInvoke();
		}

		protected override void OnPanelDestroy()
		{
		}

		private void FunctionForwardButtonOnClick(GameObject go)
		{
			_webViewBehavior.GoBack();
		}

		private void FunctionNextButtonOnClick(GameObject go)
		{
			_webViewBehavior.GoFoward();
		}

		private void FunctionCloseButtonOnClick(GameObject go)
		{
			SingletonBase<PanelManager>.Instance.ClosePanel("panel_url");
		}

		private void CheckAndSetButtonEnable()
		{
			_btnForward.isEnabled = _webViewBehavior.CanGoBack();
			_btnNext.isEnabled = _webViewBehavior.CanGoForward();
		}

		private void LoadDefaultUrl()
		{
			_webViewBehavior.LoadURL(_homeUrl);
			CheckAndSetButtonEnable();
		}

		private IEnumerator<float> GetGameHelperUrlReq()
		{
			GetGameHelperUrlRequest gameHelperReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<GetGameHelperUrlRequest>(0f, new object[0]);
			if (gameHelperReq.Error == null)
			{
				gameHelperReq.Execute();
			}
			while (!gameHelperReq.IsDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (gameHelperReq.Error != null)
			{
				Debug.LogError(gameHelperReq.Error.Message);
				SingletonBase<PanelManager>.Instance.ClosePanel("panel_url");
			}
			else
			{
				_homeUrl = gameHelperReq.GameHelperUrl;
				Debug.Log("## GetGameHelperUrl " + _homeUrl);
			}
			LoadDefaultUrl();
			_webViewDone = true;
			_webViewBehavior.SetVisibility(state: true);
		}

		public void OnLoadStart(string url)
		{
			Debug.Log("[GameHelper]  OnLoadStart NewUrl:" + url + "  /  NowUrl:" + _nowUrl);
		}

		public void OnLoadFinish(string url)
		{
			_nowUrl = url;
			Debug.Log("[GameHelper]  OnLoadFinish NewUrl:" + url + "  /  NowUrl:" + _nowUrl);
		}

		public void OnLoadFail(string url)
		{
			Debug.Log("[GameHelper]  OnLoadFail NewUrl:" + url + "  /  NowUrl:" + _nowUrl);
		}
	}
}
