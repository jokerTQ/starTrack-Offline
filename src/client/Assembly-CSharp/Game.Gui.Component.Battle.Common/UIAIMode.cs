using System.Collections.Generic;
using Game.Core.Common;
using Game.Gui.Panel;
using Game.Player.Battle;
using UnityEngine;

namespace Game.Gui.Component.Battle.Common
{
	public class UIAIMode : MonoBehaviour
	{
		private const float _show_delay_time = 0.5f;

		[SerializeField]
		private List<AIModeConf> _aIMode;

		[SerializeField]
		private UIWidget _widget;

		private int _index;

		private int _aiModeCount;

		private PanelChat _panelChat;

		public PanelChat PanelChat
		{
			get
			{
				return _panelChat;
			}
			set
			{
				_panelChat = value;
			}
		}

		public void Show()
		{
			_widget.alpha = 1f;
		}

		public void DelayShow()
		{
			Invoke("Show", 0.5f);
		}

		public void Hide()
		{
			_widget.alpha = 0f;
		}

		public void OnBtnClick()
		{
			ChangeAIMode(_index + 1);
		}

		private void Start()
		{
			if (_aIMode.Count < 1)
			{
				base.gameObject.SetGoActive(bActive: false);
				return;
			}
			for (int i = 0; i < _aIMode.Count; i++)
			{
				if (_aIMode[i].AIMode == SingletonBase<PlayerBattle>.Instance.AiMode)
				{
					_index = i;
					_aIMode[i].gameObject.SetGoActive(bActive: true);
				}
				else
				{
					_aIMode[i].gameObject.SetGoActive(bActive: false);
				}
			}
			_aiModeCount = _aIMode.Count;
		}

		private void OnEnable()
		{
			Debug.Log("ui mode on enable");
			SingletonBase<PlayerBattle>.Instance.Event.AddNotExistListener(24, OnServerRequestActionReply);
		}

		private void OnDisable()
		{
			Debug.Log("ui mode on disable");
			SingletonBase<PlayerBattle>.Instance.Event.RemoveExistListener(24, OnServerRequestActionReply);
		}

		private void ChangeAIMode(int mode)
		{
			if (_aiModeCount != 0)
			{
				_aIMode[_index].gameObject.SetGoActive(bActive: false);
				int index = mode % _aiModeCount;
				_index = index;
				BattleAiMode aIMode = _aIMode[_index].AIMode;
				SingletonBase<PlayerBattle>.Instance.AiMode = aIMode;
				_aIMode[_index].gameObject.SetGoActive(bActive: true);
			}
		}

		private void CheckOpenPanelChat(BattleAiMode aiMode)
		{
			switch (aiMode)
			{
			case BattleAiMode.None:
				PanelChat.OnCloseChatRoomClick();
				break;
			case BattleAiMode.Complex:
				PanelChat.ChatRoomType = PanelChat.ShowType.Medium;
				break;
			}
		}

		private void OnServerRequestActionReply(BattleEvent evt)
		{
			if (evt.EventArg != null && evt.EventArg is int)
			{
				int num = (int)evt.EventArg;
				if (_index != num)
				{
					ChangeAIMode(num);
				}
			}
		}
	}
}
