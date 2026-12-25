using System;
using AReplayKit;
using Game.Common;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component
{
	public class UIReplayKitMgr : IReplayKitCallback
	{
		private const string _PAUSE_SPRITE_1 = "ui_lobby_system_pause_01_vita";

		private const string _PAUSE_SPRITE_2 = "ui_lobby_system_pause_02_vita";

		private const string _RESUME_SPRITE_1 = "ui_lobby_system_play_01_vita";

		private const string _RESUME_SPRITE_2 = "ui_lobby_system_play_02_vita";

		[SerializeField]
		private UICheckBox _cameraBtn;

		[SerializeField]
		private UICheckBox _voiceBtn;

		[SerializeField]
		private UIButton _startLiveBtn;

		[SerializeField]
		private UIButton _stopLiveBtn;

		[SerializeField]
		private UIButton _hideBtn;

		private UIPlayTween _hideTween;

		private bool _isHide = true;

		private EventDelegate.Callback _deActiveBtn;

		private void Awake()
		{
			if (!Broadcast.IsAvailable())
			{
				base.gameObject.SetGoActive(bActive: false);
				return;
			}
			UIEventListener.Get(base.gameObject).onClick = OnLiveClick;
			UIEventListener.Get(_cameraBtn.gameObject).onClick = OnCameraClick;
			UIEventListener.Get(_voiceBtn.gameObject).onClick = OnVoiceClick;
			UIEventListener.Get(_startLiveBtn.gameObject).onClick = OnStartLiveClick;
			UIEventListener.Get(_stopLiveBtn.gameObject).onClick = OnStopLiveClick;
			UIEventListener.Get(_hideBtn.gameObject).onClick = OnHideClick;
			_hideTween = _hideBtn.gameObject.GetComponent<UIPlayTween>();
			_deActiveBtn = delegate
			{
				SetButtonActive(isActive: false);
			};
		}

		private void OnEnable()
		{
			IReplayKitCallback.SetGameObjectName(base.gameObject.name);
			SetOperationBar(Broadcast.IsBroadcasting());
		}

		private void OnDisable()
		{
			if ((bool)_hideTween)
			{
				EventDelegate.Remove(_hideTween.onFinished, _deActiveBtn);
			}
		}

		private void OnLiveClick(GameObject go)
		{
			if (!Broadcast.IsBroadcasting())
			{
				Broadcast.LoadAndPresent();
			}
		}

		private void OnCameraClick(GameObject go)
		{
			ScreenRecorder.SetCameraEnabled(!ScreenRecorder.IsCameraEnabled());
		}

		private void OnVoiceClick(GameObject go)
		{
			ScreenRecorder.SetMicrophoneEnabled(!ScreenRecorder.IsMicrophoneEnabled());
		}

		private void OnStartLiveClick(GameObject go)
		{
			if (Broadcast.IsBroadcasting())
			{
				if (Broadcast.IsPaused())
				{
					Broadcast.ResumeBroadcast();
				}
				else
				{
					Broadcast.PauseBroadcast();
				}
				RefreshUI();
			}
		}

		private void OnStopLiveClick(GameObject go)
		{
			if (Broadcast.IsBroadcasting())
			{
				Broadcast.FinishBroadcast();
			}
		}

		private void OnHideClick(GameObject go)
		{
			_hideTween.Play(_isHide);
			_isHide = !_isHide;
		}

		private void SetOperationBar(bool isActive)
		{
			if (isActive)
			{
				if (!_hideBtn.gameObject.activeSelf)
				{
					SetButtonActive(isActive);
				}
				_hideTween.Play(forward: false);
			}
			else
			{
				_hideTween.Play(forward: false);
				if (_hideBtn.gameObject.activeSelf)
				{
					EventDelegate.Add(_hideTween.onFinished, _deActiveBtn, oneShot: true);
				}
			}
			_isHide = true;
			RefreshUI();
		}

		private void RefreshUI()
		{
			if (_cameraBtn.gameObject.activeSelf)
			{
				_cameraBtn.Value = ScreenRecorder.IsCameraEnabled();
			}
			if (_voiceBtn.gameObject.activeSelf)
			{
				_voiceBtn.Value = ScreenRecorder.IsMicrophoneEnabled();
			}
			if (_startLiveBtn.gameObject.activeSelf)
			{
				if (Broadcast.IsPaused())
				{
					_startLiveBtn.normalSprite = "ui_lobby_system_play_01_vita";
					_startLiveBtn.hoverSprite = "ui_lobby_system_play_02_vita";
					_startLiveBtn.pressedSprite = "ui_lobby_system_play_01_vita";
					_startLiveBtn.disabledSprite = "ui_lobby_system_play_01_vita";
				}
				else
				{
					_startLiveBtn.normalSprite = "ui_lobby_system_pause_01_vita";
					_startLiveBtn.hoverSprite = "ui_lobby_system_pause_02_vita";
					_startLiveBtn.pressedSprite = "ui_lobby_system_pause_01_vita";
					_startLiveBtn.disabledSprite = "ui_lobby_system_pause_01_vita";
				}
			}
		}

		private void SetButtonActive(bool isActive)
		{
			_hideBtn.gameObject.SetGoActive(isActive);
			_cameraBtn.gameObject.SetGoActive(isActive);
			_voiceBtn.gameObject.SetGoActive(isActive);
			_startLiveBtn.gameObject.SetGoActive(isActive);
			_stopLiveBtn.gameObject.SetGoActive(isActive);
		}

		private bool IsPermissionDenied(string err)
		{
			return string.Equals(err, "AVAuthorizationStatusDenied") || string.Equals(err, "AVAuthorizationStatusRestricted");
		}

		public override void ScreenRecorder_StartRecordingComplete(string err)
		{
			if (string.IsNullOrEmpty(err))
			{
				IReplayKitCallback.MakeToast(CommonUtil.GetText(200000607));
			}
		}

		public override void ScreenRecorder_StopRecordingComplete(string err)
		{
			if (string.IsNullOrEmpty(err))
			{
				IReplayKitCallback.MakeToast(CommonUtil.GetText(200000608));
			}
		}

		public override void ScreenRecorder_DiscardRecordingComplete(string err)
		{
		}

		public override void ScreenRecorder_EnableCameraComplete(string err)
		{
			RefreshUI();
			if (string.IsNullOrEmpty(err))
			{
				if (_cameraBtn.Value)
				{
					IReplayKitCallback.MakeToast(CommonUtil.GetText(200000603));
				}
				else
				{
					IReplayKitCallback.MakeToast(CommonUtil.GetText(200000604));
				}
			}
			else if (IsPermissionDenied(err))
			{
				IReplayKitCallback.MakeToast(CommonUtil.GetText(200000616));
			}
		}

		public override void ScreenRecorder_EnableMicrophoneComplete(string err)
		{
			RefreshUI();
			if (string.IsNullOrEmpty(err))
			{
				if (_voiceBtn.Value)
				{
					IReplayKitCallback.MakeToast(CommonUtil.GetText(200000605));
				}
				else
				{
					IReplayKitCallback.MakeToast(CommonUtil.GetText(200000606));
				}
			}
			else if (IsPermissionDenied(err))
			{
				IReplayKitCallback.MakeToast(CommonUtil.GetText(200000615));
			}
		}

		public override void ScreenRecorder_DidStopRecordingWithError(string err)
		{
		}

		public override void ScreenRecorder_PreviewControllerDidFinish(string _)
		{
		}

		public override void BroadcastActivityViewController_LoadComplete(string err)
		{
			if (err != null && err.Equals("already broadcasting"))
			{
				IReplayKitCallback.MakeToast(CommonUtil.GetText(200000609));
			}
		}

		public override void BroadcastActivityViewController_DidFinish(string err)
		{
			if (string.IsNullOrEmpty(err))
			{
				Broadcast.StartBroadcast();
			}
		}

		public override void Broadcast_StartBroadcastComplete(string err)
		{
			if (string.IsNullOrEmpty(err))
			{
				ScreenRecorder.SetCameraPreviewPositionAndSize(10, 10, 160, 120);
				IReplayKitCallback.MakeToast(CommonUtil.GetText(200000610));
				SetOperationBar(isActive: true);
			}
			else
			{
				BR.GSceneMgr.ShowConfirmMsg(200000614, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		public override void Broadcast_FinishBroadcastComplete(string err)
		{
			if (string.IsNullOrEmpty(err))
			{
				IReplayKitCallback.MakeToast(CommonUtil.GetText(200000611));
				SetOperationBar(isActive: false);
			}
		}

		public override void Broadcast_PauseBroadcastComplete(string err)
		{
			if (string.IsNullOrEmpty(err))
			{
				IReplayKitCallback.MakeToast(CommonUtil.GetText(200000612));
				SetOperationBar(isActive: true);
			}
		}

		public override void Broadcast_ResumeBroadcastComplete(string err)
		{
			if (string.IsNullOrEmpty(err))
			{
				IReplayKitCallback.MakeToast(CommonUtil.GetText(200000613));
				SetOperationBar(isActive: true);
			}
		}

		public override void BroadcastController_DidFinishWithError(string err)
		{
			SetOperationBar(isActive: false);
			BR.GSceneMgr.ShowConfirmMsg(200000614, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
		}

		public override void BroadcastController_DidUpdateServiceInfo(string info)
		{
		}

		public override void DebugLog(string loginfo)
		{
		}
	}
}
