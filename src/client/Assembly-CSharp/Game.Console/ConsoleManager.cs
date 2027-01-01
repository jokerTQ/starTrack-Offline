using System.Collections.Generic;
using CodeStage.AdvancedFPSCounter;
using CodeStage.AdvancedFPSCounter.Labels;
using Game.Conf;
using Game.Console.Save;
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
			InstallSaveConsole();
			InstallBattleExitConsole();
		}

		/// <summary>
		/// 运行时拼出「存档 / 读档」页（Game.Console.Save.UISaveConsole），当最后一个页签挂进来。
		/// 官方 Prefab 里没有这一页，所以控件全部从现有页签里拷：背景拷 7 ServerConsole 的
		/// Sprite_bg，按钮/文字拷 1 TitanConsole 的 enter_btn。找不到模板就跳过，不影响其它页签。
		/// </summary>
		private void InstallSaveConsole()
		{
			if (_consoles == null || _consoles.Count == 0 || _prefabBtn == null)
			{
				return;
			}
			if (transform.Find("8 SaveConsole") != null)
			{
				return;
			}
			GameObject serverConsole = null;
			GameObject titanConsole = null;
			for (int i = 0; i < _consoles.Count; i++)
			{
				if (_consoles[i] == null)
				{
					continue;
				}
				if (_consoles[i].name == "7 ServerConsole")
				{
					serverConsole = _consoles[i];
				}
				else if (_consoles[i].name == "1 TitanConsole")
				{
					titanConsole = _consoles[i];
				}
			}
			if (serverConsole == null || titanConsole == null)
			{
				Debug.LogWarning("save console: templates not found");
				return;
			}
			Transform bgTemplate = serverConsole.transform.Find("Sprite_bg");
			Transform buttonTemplate = titanConsole.transform.Find("Console/enter_btn");
			if (bgTemplate == null || buttonTemplate == null)
			{
				Debug.LogWarning("save console: templates not found");
				return;
			}
			UIPanel panelTemplate = serverConsole.GetComponent<UIPanel>();
			try
			{
				UISaveConsole saveConsole = UISaveConsole.Create(transform, bgTemplate.gameObject, buttonTemplate.gameObject, panelTemplate);
				AddRuntimeConsole(saveConsole.gameObject, "存档");
			}
			catch (System.Exception ex)
			{
				// 存档页是运行时拼的，任何异常都只跳过这一页，不能把 Start 里其它页签的初始化带崩。
				Debug.LogWarning("save console: install failed: " + ex);
				Transform broken = transform.Find("8 SaveConsole");
				if (broken != null)
				{
					Object.Destroy(broken.gameObject);
				}
			}
		}

		/// <summary>
		/// 运行时拼出「退出」页（Game.Console.Battle.UIBattleExitConsole）：测试卡死时的应急退出，
		/// 发 `battle exit` 让服务端放弃当前战斗并清恢复记录，然后客户端自动重启回登录页。
		/// </summary>
		private void InstallBattleExitConsole()
		{
			if (_consoles == null || _consoles.Count == 0 || _prefabBtn == null)
			{
				return;
			}
			if (transform.Find("10 BattleExitConsole") != null)
			{
				return;
			}
			GameObject serverConsole = null;
			GameObject titanConsole = null;
			for (int i = 0; i < _consoles.Count; i++)
			{
				if (_consoles[i] == null)
				{
					continue;
				}
				if (_consoles[i].name == "7 ServerConsole")
				{
					serverConsole = _consoles[i];
				}
				else if (_consoles[i].name == "1 TitanConsole")
				{
					titanConsole = _consoles[i];
				}
			}
			if (serverConsole == null || titanConsole == null)
			{
				Debug.LogWarning("battle exit console: templates not found");
				return;
			}
			Transform bgTemplate = serverConsole.transform.Find("Sprite_bg");
			Transform buttonTemplate = titanConsole.transform.Find("Console/enter_btn");
			if (bgTemplate == null || buttonTemplate == null)
			{
				Debug.LogWarning("battle exit console: templates not found");
				return;
			}
			UIPanel panelTemplate = serverConsole.GetComponent<UIPanel>();
			try
			{
				Game.Console.Battle.UIBattleExitConsole exitConsole =
					Game.Console.Battle.UIBattleExitConsole.Create(transform, bgTemplate.gameObject, buttonTemplate.gameObject, panelTemplate);
				AddRuntimeConsole(exitConsole.gameObject, "退出");
			}
			catch (System.Exception ex)
			{
				Debug.LogWarning("battle exit console: install failed: " + ex);
				Transform broken = transform.Find("10 BattleExitConsole");
				if (broken != null)
				{
					Object.Destroy(broken.gameObject);
				}
			}
		}

		/// <summary>
		/// 把一个运行时做出来的页挂到页签栏最后：和 Prefab 里那几页一样进 _consoles、在 _grid 里
		/// 建一个 ConsoleTabBtn，页签文字用传进来的名字（switchConsole 只按序号染红/白，不改文字）。
		/// </summary>
		public int AddRuntimeConsole(GameObject console, string tabText)
		{
			_consoles.Add(console);
			int id = _consoles.Count - 1;
			ConsoleTabBtn tab = (ConsoleTabBtn)Object.Instantiate(_prefabBtn);
			tab.Id = id;
			tab.OnClickCb = switchConsole;
			tab.transform.SetParent(_grid.transform, worldPositionStays: false);
			_grid.AddChild(tab.transform);
			UILabel label = FindLabel(tab.gameObject);
			if (label != null)
			{
				label.text = tabText;
			}
			return id;
		}

		private static UILabel FindLabel(GameObject root)
		{
			if (root == null)
			{
				return null;
			}
			UILabel label = root.GetComponent<UILabel>();
			if (label != null)
			{
				return label;
			}
			Transform tr = root.transform;
			for (int i = 0; i < tr.childCount; i++)
			{
				label = FindLabel(tr.GetChild(i).gameObject);
				if (label != null)
				{
					return label;
				}
			}
			return null;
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
