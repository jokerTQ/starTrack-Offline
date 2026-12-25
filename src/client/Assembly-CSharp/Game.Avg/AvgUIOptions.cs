using System.Collections.Generic;
using Game.Avg.Event;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Extension;
using Game.Design;
using UnityEngine;

namespace Game.Avg
{
	public class AvgUIOptions : MonoBehaviour
	{
		public EventDispatcher<AvgUIOptionsEvent> Event = new EventDispatcher<AvgUIOptionsEvent>();

		public UIButton[] Buttons = new UIButton[5];

		private UISprite[] _btnSprs;

		private UILabel[] _btnLbls;

		private bool _initDone;

		public int SelectedIndex { get; private set; }

		public string SelectedText { get; private set; }

		public bool Active
		{
			set
			{
				base.gameObject.SetGoActive(value);
			}
		}

		public int Depth
		{
			set
			{
				if (!_initDone)
				{
					Init();
				}
				for (int i = 0; i < Buttons.Length; i++)
				{
					_btnSprs[i].depth = value;
					_btnLbls[i].depth = value + 1;
				}
			}
		}

		private void OnEnable()
		{
			if (!_initDone)
			{
				Init();
			}
		}

		private void OnDestroy()
		{
			UnInit();
			if (Event != null)
			{
				Event.Dispose();
			}
		}

		private bool InitSingleton()
		{
			if (GameRuntime.IsShuttingDown)
			{
				return false;
			}
			return true;
		}

		private void Init()
		{
			if (!_initDone)
			{
				_initDone = true;
				_btnSprs = new UISprite[Buttons.Length];
				_btnLbls = new UILabel[Buttons.Length];
				for (int i = 0; i < Buttons.Length; i++)
				{
					_btnSprs[i] = Buttons[i].transform.FindChild("Background").GetComponent<UISprite>();
					_btnLbls[i] = Buttons[i].transform.FindChild("Label").GetComponent<UILabel>();
					Buttons[i].gameObject.SetGoActive(bActive: false);
					Buttons[i].gameObject.GetOrAddComponent<UIEventListener>().onClick = OnBtnClick;
				}
			}
		}

		private void UnInit()
		{
			if (_initDone)
			{
				_btnSprs = null;
				_btnLbls = null;
				_initDone = false;
			}
		}

		private string GetDialogue(int id)
		{
			InitSingleton();
			return RTDesignUtil.TextForm.GetText(id);
		}

		public void DataBind(List<Option> dataSource)
		{
			if (!_initDone)
			{
				Init();
			}
			SelectedIndex = -1;
			for (int i = 0; i < dataSource.Count; i++)
			{
				_btnLbls[i].text = GetDialogue(dataSource[i].strID);
				Buttons[i].gameObject.SetGoActive(bActive: true);
			}
		}

		private void OnBtnClick(GameObject go)
		{
			for (int i = 0; i < Buttons.Length; i++)
			{
				if (Buttons[i].gameObject == go)
				{
					SelectedIndex = i;
					SelectedText = _btnLbls[i].text;
				}
				Buttons[i].gameObject.SetGoActive(bActive: false);
			}
			Event.Dispatch(1, new AvgUIOptionsEvent());
		}
	}
}
