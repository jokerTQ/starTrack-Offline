using System.Collections.Generic;

namespace Game.Player.Role
{
	public class EquipmentItemTypeComparer : IEqualityComparer<EquipmentItemType>
	{
		private static EquipmentItemTypeComparer _Inst;

		public static EquipmentItemTypeComparer CommInst
		{
			get
			{
				if (_Inst == null)
				{
					_Inst = new EquipmentItemTypeComparer();
				}
				return _Inst;
			}
		}

		public bool Equals(EquipmentItemType x, EquipmentItemType y)
		{
			return x == y;
		}

		public int GetHashCode(EquipmentItemType x)
		{
			return (int)x;
		}
	}
}
