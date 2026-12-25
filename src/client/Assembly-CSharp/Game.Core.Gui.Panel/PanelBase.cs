using System;
using Game.Common;
using Game.Core.Common;
using Game.Core.Scene;
using Game.Gui.Panel;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Core.Gui.Panel
{
	public abstract class PanelBase : PanelRes
	{
		[SerializeField]
		private AudioClip _enableAudioClip;

		[SerializeField]
		private AudioClip _disableAudioClip;

		private bool _mbDidAdjScale;

		public bool IsActive => base.gameObject.activeInHierarchy;

		protected SceneBase SceneParent { get; private set; }

		protected PanelBase PanelParent { get; private set; }

		public UIPanel NGUIPanel
		{
			get
			{
				if ((bool)base.gameObject)
				{
					return base.gameObject.GetComponent<UIPanel>();
				}
				return null;
			}
		}

		protected virtual bool NeedShrinkSizeOnScreenSet => false;

		protected virtual bool IsUseCommBackground => false;

		protected virtual bool IsCommBgClipping => false;

		public virtual void SetParent(MonoBehaviour parent)
		{
			bool flag = false;
			SceneBase sceneBase = parent as SceneBase;
			if (sceneBase != null)
			{
				SceneParent = sceneBase;
				flag = true;
			}
			if (flag)
			{
				OnParentSetted();
				return;
			}
			PanelBase panelBase = parent as PanelBase;
			if (panelBase != null)
			{
				PanelParent = panelBase;
				flag = true;
			}
			if (flag)
			{
				OnParentSetted();
				return;
			}
			Log.Warn("This parent type({0}) is not SceneBase and not PanelBase.", parent.GetType());
		}

		public void SetActive(bool active)
		{
			base.gameObject.SetGoActive(active);
			OnSetActive(active);
		}

		protected abstract void OnPanelAwake();

		protected abstract void OnPanelStart();

		protected abstract void OnPanelEnable(object[] customParameters);

		protected abstract void OnPanelDisable();

		protected abstract void OnPanelDestroy();

		protected virtual void OnParentSetted()
		{
		}

		protected virtual void OnSetActive(bool active)
		{
		}

		protected override void Awake()
		{
			base.Awake();
			OnPanelAwake();
			OnPanelAwakeExt();
		}

		private void Start()
		{
			OnPanelStart();
		}

		protected virtual void OnEnable()
		{
			PanelManager panelManager = null;
			panelManager = BR.GCorePanelMgr;
			if (panelManager == null)
			{
				return;
			}
			panelManager.DoOnBeforeEnable(base.name);
			PlaySound(_enableAudioClip);
			object[] customParameters = panelManager.GetCustomParameters(base.name);
			try
			{
				OnPanelEnable(customParameters);
				DoGamePlayEnableExt();
			}
			catch (Exception ex)
			{
				Debug.LogError($"介面{base.name}啟動發生異常! 錯誤:{ex.Message} 追蹤:{ex.StackTrace}", this);
			}
		}

		protected virtual void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				PlaySound(_disableAudioClip);
				OnPanelDisable();
				DoGamePlayDisableExt();
			}
		}

		protected override void OnDestroy()
		{
			Timing.KillCoroutines(GetInstanceID());
			if (!GameRuntime.IsShuttingDown)
			{
				DoGamePlayDestroyExt();
				OnPanelDestroy();
			}
			base.OnDestroy();
		}

		protected void PlaySound(AudioClip audio)
		{
			if ((bool)audio)
			{
				float volume = ((!GameRuntime.IsShuttingDown) ? (ClientPrefs.AUDIO_SETTING.SfxVolume * 1f) : 1f);
				NGUITools.PlaySound(audio, volume);
			}
		}

		private void OnPanelAwakeExt()
		{
			if (!(this is CCommPanel))
			{
				DoShrinkOnAwake();
			}
		}

		private void DoGamePlayEnableExt()
		{
			if (!(this is CCommPanel))
			{
				DoEnableCommBackground();
				if ((bool)BR.GPanelMgr)
				{
					BR.GPanelMgr.OnCallPanelDo(base.name);
				}
			}
		}

		private void DoGamePlayDisableExt()
		{
			if (!(this is CCommPanel))
			{
				if ((bool)BR.GPanelMgr)
				{
					BR.GPanelMgr.OnPanelDisableRemoveReturnEvent(this);
				}
				DoDisableCommBackground();
				if ((bool)BR.GPanelMgr)
				{
					BR.GPanelMgr.DoRecToClosed(this);
				}
			}
		}

		private void DoGamePlayDestroyExt()
		{
			if (!(this is CCommPanel) && (bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.DelPanelAliveRef(this);
			}
		}

		private void DoShrinkOnAwake()
		{
			if (!(this is CCommPanel) && !_mbDidAdjScale && NeedShrinkSizeOnScreenSet)
			{
				float fullUIShrinkScale = GScreenCamAdjustor.FullUIShrinkScale;
				if (!(fullUIShrinkScale > 1f))
				{
					_mbDidAdjScale = true;
					base.transform.localScale = new Vector3(base.transform.localScale.x * fullUIShrinkScale, base.transform.localScale.y * fullUIShrinkScale, base.transform.localScale.z * fullUIShrinkScale);
				}
			}
		}

		private void DoEnableCommBackground()
		{
			if (IsUseCommBackground)
			{
				BR.GPanelMgr.DoSwitchCommBackground(bActive: true, this, IsCommBgClipping);
			}
		}

		protected void DoDisableCommBackground()
		{
			if (IsUseCommBackground)
			{
				BR.GPanelMgr.DoSwitchCommBackground(bActive: false, this, IsCommBgClipping);
			}
		}
	}
}
