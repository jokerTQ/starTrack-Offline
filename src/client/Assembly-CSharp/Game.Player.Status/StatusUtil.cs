using Game.Design;
using Game.Player.Common;
using Game.Player.Role;
using UnityEngine;

namespace Game.Player.Status
{
	public static class StatusUtil
	{
		public static bool IsInGroup(int groupId, int statusId)
		{
			if (RTDesignUtil.StatusGroupForm.HasGroup(groupId))
			{
				foreach (StatusGroupCriterion item in RTDesignUtil.StatusGroupForm.GetGroup(groupId).IterateCriterion())
				{
					if (item.HasId() && item.Id == statusId)
					{
						return true;
					}
				}
			}
			return false;
		}

		public static bool IsAttrCapReached(RoleAttribute attrId, ValueType vType, int v)
		{
			switch (vType)
			{
			case ValueType.Point:
				return IsAttrPointCapReached(attrId, v);
			case ValueType.Percent:
				return IsAttrPercentCapReached(attrId, v);
			default:
				return false;
			}
		}

		public static bool IsAttrPointCapReached(RoleAttribute attrId, int v)
		{
			int num = (StatusDefine.ATTR_CAP_POINT.ContainsKey(attrId) ? StatusDefine.ATTR_CAP_POINT[attrId] : 0);
			return num != -1 && v >= num;
		}

		public static bool IsAttrPercentCapReached(RoleAttribute attrId, int v)
		{
			int num = (StatusDefine.ATTR_CAP_PERCENT.ContainsKey(attrId) ? StatusDefine.ATTR_CAP_PERCENT[attrId] : 0);
			return num != -1 && v >= num;
		}

		public static int CapAttr(RoleAttribute attrId, ValueType vType, int v)
		{
			switch (vType)
			{
			case ValueType.Point:
				return CapAttrPoint(attrId, v);
			case ValueType.Percent:
				return CapAttrPercent(attrId, v);
			default:
				return 0;
			}
		}

		public static int CapAttrPoint(RoleAttribute attrId, int v)
		{
			int num = (StatusDefine.ATTR_CAP_POINT.ContainsKey(attrId) ? StatusDefine.ATTR_CAP_POINT[attrId] : 0);
			return (num == -1) ? v : Mathf.Clamp(v, 0, num);
		}

		public static int CapAttrPercent(RoleAttribute attrId, int v)
		{
			int num = (StatusDefine.ATTR_CAP_PERCENT.ContainsKey(attrId) ? StatusDefine.ATTR_CAP_PERCENT[attrId] : 0);
			return (num == -1) ? v : Mathf.Clamp(v, 0, num);
		}
	}
}
