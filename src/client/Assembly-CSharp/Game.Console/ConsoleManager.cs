using System.Collections.Generic;
using CodeStage.AdvancedFPSCounter;
using CodeStage.AdvancedFPSCounter.Labels;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Core.Extension;
using Game.Gui.Component.Common.Remote;
using Game.Player.General;
using UnityEngine;

namespace Game.Console
{
	public class ConsoleManager : SingletonBase<ConsoleManager>
	{
		[SerializeField]
		private ConsoleTabBtn _prefabBtn;

		[SerializeField]
		private UIGrid _grid;

		[SerializeField]
		private GameObject _PanelTabs;

		[SerializeField]
		private GameObject _PanelBg;

		[SerializeField]
		private GameObject _BtnShowup;

		[SerializeField]
		private KeyCode _openableKey = KeyCode.Escape;

		[SerializeField]
		private List<GameObject> _consoles;

		private bool _isDeveloping;

		private bool _isVisible;

		private int _currentConsoleId;

		private bool _isEnable => Debug.isDebugBuild || _isDeveloping || SingletonBase<PlayerGeneral>.Instance.GmEnabled || SingletonBase<PlayerGeneral>.Instance.ConsoleEnabled;

		public bool IsEnableGameConsole => _isEnable;

		public void Switch()
		{
			if (_isEnable)
			{
				_isVisible = !_isVisible;
				_PanelTabs.SetGoActive(_isVisible);
				_PanelBg.SetGoActive(_isVisible);
				switchConsole(_currentConsoleId);
			}
		}

		private void Awake()
		{
			SingletonBase<ConsoleManager>.Touch();
		}

		private void Start()
		{
			for (int i = 0; i < _consoles.Count; i++)
			{
				ConsoleTabBtn consoleTabBtn = (ConsoleTabBtn)Object.Instantiate(_prefabBtn);
				consoleTabBtn.Id = i;
				consoleTabBtn.OnClickCb = switchConsole;
				consoleTabBtn.transform.SetParent(_grid.transform, worldPositionStays: false);
				_grid.AddChild(consoleTabBtn.transform);
			}
		}

		private void Update()
		{
			if (_isEnable)
			{
				if (Input.GetKeyUp(_openableKey))
				{
					Switch();
				}
				else if (RemoteInput.GetKeyUp(RemoteKey.Down, RemoteKey.L1))
				{
					Switch();
				}
			}
		}

		public void CheckBtnShowup()
		{
			if (!_isEnable)
			{
				return;
			}
			_BtnShowup.SetGoActive(bActive: true);
			if (AFPSCounter.Instance == null)
			{
				AFPSCounter.AddToScene();
				AFPSCounter instance = AFPSCounter.Instance;
				if (instance != null)
				{
					instance.gameObject.SetLayer(5);
					instance.name = typeof(AFPSCounter).Name;
					instance.keepAlive = true;
					instance.OperationMode = AFPSCounterOperationMode.Normal;
					instance.FontSize = 15;
					instance.fpsCounter.Enabled = true;
					instance.fpsCounter.Anchor = LabelAnchor.LowerRight;
					instance.fpsCounter.UpdateInterval = 0.5f;
					instance.fpsCounter.AverageFromSamples = 50;
					instance.fpsCounter.ShowMinMax = false;
					instance.fpsCounter.resetAverageOnNewScene = true;
					instance.fpsCounter.resetMinMaxOnNewScene = true;
					instance.memoryCounter.Enabled = true;
					instance.memoryCounter.Anchor = LabelAnchor.LowerRight;
					instance.memoryCounter.PreciseValues = false;
					instance.memoryCounter.TotalReserved = false;
					instance.memoryCounter.MonoUsage = true;
					instance.memoryCounter.Allocated = true;
					instance.deviceInfoCounter.Enabled = false;
					instance.deviceInfoCounter.Anchor = LabelAnchor.LowerLeft;
				}
				else
				{
					Debug.LogWarning("NG!, AFPSCounter");
				}
			}
		}

		public void CheckIsDeveloping()
		{
			if (SingletonBase<ConfigManager>.Instance.HasConfig<ConfigPatch>())
			{
				ConfigPatch config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigPatch>();
				if (config.HasPatchServer(config.PatchServerDefault))
				{
					PatchServer defaultPatchServer = config.GetDefaultPatchServer();
					string host = defaultPatchServer.Host;
					if (host.StartsWith("10.1.") || host.StartsWith("192.168."))
					{
						_isDeveloping = true;
					}
				}
			}
			else
			{
				Debug.LogWarning("NG!");
			}
			CheckBtnShowup();
		}

		private void switchConsole(int id)
		{
			if (!isLegalID(id))
			{
				Debug.LogWarning("NG!");
			}
			else if (_isVisible)
			{
				if (_currentConsoleId != id)
				{
					_consoles[_currentConsoleId].SetGoActive(bActive: false);
					_currentConsoleId = id;
				}
				_consoles[id].SetGoActive(bActive: true);
				for (int i = 0; i < _consoles.Count; i++)
				{
					GameObject gameObject = _grid.GetChild(i).gameObject;
					gameObject.GetComponentInChildren<UIButton>().isEnabled = ((id != i) ? true : false);
					gameObject.GetComponentInChildren<UILabel>().color = ((id != i) ? Color.white : Color.red);
				}
				_BtnShowup.GetComponentInChildren<UILabel>().text = ">>";
			}
			else
			{
				_consoles[_currentConsoleId].SetGoActive(bActive: false);
				_BtnShowup.GetComponentInChildren<UILabel>().text = "<<";
			}
		}

		private bool isLegalID(int id)
		{
			return id >= 0 && id < _consoles.Count;
		}
	}
}
