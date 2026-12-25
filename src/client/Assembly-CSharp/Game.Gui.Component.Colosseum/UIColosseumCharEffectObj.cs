using System.Collections.Generic;
using Game.Design;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIColosseumCharEffectObj : MonoBehaviour
	{
		[SerializeField]
		private UILabel _lbCharName;

		[SerializeField]
		private List<UIColosseumCharEffectIcon> _listCharEffectIcon;

		private int _roleId;

		public void UpdateRole(int roleId)
		{
			_roleId = roleId;
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(_roleId);
			R_DesignRoleModelInfoRow row2 = RTDesignUtil.RoleModelInfoForm.GetRow(row.ModelInfo);
			_lbCharName.text = row2.Name;
			SetAvatarRoleIcon(_roleId);
			base.gameObject.SetGoActive(bActive: true);
		}

		private void SetAvatarRoleIcon(int groupId)
		{
			Dictionary<int, Dictionary<int, int>> dictionary = ((!RTDesignUtil.RoleForm.AvatarLookUp.ContainsKey(groupId)) ? new Dictionary<int, Dictionary<int, int>>() : RTDesignUtil.RoleForm.AvatarLookUp[groupId]);
			Dictionary<int, int> dictionary2 = ((!dictionary.ContainsKey(groupId)) ? new Dictionary<int, int>() : dictionary[groupId]);
			if (dictionary2.Count == 0)
			{
				_listCharEffectIcon[0].SetRole(groupId);
				_listCharEffectIcon[0].gameObject.SetGoActive(bActive: true);
				for (int i = 0; i < _listCharEffectIcon.Count; i++)
				{
					if (i > 0)
					{
						_listCharEffectIcon[i].gameObject.SetGoActive(bActive: false);
					}
				}
				return;
			}
			IEnumerator<KeyValuePair<int, int>> enumerator = dictionary2.GetEnumerator();
			int num = 0;
			while (enumerator.MoveNext())
			{
				if (num + 1 <= _listCharEffectIcon.Count)
				{
					_listCharEffectIcon[num].SetRole(enumerator.Current.Value);
					_listCharEffectIcon[num].gameObject.SetGoActive(bActive: true);
					num++;
				}
			}
			for (int j = 0; j < _listCharEffectIcon.Count; j++)
			{
				if (j + 1 > dictionary2.Count)
				{
					_listCharEffectIcon[j].gameObject.SetGoActive(bActive: false);
				}
			}
		}
	}
}
