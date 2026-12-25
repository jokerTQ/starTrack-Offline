using System;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.PanelFormation
{
	public abstract class FormationRoleBase : MonoBehaviour
	{
		[NonSerialized]
		public ClickState clickState;

		[NonSerialized]
		public SortType sortType;

		public UISprite spLocked;

		private Action<FormationRoleBase> _charInfoOnClickAction;

		public RoleData Role { get; set; }

		public void SetCharInfoOnClickAction(Action<FormationRoleBase> action)
		{
			_charInfoOnClickAction = action;
		}

		public abstract void SetRole(RoleData role);

		protected virtual void OnClickAfterBase()
		{
		}

		public virtual void ResetRole()
		{
			Role = null;
		}

		private void Awake()
		{
			if (spLocked == null)
			{
				Log.Warn("spLocked is null, {0}.", NGUITools.GetHierarchy(base.gameObject));
			}
		}

		protected void OnClick()
		{
			if (Role == null)
			{
				return;
			}
			switch (clickState)
			{
			case ClickState.Idle:
				if (_charInfoOnClickAction != null)
				{
					_charInfoOnClickAction(this);
				}
				break;
			case ClickState.Lock:
				if (spLocked != null)
				{
					Role.locked = !Role.locked;
					spLocked.gameObject.SetGoActive(Role.locked);
				}
				break;
			default:
				Log.Warn("Unknown click status {0}", clickState);
				OnClickAfterBase();
				break;
			}
		}
	}
}
