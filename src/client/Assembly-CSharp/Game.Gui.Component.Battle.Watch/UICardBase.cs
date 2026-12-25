using Game.Core.Common;
using Game.Design;
using Game.Player.Battle;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Battle.Watch
{
	public abstract class UICardBase : MonoBehaviour
	{
		private const int UNKNOWN_TEXT_ID = 9515;

		private const string UNKNOWN_TEXT = "？？？";

		protected RoleData Role { get; private set; }

		protected bool Visible { get; private set; }

		protected string UnknownString { get; private set; }

		protected bool IsConquering { get; private set; }

		public void SetData(RoleData role, bool visible)
		{
			Role = role;
			Visible = visible;
			OnDataUpdate();
		}

		public virtual void Refresh()
		{
		}

		private void Awake()
		{
			if (RTDesignUtil.TextForm.HasRow(9515))
			{
				UnknownString = RTDesignUtil.TextForm.GetRow(9515).Text;
			}
			else
			{
				UnknownString = "？？？";
			}
			IsConquering = SingletonBase<PlayerBattle>.Instance.Type == BattleType.Conquering;
			OnAwake();
		}

		private void Start()
		{
			OnStart();
		}

		private void Update()
		{
			OnUpdate();
		}

		protected abstract void OnAwake();

		protected abstract void OnStart();

		protected abstract void OnUpdate();

		protected abstract void OnDataUpdate();
	}
}
