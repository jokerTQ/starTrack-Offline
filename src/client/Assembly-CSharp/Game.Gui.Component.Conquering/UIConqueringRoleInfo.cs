using Game.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.Common;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Conquering
{
	public class UIConqueringRoleInfo : MonoBehaviour
	{
		[SerializeField]
		private UISprite _spPortrait;

		[SerializeField]
		private UISprite _spElement;

		[SerializeField]
		private UILabel _lbLevel;

		[SerializeField]
		private RarityComponent _rarity;

		[SerializeField]
		private UISprite _spHelperBackGround;

		private int _roleID;

		private int _roleLevel;

		private bool _isHelper;

		public void SetRoleInfo(int roleID, int roleLevel, bool isHelper = false)
		{
			_roleID = roleID;
			_roleLevel = roleLevel;
			_isHelper = isHelper;
			RefreshInfo();
		}

		private void RefreshInfo()
		{
			if (_roleID == 0)
			{
				ActivateInfoObject(active: false);
			}
			else if (RTDesignUtil.RoleForm.HasRow(_roleID))
			{
				ActivateInfoObject(active: true);
				R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(_roleID);
				AtlasUtil.LoadAtlas(RTDesignUtil.RoleModelInfoForm.GetRow(row.ModelInfo).Portrait110, _spPortrait);
				CommonUtil.SetElementSprite(_spElement, (ElementType)row.Element);
				_lbLevel.text = $"{_roleLevel}";
				_rarity.SetRarity(row.InitialRarity, row.Rarity);
				if (_spHelperBackGround != null)
				{
					_spHelperBackGround.alpha = ((!_isHelper) ? 0f : 1f);
				}
			}
			else
			{
				ActivateInfoObject(active: false);
				Debug.LogWarning("Invalid role ID:" + _roleID);
			}
		}

		private void ActivateInfoObject(bool active)
		{
			_spPortrait.gameObject.SetActive(active);
			_spElement.gameObject.SetActive(active);
			_lbLevel.gameObject.SetActive(active);
			_rarity.gameObject.SetActive(active);
			if (_spHelperBackGround != null)
			{
				_spHelperBackGround.gameObject.SetActive(active);
			}
		}
	}
}
