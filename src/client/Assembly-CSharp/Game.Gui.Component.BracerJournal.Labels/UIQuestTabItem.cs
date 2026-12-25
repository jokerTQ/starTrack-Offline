using System;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Design;
using Game.Player.Quest;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.Labels
{
	public class UIQuestTabItem : MonoBehaviour
	{
		[SerializeField]
		private UIButton _background;

		[SerializeField]
		private UISprite _questState;

		[SerializeField]
		private UILabel _label;

		private R_DesignBooktabsRow _row;

		private Action<int> _onClickAction;

		private void Awake()
		{
			_background.gameObject.GetOrAddComponent<UIEventListener>().onClick = TabOnClick;
		}

		private void TabOnClick(GameObject go)
		{
			if (_onClickAction != null && _row.IsAvailable())
			{
				_onClickAction(_row.Id);
			}
		}

		public void SetOnClickAction(Action<int> action)
		{
			_onClickAction = action;
		}

		public void SetBookTabRow(R_DesignBooktabsRow row)
		{
			_row = row;
			ShowInfo();
		}

		private void ShowInfo()
		{
			if (!_row.IsAvailable())
			{
				ClearInfo();
				Log.Warn("Null row info");
			}
			else
			{
				SetLabelTabTitle();
				SetSpriteQuestStatus();
				SetSpriteBackGround();
			}
		}

		private void ClearInfo()
		{
			_label.text = string.Empty;
			_questState.gameObject.SetGoActive(bActive: false);
		}

		private void SetLabelTabTitle()
		{
			_label.text = RTDesignUtil.TextForm.GetText(_row.Text);
		}

		private void SetSpriteQuestStatus()
		{
			_questState.gameObject.SetGoActive(bActive: false);
			if (_row.Titlelevel == 2)
			{
				Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(_row.Param);
				if (quest.Status == QuestStatus.Completed)
				{
					_questState.gameObject.SetGoActive(bActive: true);
					_questState.spriteName = "sprite_QuestComplete";
				}
				else if (quest.Status == QuestStatus.Failed)
				{
					_questState.gameObject.SetGoActive(bActive: true);
					_questState.spriteName = "sprite_QuestFailed";
				}
				else if (quest.AllStepsCompleted)
				{
					_questState.gameObject.SetGoActive(bActive: true);
					_questState.spriteName = "sprite_QuestReady";
				}
			}
		}

		private void SetSpriteBackGround()
		{
			if (_row.Titlelevel == 1)
			{
				_background.normalSprite = "btn_MainItem";
			}
			else
			{
				_background.normalSprite = "btn_SubItem";
			}
		}
	}
}
