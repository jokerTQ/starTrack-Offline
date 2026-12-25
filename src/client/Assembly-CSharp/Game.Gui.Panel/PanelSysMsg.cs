using System;
using Game.Common;
using Game.Common.DailyNotifySysMsg;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Common;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelSysMsg : PanelBase
	{
		private TweenCtrl _tweenCtrl;

		private QueryData _curQueryData;

		private ElementCtrlHolder _holder;

		[SerializeField]
		private GameObject dimmerBg;

		[SerializeField]
		private UICheckBox _checkBox;

		private bool _isAlert;

		private int _maskLayer;

		public bool IsWorking => _curQueryData != null;

		public Action OnFinished { get; set; }

		private void OnCloseTweenFinishDo()
		{
			if (_curQueryData != null && _curQueryData.CloseCb != null)
			{
				_curQueryData.CloseCb(_curQueryData.Args);
			}
		}

		public void CloseSysMsg()
		{
			if (base.IsActive)
			{
				_tweenCtrl.PlayTween(forward: false, OnCloseTweenFinishDo);
			}
		}

		public void ShowMsg(QueryData queryData)
		{
			_curQueryData = queryData;
			if (IgnoreDailyNotifySysMsg(queryData))
			{
				ClosePanel();
				return;
			}
			_tweenCtrl.SetTweenGroup(queryData.TweenGroup);
			_holder.Launch(queryData);
		}

		private bool IgnoreDailyNotifySysMsg(QueryData queryData)
		{
			if (_checkBox == null)
			{
				return false;
			}
			_checkBox.gameObject.SetGoActive(bActive: false);
			if (_curQueryData == null)
			{
				return false;
			}
			if (queryData.DailyNotifyKey != string.Empty)
			{
				if (DailyNotifySysMsg.IsIgnoreDailyNotifySysMsg(queryData.DailyNotifyKey))
				{
					if (queryData.DailyNotifyCb != null)
					{
						queryData.DailyNotifyCb(_curQueryData.Args);
					}
					return true;
				}
				_checkBox.Value = false;
				_checkBox.gameObject.SetGoActive(bActive: true);
			}
			return false;
		}

		public void DimmerBgController(bool isDimmerBg)
		{
			dimmerBg.SetActive(isDimmerBg);
		}

		protected override void OnPanelAwake()
		{
			_tweenCtrl = new TweenCtrl(base.gameObject, ClosePanel, null, bDisabledPlayOn: true);
			_holder = base.gameObject.GetOrAddComponent<ElementCtrlHolder>();
			_holder.DelayCb = DelayToDoAction;
			_holder.Init(_tweenCtrl);
			_maskLayer = base.gameObject.layer;
		}

		protected override void OnPanelStart()
		{
		}

		private void Update()
		{
			if (_maskLayer != base.gameObject.layer && !_isAlert)
			{
				_isAlert = true;
				Log.Warn("panel sys msg lay has been changed :{0} => {1}", _maskLayer, base.gameObject.layer);
			}
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			if (base.gameObject.layer != _maskLayer)
			{
				Log.Warn("sysmsg panel's layer is not equal to {0}(now:{1}), reset!!", _maskLayer, base.gameObject.layer);
				NGUITools.SetLayer(base.gameObject, _maskLayer);
			}
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
			OnFinished = null;
		}

		private void ClosePanel()
		{
			if (_curQueryData.DailyNotifyKey != string.Empty && _checkBox.Value)
			{
				DailyNotifySysMsg.SetLastTime(_curQueryData.DailyNotifyKey);
			}
			_curQueryData = null;
			_holder.Reset();
			if (OnFinished != null)
			{
				OnFinished();
			}
		}

		private void OnDelayTweenFinishDo()
		{
			if (_curQueryData != null && _curQueryData.DelayCb != null)
			{
				_curQueryData.DelayCb(_curQueryData.Args);
			}
		}

		private void DelayToDoAction()
		{
			_tweenCtrl.PlayTween(forward: false, OnDelayTweenFinishDo);
		}
	}
}
