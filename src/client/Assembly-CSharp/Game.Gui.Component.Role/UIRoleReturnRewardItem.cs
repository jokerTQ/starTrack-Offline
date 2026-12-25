using Game.Design;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleReturnRewardItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel _name;

		[SerializeField]
		private UILabel _amount;

		public void SetItem(int id, int amount)
		{
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(id);
			_amount.text = amount.ToString();
			_name.text = row.ItemName;
		}
	}
}
