using System.Collections.Generic;
using Game.Design;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleSupAddValueCtrl : UIRoleBase
	{
		private const float _c_tween_delay_base = 0.2f;

		[SerializeField]
		private List<UIRoleSupAddValue> _listSupAddValue;

		private bool _isFirstExcute = true;

		private bool _isInit;

		public override int Flag => 1048576;

		private void OnEnable()
		{
			InitSupValue();
		}

		private void OnDisable()
		{
			_isInit = false;
		}

		public override void OnResetTeamRole()
		{
			_isFirstExcute = true;
		}

		protected override void OnSetData()
		{
			if (_listSupAddValue != null)
			{
				if (_isFirstExcute)
				{
					_isFirstExcute = false;
					SetAddValue();
				}
				else if (_isInit)
				{
					DoAddValueShow();
				}
			}
		}

		private void InitSupValue()
		{
			if (base.Data == null)
			{
				return;
			}
			RoleData role = base.Data.Role;
			int id = 0;
			float num = 0f;
			for (int i = 0; i < _listSupAddValue.Count; i++)
			{
				UIRoleSupAddValue uIRoleSupAddValue = _listSupAddValue[i];
				uIRoleSupAddValue.ValueType = (SupAddValue)i;
				uIRoleSupAddValue.tweenDelayTime = num + (float)i * 0.2f;
				switch (uIRoleSupAddValue.ValueType)
				{
				case SupAddValue.Hp:
					uIRoleSupAddValue.AddValue = role.DummySupAddHp;
					id = 2000847;
					break;
				case SupAddValue.Ep:
					uIRoleSupAddValue.AddValue = role.DummySupAddEp;
					id = 2000848;
					break;
				case SupAddValue.Str:
					uIRoleSupAddValue.AddValue = role.DummySupAddStr;
					id = 2000849;
					break;
				case SupAddValue.Def:
					uIRoleSupAddValue.AddValue = role.DummySupAddDef;
					id = 2000850;
					break;
				case SupAddValue.Ats:
					uIRoleSupAddValue.AddValue = role.DummySupAddAts;
					id = 2000851;
					break;
				case SupAddValue.Adf:
					uIRoleSupAddValue.AddValue = role.DummySupAddAdf;
					id = 2000852;
					break;
				}
				uIRoleSupAddValue.StrValueType = RTDesignUtil.TextForm.GetText(id);
				uIRoleSupAddValue.Init();
			}
			if (!_isInit)
			{
				_isInit = true;
			}
		}

		private void SetAddValue()
		{
			RoleData role = base.Data.Role;
			if (role == null)
			{
				return;
			}
			for (int i = 0; i < _listSupAddValue.Count; i++)
			{
				UIRoleSupAddValue uIRoleSupAddValue = _listSupAddValue[i];
				switch (uIRoleSupAddValue.ValueType)
				{
				case SupAddValue.Hp:
					uIRoleSupAddValue.AddValue = role.DummySupAddHp;
					break;
				case SupAddValue.Ep:
					uIRoleSupAddValue.AddValue = role.DummySupAddEp;
					break;
				case SupAddValue.Str:
					uIRoleSupAddValue.AddValue = role.DummySupAddStr;
					break;
				case SupAddValue.Def:
					uIRoleSupAddValue.AddValue = role.DummySupAddDef;
					break;
				case SupAddValue.Ats:
					uIRoleSupAddValue.AddValue = role.DummySupAddAts;
					break;
				case SupAddValue.Adf:
					uIRoleSupAddValue.AddValue = role.DummySupAddAdf;
					break;
				}
			}
		}

		private void DoAddValueShow()
		{
			RoleData role = base.Data.Role;
			if (role == null)
			{
				return;
			}
			for (int i = 0; i < _listSupAddValue.Count; i++)
			{
				UIRoleSupAddValue uIRoleSupAddValue = _listSupAddValue[i];
				switch (uIRoleSupAddValue.ValueType)
				{
				case SupAddValue.Hp:
					uIRoleSupAddValue.Show(role.DummySupAddHp);
					break;
				case SupAddValue.Ep:
					uIRoleSupAddValue.Show(role.DummySupAddEp);
					break;
				case SupAddValue.Str:
					uIRoleSupAddValue.Show(role.DummySupAddStr);
					break;
				case SupAddValue.Def:
					uIRoleSupAddValue.Show(role.DummySupAddDef);
					break;
				case SupAddValue.Ats:
					uIRoleSupAddValue.Show(role.DummySupAddAts);
					break;
				case SupAddValue.Adf:
					uIRoleSupAddValue.Show(role.DummySupAddAdf);
					break;
				}
			}
		}
	}
}
