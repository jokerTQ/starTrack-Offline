using UnityEngine;

namespace Game.Gui.Component.Role
{
	public abstract class UIRoleBase : MonoBehaviour
	{
		protected UIRoleData Data { get; private set; }

		public virtual bool Enable
		{
			get
			{
				return base.gameObject.activeInHierarchy;
			}
			set
			{
				base.gameObject.SetGoActive(value);
			}
		}

		public abstract int Flag { get; }

		public void SetData(UIRoleData data)
		{
			Data = data;
			OnSetData();
		}

		public void ResetTeamRole()
		{
			OnResetTeamRole();
		}

		public virtual void OnResetTeamRole()
		{
		}

		protected abstract void OnSetData();
	}
}
