using Game.Battle.Role;
using Game.Common;
using Game.Gui.Component.Common.Bar;
using UnityEngine;

namespace Game.Gui.Component.Battle.Change
{
	public class UIChangeRoleInfo : MonoBehaviour
	{
		[SerializeField]
		private UILabel _roleName;

		[SerializeField]
		private UILabel _roleLevel;

		[SerializeField]
		private UILabel _roleClass;

		[SerializeField]
		private UIBarCtrl _hpBar;

		[SerializeField]
		private UIBarCtrl _epBar;

		[SerializeField]
		private UIBarCtrl _cpBar;

		[SerializeField]
		private UISprite _face;

		[SerializeField]
		private UISprite _spElement;

		public void SetData(BattleUnit unit)
		{
			_roleName.text = unit.Property.Name;
			_roleLevel.text = unit.Property.Level.Lv.ToString();
			_roleClass.text = GetRoleClass(unit);
			_hpBar.SetValue(unit.Property.Hp, unit.Property.MaxHp);
			_epBar.SetValue(unit.Property.Ep, unit.Property.MaxEp);
			_cpBar.SetValue(unit.Property.Cp, unit.Property.MaxCp);
			_face.atlas = unit.Atlas;
			_face.spriteName = "exp_protrait";
			SetElementIcon(unit);
		}

		private string GetRoleClass(BattleUnit unit)
		{
			return CommonUtil.GetRoleClassTextString(unit.Property.Data.Class);
		}

		private void SetElementIcon(BattleUnit unit)
		{
			CommonUtil.SetElementSprite(_spElement, unit.Property.Data.Element);
		}
	}
}
