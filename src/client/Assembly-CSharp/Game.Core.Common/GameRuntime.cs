using System;
using System.Collections.Generic;
using Game.Core.Extension;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Core.Common
{
	public sealed class GameRuntime : SingletonBase<GameRuntime>
	{
		private static bool _developmentMode = true;

		private static bool _shuttingDown = false;

		private static Guid _lastLoadedSceneUid = Guid.Empty;

		private static string _lastLoadedSceneName = string.Empty;

		public static bool IsDevelopmentMode
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool IsShuttingDown => _shuttingDown;

		public static Guid LastLoadedSceneUid
		{
			get
			{
				return _lastLoadedSceneUid;
			}
			set
			{
				_lastLoadedSceneUid = value;
			}
		}

		public static string LastLoadedSceneName
		{
			get
			{
				return _lastLoadedSceneName;
			}
			set
			{
				_lastLoadedSceneName = value;
			}
		}

		public void AddGameGlobalComponents()
		{
			AddGlobalComponents();
		}

		public T GetGlobalComponent<T>() where T : Component
		{
			return base.gameObject.GetOrAddComponent<T>();
		}

		private void Awake()
		{
			Application.runInBackground = true;
		}

		private void OnApplicationQuit()
		{
			_shuttingDown = true;
		}

		private void AddGlobalComponents()
		{
			List<System.Type> s_GameGlobalAttrs = ScanUtil_AutoGen.S_GameGlobalAttrs;
			for (int i = 0; i < s_GameGlobalAttrs.Count; i++)
			{
				base.gameObject.GetOrAddComponent(s_GameGlobalAttrs[i]);
			}
			SingletonBase<RemoteClickableButtonManager>.Touch();
		}
	}
}
