using System;
using System.Collections.Generic;
using Defines;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Panel;
using MovementEffects;
using UnityEngine;

namespace Game.Core.Scene.Module
{
	internal abstract class BaseSceneSwitcher : MonoBehaviour
	{
		private const byte C_SwitchCountToGC_LOW = 2;

		private const byte C_SwitchCountToGC_MID = 5;

		private const byte C_SwitchCountToGC_HI = 9;

		private IEnumerator<float> _newProcedureRoutine;

		protected IEnumerator<float> sceneCoroutine;

		protected SceneBase curScene;

		private PanelLoadingBase _panelLoading;

		private static byte _sby_switchedCount;

		public SceneBase CurScene => curScene;

		public PanelLoadingBase PanelLoading
		{
			get
			{
				return _panelLoading;
			}
			set
			{
				_panelLoading = value;
			}
		}

		protected abstract void OnStart(SwitcherSetting setting);

		protected abstract void OnStop();

		protected abstract void OnClear();

		protected virtual void OnSwitchDone(SwitcherSetting setting)
		{
		}

		public void Clear()
		{
			if (_newProcedureRoutine != null)
			{
				Timing.KillCoroutines(GetInstanceID(), "_newProcedureRoutine");
			}
			_newProcedureRoutine = null;
			if (sceneCoroutine != null)
			{
				Timing.KillCoroutines(GetInstanceID(), "sceneCoroutine");
			}
			sceneCoroutine = null;
			curScene = null;
			_panelLoading = null;
			OnClear();
		}

		public virtual void SetCurScene(SceneBase scene)
		{
			curScene = scene;
		}

		public void StartSwitch(SwitcherSetting setting)
		{
			PrepareLoadingPanel(setting);
			BuildProcedure(setting);
		}

		public void StartSwitch(SwitcherSetting setting, bool showLoading)
		{
			PrepareLoadingPanel(setting, showLoading);
			BuildProcedure(setting);
		}

		private void PrepareLoadingPanel(SwitcherSetting setting)
		{
			if (setting.LoadingPanelName != string.Empty)
			{
				if (_panelLoading != null)
				{
					if (_panelLoading.name == setting.LoadingPanelName)
					{
						return;
					}
					Debug.Log($"BaseSceneSwitcher::PrepareLoadingPanel: Open different loading panel close now using loading panel old name: {PanelLoading.name}, new name: {setting.LoadingPanelName}");
					CloseNowUsingLoadingPanel();
				}
				OpenLoadingPanel(setting);
			}
			else if (!(PanelLoading == null))
			{
				CloseNowUsingLoadingPanel();
			}
		}

		private void PrepareLoadingPanel(SwitcherSetting setting, bool showLoading)
		{
			if (!showLoading)
			{
				if (_panelLoading != null)
				{
					if (_panelLoading.name == setting.LoadingPanelName)
					{
						return;
					}
					Debug.Log($"BaseSceneSwitcher::PrepareLoadingPanel: Open different loading panel close now using loading panel old name: {PanelLoading.name}, new name: {setting.LoadingPanelName}");
					CloseNowUsingLoadingPanel();
				}
				OpenLoadingPanel(setting, showLoading);
			}
			else if (!(PanelLoading == null))
			{
				CloseNowUsingLoadingPanel();
			}
		}

		private void BuildProcedure(SwitcherSetting setting)
		{
			if (sceneCoroutine == null)
			{
				BuildAndStartProcedure(setting);
				return;
			}
			_newProcedureRoutine = NewProcedure(setting);
			Timing.RunCoroutine(_newProcedureRoutine, GetInstanceID(), "_newProcedureRoutine");
		}

		private void CloseNowUsingLoadingPanel()
		{
			if (PanelLoading != null)
			{
				BR.GCorePanelMgr.ClosePanel(PanelLoading.name);
				PanelLoading = null;
			}
		}

		private void OpenLoadingPanel(SwitcherSetting setting)
		{
			PanelTool.OpenLoadingPanel(setting.LoadingPanelName, setting.PanelAnchor);
			_panelLoading = BR.GCorePanelMgr.GetPanel<PanelLoadingBase>(setting.LoadingPanelName);
			_panelLoading.DoFlyIn();
		}

