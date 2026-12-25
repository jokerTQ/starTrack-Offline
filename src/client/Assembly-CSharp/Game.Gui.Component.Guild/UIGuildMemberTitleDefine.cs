using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildMemberTitleDefine : MonoBehaviour
	{
		[SerializeField]
		private List<UIGuildMemberTitleDefineItem> _titleInput;

		[SerializeField]
		private UIButton _saveBtn;

		[SerializeField]
		private UIButton _cancelBtn;

		private List<string> _saveList;

		private void Awake()
		{
			_saveList = new List<string>();
			Init();
		}

		private void OnEnable()
		{
			Refresh();
			EventDelegate.Add(_saveBtn.onClick, OnSaveBtnClick);
			EventDelegate.Add(_cancelBtn.onClick, OnCancelBtnClick);
		}

		private void OnDisable()
		{
			EventDelegate.Remove(_saveBtn.onClick, OnSaveBtnClick);
			EventDelegate.Remove(_cancelBtn.onClick, OnCancelBtnClick);
		}

		private void Init()
		{
			for (int i = 0; i < _titleInput.Count; i++)
			{
				_titleInput[i].Init(i);
			}
		}

		private void Refresh()
		{
			for (int i = 0; i < _titleInput.Count; i++)
			{
				_titleInput[i].Refresh();
			}
		}

		private void OnSaveBtnClick()
		{
			_saveList.Clear();
			for (int i = 0; i < _titleInput.Count; i++)
			{
				int index = _titleInput.Count - i - 1;
				if (!_titleInput[index].CheckTitlePass())
				{
					Refresh();
					return;
				}
				_saveList.Add(_titleInput[index].titleInput.value);
			}
			SingletonBase<PlayerGuild>.Instance.RequestServerSetRankLabel(_saveList);
		}

		private void OnCancelBtnClick()
		{
			Refresh();
		}
	}
}
