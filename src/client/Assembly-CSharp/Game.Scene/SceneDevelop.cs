using System;
using Game.Core.Common;
using Game.Core.Scene;
using Game.Scene.Tool;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Scene
{
	[Serializable]
	public class SceneDevelop : MainSceneBase
	{
		public enum SceneType
		{
			Main,
			Sub
		}

		private SceneBase scene;

		private SubScenePreloader _preloader;

		[SerializeField]
		private bool _showLoading = true;

		[NonEditableField]
		[SerializeField]
		private string _switchSceneName;

		[SerializeField]
		[NonEditableField]
		private SceneType _sceneType;

		[SerializeField]
		[HideInInspector]
		private bool _needPreload = true;

		public SceneType Type
		{
			get
			{
				return _sceneType;
			}
			set
			{
				_sceneType = value;
			}
		}

		[SerializeField]
		public string SwitchSceneName
		{
			get
			{
				return _switchSceneName;
			}
			set
			{
				_switchSceneName = value;
			}
		}

		public bool NeedPreload
		{
			get
			{
				return _needPreload;
			}
			set
			{
				_needPreload = value;
			}
		}

		protected override void OnSceneSwitched()
		{
		}

		protected override void OnSceneAwake()
		{
		}

		protected override void OnSceneStart()
		{
		}

		protected override void OnSceneUpdate()
		{
		}

		protected override void OnSceneEnabled()
		{
			StartSwitch();
		}

		protected override void OnSceneDisabled()
		{
		}

		protected override void OnSceneDestroy()
		{
		}

		private void OnGUI()
		{
			if (_switchSceneName == string.Empty && GUI.Button(new Rect(0f, 0f, 80f, 25f), "Try Again"))
			{
				StartSwitch();
			}
		}

		private void CheckSwitchSubScene()
		{
			if (Type == SceneType.Sub)
			{
				if (NeedPreload)
				{
					_preloader = new SubScenePreloader(this, SwitchAndLaunchScene);
					_preloader.AddAllSubScenes();
					Timing.RunCoroutine(_preloader.PreloadAll());
				}
				else
				{
					SwitchAndLaunchScene();
				}
			}
		}

		private bool EmptySwitchName()
		{
			if (_switchSceneName == string.Empty)
			{
				Log.Warn("You need set switch name before runtime");
				return true;
			}
			return false;
		}

		private void StartSwitch()
		{
			if (!EmptySwitchName())
			{
				if (Type == SceneType.Main)
				{
					SwitchMainScene();
				}
				else
				{
					CheckSwitchSubScene();
				}
			}
		}

		private void SwitchAndLaunchScene()
		{
			Log.Info("*develop => switch & launch sub scene without loading panel, switch name = {0}", SwitchSceneName);
			SwitchSubScene(SwitchSceneName, showLoading: false);
			LaunchScene();
		}

		private void SwitchMainScene()
		{
			BR.GSceneMgr.SwitchScene(SwitchSceneName, _showLoading);
		}
	}
}