		private void OpenLoadingPanel(SwitcherSetting setting, bool showLoading)
		{
			if (showLoading)
			{
				PanelTool.OpenLoadingPanel(setting.LoadingPanelName, setting.PanelAnchor);
			}
			else
			{
				PanelTool.OpenLoadingPanel(showLoading, setting.LoadingPanelName, setting.PanelAnchor);
			}
			_panelLoading = BR.GCorePanelMgr.GetPanel<PanelLoadingBase>(setting.LoadingPanelName);
			if ((bool)_panelLoading)
			{
				_panelLoading.DoFlyIn();
			}
		}

		private void BuildAndStartProcedure(SwitcherSetting setting)
		{
			OnStart(setting);
			sceneCoroutine = DoSwitch(setting);
			Timing.RunCoroutine(sceneCoroutine, GetInstanceID(), "sceneCoroutine");
		}

		private IEnumerator<float> NewProcedure(SwitcherSetting setting)
		{
			Debug.Log("BaseSceneSwitcher::NewProcedure: previous procedure still running, stop it and new one");
			if (sceneCoroutine != null)
			{
				StopSwitch();
			}
			if (setting.ShowLoading())
			{
				PanelLoading.Reset();
				while (!PanelLoading.ResetDone())
				{
					yield return Timing.WaitForOneFrame;
				}
			}
			Timing.KillCoroutines(GetInstanceID(), "_newProcedureRoutine");
			BuildAndStartProcedure(setting);
		}

		private IEnumerator<float> DoSwitch(SwitcherSetting setting)
		{
			GC.Collect();
			CoroutineAggregator aggregator = GetAggregatorPack(setting);
			IEnumerator<float> enumurator = aggregator.ExecuteAll();
			while (enumurator.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			UnityEngine.Object.DestroyImmediate(aggregator);
			OnSwitchDone(setting);
		}

		protected virtual CoroutineAggregator GetAggregatorPack(SwitcherSetting setting)
		{
			CoroutineAggregator coroutineAggregator = CoroutineAggregator.Create(GetType().Name + " cor to: " + setting.SceneName);
			coroutineAggregator.AddCoroutine(GetFlyInRoutine(setting).Excute(setting));
			if (setting.UseUnloadOnUsed)
			{
				coroutineAggregator.AddCoroutine(WaitUnloading(setting), 1);
			}
			coroutineAggregator.AddCoroutine(WaitLoading(setting), 2);
			coroutineAggregator.AddCoroutine(WaitUnloading(setting), 3);
			coroutineAggregator.AddCoroutine(GetRunDoneRoutine(setting).Excute(setting), 4);
			coroutineAggregator.AddCoroutine(GetFlyOutRoutine(setting).Excute(setting), 5);
			coroutineAggregator.AddCoroutine(SwitchComplete(setting), 6);
			return coroutineAggregator;
		}

		public void StopSwitch()
		{
			OnStop();
			Timing.KillCoroutines(GetInstanceID(), "sceneCoroutine");
		}

		public bool IsRunning()
		{
			return (sceneCoroutine != null) ? true : false;
		}

		public IEnumerator<float> GetCoroutine()
		{
			return sceneCoroutine;
		}

		protected static void SwitchedCheckGC()
		{
			E_LvHighLow efficacyPolicy = BR.EfficacyPolicy;
			byte b = 9;
			switch (efficacyPolicy)
			{
			case E_LvHighLow.Low:
				b = 2;
				break;
			case E_LvHighLow.Medium:
				b = 5;
				break;
			}
			if (++_sby_switchedCount >= b)
			{
				BR.DoHeavyReleaseOnce();
				_sby_switchedCount = 0;
			}
		}

		protected virtual ISwitchRoutine GetFlyInRoutine(SwitcherSetting setting)
		{
			return new WaitPanelFlyInRoutine(PanelLoading);
		}

		protected abstract IEnumerator<float> WaitLoading(SwitcherSetting setting);

		protected virtual IEnumerator<float> WaitUnloading(SwitcherSetting setting)
		{
			yield break;
		}

		protected virtual ISwitchRoutine GetRunDoneRoutine(SwitcherSetting setting)
		{
			return new WaitPanelRunDone(PanelLoading);
		}

		protected virtual ISwitchRoutine GetFlyOutRoutine(SwitcherSetting setting)
		{
			return new WaitPanelFlyOut(PanelLoading);
		}

		protected abstract IEnumerator<float> SwitchComplete(SwitcherSetting setting);
	}
}
