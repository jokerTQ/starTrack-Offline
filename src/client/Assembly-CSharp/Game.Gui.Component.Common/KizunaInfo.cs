using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Player.Role;

namespace Game.Gui.Component.Common
{
	public class KizunaInfo
	{
		private List<RoleData> _kizunaMembers;

		private int _id;

		private string _name;

		private string _desc;

		private List<int> _roleGroup;

		public string Name => _name;

		public string Desc => _desc;

		public List<RoleData> KizunaMembers
		{
			get
			{
				if (_kizunaMembers == null)
				{
					_kizunaMembers = new List<RoleData>();
					for (int i = 0; i < _roleGroup.Count; i++)
					{
						int groupId = _roleGroup[i];
						List<int> roleIdListByGroupId = RTDesignUtil.RoleForm.GetRoleIdListByGroupId(groupId);
						if (roleIdListByGroupId.Count != 0)
						{
							RoleData item = SingletonBase<PlayerRole>.Instance.CreateDummyRole(roleIdListByGroupId[0], 1);
							_kizunaMembers.Add(item);
						}
					}
				}
				return _kizunaMembers;
			}
		}

		public int KizunaID => _id;

		public KizunaInfo(R_DesignKizunaRow row)
		{
			_id = row.Id;
			_name = row.NameStr;
			_desc = row.DescStr;
			_roleGroup = row.RoleGroup;
		}

		public void SortKizunzMemberToFrist(RoleData role)
		{
			for (int i = 0; i < KizunaMembers.Count; i++)
			{
				if (role.id == KizunaMembers[i].id)
				{
					RoleData value = KizunaMembers[0];
					KizunaMembers[0] = KizunaMembers[i];
					KizunaMembers[i] = value;
					break;
				}
			}
		}
	}
}
