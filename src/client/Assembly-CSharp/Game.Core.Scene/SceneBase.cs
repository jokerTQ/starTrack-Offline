using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Scene.Module;
using UnityEngine;

namespace Game.Core.Scene
{
	public abstract class SceneBase : MonoBehaviour
	{
		private EventDispatcher<SceneEvent> _dispatcher = new EventDispatcher<SceneEvent>();

		protected ISceneHandler sceneHandler;

		private SceneProgressRecorder _progressRecorder;

		public SceneProgressRecorder ProgressRecoder
		{
			get
			{
				if (_progressRecorder == null)
				{
					_progressRecorder = CreateLoader();
				}
				return _progressRecorder;
			}
		}

		public abstract string SceneName { get; }

		public bool IsActive => base.gameObject.activeInHierarchy;

		public EventDispatcher<SceneEvent> Dispatcher
		{
			get
			{
				if (_dispatcher == null)
				{
					_dispatcher = new EventDispatcher<SceneEvent>();
				}
				return _dispatcher;
			}
		}

		public void InitScene()
		{
			if (sceneHandler == null)
			{
				sceneHandler = CreateHandler();
				sceneHandler.Initial(this);
				OnHandlerInit();
			}
			if (_progressRecorder == null)
			{
				_progressRecorder = CreateLoader();
			}
		}

		public void LaunchScene()
		{
			ProgressRecoder.Done();
		}

		public void SetActive(bool active)
		{
			if (base.gameObject.activeSelf != active)
			{
				base.gameObject.SetGoActive(active);
			}
			else if (active && base.gameObject.activeSelf)
			{
				OnEnable();
			}
		}

		public virtual void SceneSwitched()
		{
			sceneHandler.OnBaseSwitched();
			OnSceneSwitched();
		}

		public void Preload()
		{
			InitScene();
			ProgressRecoder.IsPreload = true;
			ProgressRecoder.Reset();
			sceneHandler.OnBasePreload();
			OnScenePreload();
		}

		public void Unload()
		{
			sceneHandler.OnBaseUnload();
			_progressRecorder.IsUnloaded = true;
			OnSceneUnload();
		}

		protected abstract void OnSceneAwake();

		protected abstract void OnSceneStart();

		protected abstract void OnSceneUpdate();

		protected abstract void OnSceneEnabled();

		protected abstract void OnSceneDisabled();

		protected abstract void OnSceneDestroy();

		protected virtual void OnSceneUnload()
		{
		}

		protected virtual void OnScenePreload()
		{
		}

		protected virtual void OnSceneSwitched()
		{
		}

		protected virtual void OnSceneCreate()
		{
		}

		protected abstract ISceneHandler CreateHandler();

		protected virtual SceneProgressRecorder CreateLoader()
		{
			return new SceneProgressRecorder();
		}

		protected abstract void OnHandlerInit();

		private void Awake()
		{
			InitScene();
			sceneHandler.OnBaseAwake();
			OnSceneAwake();
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				_progressRecorder = null;
				sceneHandler.OnBaseDestroy();
				sceneHandler = null;
				_progressRecorder = null;
				_dispatcher = null;
				OnSceneDestroy();
				if ((bool)BR.GPanelMgr)
				{
					BR.GPanelMgr.DelPanelAliveRef(this);
				}
			}
		}

		private void Start()
		{
			sceneHandler.OnBaseStart();
			OnSceneStart();
		}

		private void Update()
		{
			if (sceneHandler != null)
			{
				sceneHandler.OnBaseUpdate();
			}
			OnSceneUpdate();
		}

		private void OnEnable()
		{
			_progressRecorder.IsUnloaded = false;
			_progressRecorder.Progress = 0f;
			sceneHandler.OnBaseEnabled();
			OnSceneEnabled();
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				sceneHandler.OnBaseDisabled();
				OnSceneDisabled();
			}
		}

		public bool CheckPanelCtrlStartOrReserve(string strPanelName)
		{
			if (this is MainSceneBase)
			{
				return ((MainSceneHandler)sceneHandler).MainScenePanelCtrl.GetStartOrReserve(strPanelName);
			}
			return ((SubSceneHandler)sceneHandler).SubScenePanelCtrl.GetStartOrReserve(strPanelName);
		}
	}
}
