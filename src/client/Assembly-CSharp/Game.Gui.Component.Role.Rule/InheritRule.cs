using Game.Design;
using Game.Player.Role;

namespace Game.Gui.Component.Role.Rule
{
	public class InheritRule : UIRoleRule
	{
		public enum CheckCanSetType
		{
			OK,
			NoChar,
			NonRegular,
			NoBase,
			SameCharBase,
			SameCharOther,
			SameAsBase,
			ReturnTypeDiff,
			IsLegend
		}

		private RoleData _baseData;

		private RoleData _selectData;

		private UIInherit.UIInheritStep _ruleStep = UIInherit.UIInheritStep.LeftRole;

		public void SetBaseRole(RoleData baseData)
		{
			_baseData = baseData;
		}

		public void SetSelectRole(RoleData selData)
		{
			_selectData = selData;
		}

		public void SetInheritStep(UIInherit.UIInheritStep step)
		{
			_ruleStep = step;
		}

		public static CheckCanSetType CheckCanSet(RoleData baseData, RoleData otherData, RoleData selfData, UIInherit.UIInheritStep step)
		{
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(selfData.id);
			if (!row.IsAvailable())
			{
				return CheckCanSetType.NoChar;
			}
			if (row.NonRegular)
			{
				return CheckCanSetType.NonRegular;
			}
			if (row.ReturnType < 0)
			{
				return CheckCanSetType.IsLegend;
			}
			switch (step)
			{
			case UIInherit.UIInheritStep.LeftRole:
				if (baseData != null && baseData.uid.Equals(selfData.uid))
				{
					return CheckCanSetType.SameCharBase;
				}
				break;
			case UIInherit.UIInheritStep.RightRole:
				if (baseData == null)
				{
					return CheckCanSetType.NoBase;
				}
				if (baseData.uid.Equals(selfData.uid))
				{
					return CheckCanSetType.SameCharBase;
				}
				if (otherData != null && otherData.uid.Equals(selfData.uid))
				{
					return CheckCanSetType.SameCharOther;
				}
				if (baseData.uid.Equals(selfData.uid))
				{
					return CheckCanSetType.SameAsBase;
				}
				if (row.ReturnType != RTDesignUtil.RoleForm.GetRow(baseData.id).ReturnType)
				{
					return CheckCanSetType.ReturnTypeDiff;
				}
				break;
			case UIInherit.UIInheritStep.Free:
				if (baseData != null && baseData.uid.Equals(selfData.uid))
				{
					return CheckCanSetType.SameCharBase;
				}
				if (otherData != null && otherData.uid.Equals(selfData.uid))
				{
					return CheckCanSetType.SameCharOther;
				}
				break;
			}
			return CheckCanSetType.OK;
		}

		protected override UIRoleType OnParse(UIRoleData data)
		{
			switch (CheckCanSet(_baseData, _selectData, data.Role, _ruleStep))
			{
			case CheckCanSetType.OK:
				return Define.Normal;
			case CheckCanSetType.SameCharBase:
				return Define.Normal | Define.MainSelect;
			case CheckCanSetType.SameCharOther:
				return Define.Normal | Define.Select;
			default:
				return Define.Normal | UIRoleType.Mask;
			}
		}
	}
}
