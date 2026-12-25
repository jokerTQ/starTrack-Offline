using Game.Player.Role;

namespace Game.Gui.Component.Battle.Watch
{
	public class UIEquipmentCard : UICardBase
	{
		private UIEquipmentBase[] _equipments;

		protected override void OnAwake()
		{
		}

		protected override void OnStart()
		{
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnDataUpdate()
		{
			if (base.Visible)
			{
				SetEquipment(base.Role);
			}
			else
			{
				SetEquipment(null);
			}
		}

		private void SetEquipment(RoleData data)
		{
			if (_equipments == null)
			{
				_equipments = GetComponentsInChildren<UIEquipmentBase>(includeInactive: true);
			}
			for (int i = 0; i < _equipments.Length; i++)
			{
				_equipments[i].SetData(data);
			}
		}
	}
}
