using System;
using System.Text.RegularExpressions;
using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.BraceInput;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildMemberTitleDefineItem : MonoBehaviour
	{
		public BRInput titleInput;

		[SerializeField]
		private UILabel _titleName;

		private int _titleIndex;

		private string titleString;

		private void Awake()
		{
			UIEventListener.Get(titleInput.gameObject).onSelect = OnTitleSelect;
		}

		public void Init(int index)
		{
			_titleIndex = index;
			titleString = CommonUtil.GetText(2001229 + indexToRank(_titleIndex + 1));
			_titleName.text = titleString;
			string memberRankLabel = SingletonBase<PlayerGuild>.Instance.GetMemberRankLabel(indexToRank(_titleIndex));
			if (memberRankLabel == string.Empty)
			{
				memberRankLabel = titleString;
			}
			titleInput.value = memberRankLabel;
			titleInput.label.text = memberRankLabel;
		}

		public void Refresh()
		{
			string memberRankLabel = SingletonBase<PlayerGuild>.Instance.GetMemberRankLabel(indexToRank(_titleIndex));
			if (memberRankLabel == string.Empty)
			{
				memberRankLabel = titleString;
			}
			titleInput.value = memberRankLabel;
			titleInput.label.text = memberRankLabel;
		}

		private int indexToRank(int index)
		{
			return 6 - index;
		}

		public bool CheckTitlePass()
		{
			if (titleInput.value == string.Empty)
			{
				titleInput.value = titleString;
				return true;
			}
			if (titleInput.hasResidue)
			{
				BR.GSceneMgr.ShowConfirmMsg(titleInput.ErrorCode, null, UnitSettingOption.TextFormatParam(titleInput.mResidue));
				return false;
			}
			return true;
		}

		private bool CheckSymbol(string message)
		{
			bool result = false;
			string pattern = "\\s*\\p{Sc}?[+-]?\\.*";
			Regex regex = new Regex(pattern);
			string text = regex.Replace(message, string.Empty);
			if (message.Length > text.Length)
			{
				BR.GSceneMgr.ShowConfirmMsg(7015, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				result = true;
			}
			return result;
		}

		private void OnTitleSelect(GameObject go, bool status)
		{
			if (!status)
			{
				titleInput.Submit();
				if (!CheckTitlePass())
				{
					Refresh();
				}
			}
		}
	}
}
