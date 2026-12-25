#define LOG_DEBUG
using System.Collections.Generic;
using Game.Core.Gui.Panel;
using Game.Res;
using TitanUtil;
using UnityEngine;

namespace Game.Common
{
	public class PanelResHandler : MonoBehaviour
	{
		private List<string> _panels;

		private ResAgent _panelResAgent;

		private float _deltaTime;

		private float FPS = 50f;

		private float _fps;

		private List<float> _timeTemp = new List<float>();

		private bool IsEnable { get; set; }

		private bool DeBug => false;

		public void StartLoad()
		{
			IsEnable = true;
		}

		private void Awake()
		{
			_panels = PanelResDefine.GetPanelNames();
			GameObject gameObject = new GameObject("PanelRes");
			gameObject.transform.SetParent(base.transform);
			_panelResAgent = gameObject.AddComponent<ResAgent>();
			_panelResAgent.CallBack = OnResAgentFinished;
		}

		private void Update()
		{
			if (IsEnable)
			{
				CalculateFPS();
				LoadPanel();
			}
		}

		private void CalculateFPS()
		{
			_deltaTime += (Time.deltaTime - _deltaTime) * 0.1f;
			_fps = 1f / _deltaTime;
		}

		private void LoadPanel()
		{
			if (!_panelResAgent.IsAgentExecuting && !(_fps < FPS))
			{
				string text = _panels[0];
				_panels.Remove(text);
				PanelResCmd cmd = new PanelResCmd(text);
				_panelResAgent.AddCommand(ResType.Panel, text, cmd);
				_panelResAgent.ExecuteAllCmd(0f);
				_timeTemp.Add(Time.realtimeSinceStartup);
			}
		}

		private void OnResAgentFinished()
		{
			_panelResAgent.ResetProgress();
			if (_panels.Count > 0)
			{
				return;
			}
			IsEnable = false;
			if (DeBug)
			{
				string arg = " *********** PanelResHandler All Done!! *********** ";
				float num = 0f;
				for (int i = 1; i < _timeTemp.Count; i++)
				{
					float num2 = _timeTemp[i] - _timeTemp[i - 1];
					num += num2;
					arg = $"{arg}\n Gap: {num2}";
				}
				num /= (float)(_timeTemp.Count - 1);
				arg = $"{arg}\n Sum: {num}";
				Log.Debug(arg);
			}
		}
	}
}
