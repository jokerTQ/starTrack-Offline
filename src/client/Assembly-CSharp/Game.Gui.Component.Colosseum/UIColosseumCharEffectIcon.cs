using Game.Common;
using Game.Design;
using Game.Player.Common;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIColosseumCharEffectIcon : MonoBehaviour
	{
		[SerializeField]
		private UISprite _spChar;

		[SerializeField]
		private UISprite _spElement;

		private int _roleID;

		public void SetRole(int roleID)
		{
			_roleID = roleID;
			UpdateUI();
		}

		private void UpdateUI()
		{
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(_roleID);
			R_DesignRoleModelInfoRow row2 = RTDesignUtil.RoleModelInfoForm.GetRow(row.ModelInfo);
			if ((bool)_spElement)
			{
				CommonUtil.SetElementSprite(_spElement, (ElementType)row.Element);
			}
			if ((bool)_spChar)
			{
				AtlasUtil.LoadAtlas(row2.Portrait110, _spChar);
			}
		}
	}
}
