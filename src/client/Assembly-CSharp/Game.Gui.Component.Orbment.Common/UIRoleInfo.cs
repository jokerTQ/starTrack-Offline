using System;
using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	public sealed class UIRoleInfo : MonoBehaviour
	{
		[Serializable]
		public sealed class RoleAttrLabel
		{
			[SerializeField]
			public RoleAttribute attr;

			[SerializeField]
			public UILabel value;

			[SerializeField]
			public UIDiffNumber diff;
		}

		[SerializeField]
		private UILabel _name;

		[SerializeField]
		private UISprite _portrait;

		[SerializeField]
		private UILabel _lv;

		[SerializeField]
		private RoleAttrLabel[] _attrs;

		[SerializeField]
		private UISprite _spElement;

		[SerializeField]
		private RarityComponent _rarityComponent;

		private RoleData _role;

		private RoleData _roleToDiff;

		public RoleData Role
		{
			get
			{
				return _role;
			}
			set
			{
				if (value == null || Role != value)
				{
					_role = value;
					UpdateName();
					UpdatePortrait();
					UpdateLv();
					UpdateAttrs();
					UpdateElement();
					UpdateRarity();
					UpdateRoleInfo();
				}
			}
		}

		public RoleData RoleToDiff
		{
			get
			{
				return _roleToDiff;
			}
			set
			{
				if (RoleToDiff != value)
				{
					_roleToDiff = value;
				}
				UpdateAttrsDiff();
			}
		}

		public void SetRole(RoleData newRole)
		{
			_role = newRole;
			UpdateRoleInfo();
		}

		private void UpdateRoleInfo()
		{
			if (Role != null)
			{
				UpdateName();
				UpdatePortrait();
				UpdateLv();
				UpdateAttrs();
			}
		}

		private void UpdateName()
		{
			if (!(_name == null))
			{
				_name.text = Role.Name;
			}
		}

		private void UpdatePortrait()
		{
			if (!(_portrait == null))
			{
				AtlasUtil.LoadAtlas(Role.Portrait110, _portrait);
			}
		}

		[MonoScriptCheckerWhiteList]
		private void UpdateLv()
		{
			if (!(_lv == null))
			{
				_lv.text = Role.level.ToString();
			}
		}

		private void UpdateAttrs()
		{
			for (int i = 0; i < _attrs.Length; i++)
			{
				RoleAttrLabel roleAttrLabel = _attrs[i];
				int num = (int)Role.GetAttribute(roleAttrLabel.attr);
				roleAttrLabel.value.text = num.ToString();
				roleAttrLabel.diff.gameObject.SetGoActive(bActive: false);
			}
		}

		private void UpdateAttrsDiff()
		{
			if (RoleToDiff == null)
			{
				return;
			}
			for (int i = 0; i < _attrs.Length; i++)
			{
				RoleAttrLabel roleAttrLabel = _attrs[i];
				if (!(roleAttrLabel.diff == null))
				{
					int v = (int)Role.GetAttribute(roleAttrLabel.attr);
					int v2 = (int)RoleToDiff.GetAttribute(roleAttrLabel.attr);
					roleAttrLabel.diff.Diff(v, v2);
					roleAttrLabel.diff.gameObject.SetGoActive(bActive: true);
				}
			}
		}

		private void UpdateElement()
		{
			if (!(_spElement == null))
			{
				CommonUtil.SetElementSprite(_spElement, Role.Element);
			}
		}

		private void UpdateRarity()
		{
			if (!(_rarityComponent == null))
			{
				_rarityComponent.SetRarity(Role);
			}
		}
	}
}
