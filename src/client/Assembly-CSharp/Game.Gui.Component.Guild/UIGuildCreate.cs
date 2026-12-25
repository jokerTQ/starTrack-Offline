using System;
using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.BraceInput;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildCreate : MonoBehaviour
	{
		[SerializeField]
		private BRInput m_InputName;

		[SerializeField]
		private UIAreaMenu _inputArea;

		[SerializeField]
		private BRInput _inputQQ;

		[SerializeField]
		private BRInput m_InputIntro;

		[SerializeField]
		private GameObject m_BtnCreate;

		private void Awake()
		{
			EventDelegate.Add(m_InputName.onSubmit, OnNameSubmit);
			EventDelegate.Add(_inputQQ.onSubmit, OnQQSubmit);
			EventDelegate.Add(m_InputIntro.onSubmit, OnIntroSubmit);
			UIEventListener.Get(m_BtnCreate).onClick = OnCreateClick;
		}

		public void Init()
		{
			m_InputIntro.SaveValue();
		}

		private bool IsQualification()
		{
			bool flag = true;
			int num = 0;
			if (flag && SingletonBase<PlayerGuild>.Instance.gStatus == GuildStatus.apply)
			{
				num = 609;
				flag = false;
			}
			if (!flag)
			{
				if (num == 609)
				{
					BR.GSceneMgr.ShowConfirmMsg(num, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				}
				else
				{
					UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(CommonUtil.GetText(num));
					BR.GSceneMgr.ShowConfirmMsg(2001251, null, unitSettingOption);
				}
			}
			return flag;
		}

		private bool IsInputPass(BRInput input)
		{
			bool result = true;
			if (input.hasResidue)
			{
				BR.GSceneMgr.ShowConfirmMsg(input.ErrorCode, null, UnitSettingOption.TextFormatParam(input.mResidue));
				result = false;
			}
			return result;
		}

		private bool IsQQPass()
		{
			if (_inputQQ.value != string.Empty)
			{
				if (_inputQQ.value.Length <= 15)
				{
					return true;
				}
				_inputQQ.value = string.Empty;
				_inputQQ.label.text = _inputQQ.value;
				BR.GSceneMgr.ShowConfirmMsg(931, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return false;
			}
			return true;
		}

		private bool IsAreaPass()
		{
			if (_inputArea.AreaID == 0)
			{
				BR.GSceneMgr.ShowConfirmMsg(149, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return false;
			}
			return true;
		}

		private void RequestCreateGuild(UnitSettingOption[] option)
		{
			SingletonBase<PlayerGuild>.Instance.RequestServerCreateGuild(m_InputName.value, m_InputIntro.value, (uint)_inputArea.AreaID, _inputQQ.value);
		}

		private void OnNameSubmit()
		{
			m_InputName.SaveValue();
			if (IsInputPass(m_InputName))
			{
			}
		}

		private void OnQQSubmit()
		{
			_inputQQ.SaveValue();
			if (IsQQPass())
			{
			}
		}

		private void OnIntroSubmit()
		{
			m_InputIntro.SaveValue();
			if (IsInputPass(m_InputIntro))
			{
			}
		}

		private void OnCreateClick(GameObject go)
		{
			m_InputName.Submit();
			if (!m_InputName.hasResidue && IsQQPass())
			{
				m_InputIntro.Submit();
				if (!m_InputIntro.hasResidue && IsAreaPass() && IsQualification())
				{
					UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(m_InputName.value);
					BR.GSceneMgr.ShowConfirmCacelMsg(2001250, RequestCreateGuild, null, unitSettingOption);
				}
			}
		}
	}
}
