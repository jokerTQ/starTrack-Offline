using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Gui.Component.Common.Bar;
using Game.Player.Level;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Giving
{
	public class UIGivingRoleInfo : MonoBehaviour
	{
		[SerializeField]
		private UISprite _spRoleHead;

		[SerializeField]
		private UISprite _spElement;

		[SerializeField]
		private RarityComponent _rarity;

		[SerializeField]
		private UILabel _lbLevel;

		[SerializeField]
		private UILabel _lbName;

		[SerializeField]
		private UILabel _lbFriendShipPercentage;

		[SerializeField]
		private UIBar _barFriendShip;

		[SerializeField]
		private UIGivingCraftInfo _craftInfo;

		private readonly string _EMPTY_TEXT = "-";

		private RoleData _role;

		public void RefreshRole()
		{
			if (_role != null)
			{
				SetRole(SingletonBase<PlayerRole>.Instance.GetRole(_role.uid));
			}
		}

		public void SetRole(RoleData role)
		{
			_role = role;
			SetInfo();
		}

		public RoleData GetRole()
		{
			return _role;
		}

		private void SetInfo()
		{
			if (_role != null)
			{
				_spRoleHead.gameObject.SetGoActive(bActive: true);
				AtlasUtil.LoadAtlas(_role.CharAvgHead, _spRoleHead, LoadAtlasOptions.None, SpriteNotifyFinish);
				_spElement.gameObject.SetGoActive(bActive: true);
				CommonUtil.SetElementSprite(_spElement, _role.Element);
				_rarity.gameObject.SetGoActive(bActive: true);
				_rarity.SetRarity(_role);
				_lbLevel.text = $"{_role.level}";
				_lbName.text = $"{_role.Name}";
				Level relationshipLevelData = SingletonBase<PlayerRole>.Instance.GetRelationshipLevelData(_role.uid);
				int num = relationshipLevelData?.Xp ?? 0;
				int num2 = relationshipLevelData?.XpCap ?? 0;
				_lbFriendShipPercentage.text = ((num2 == 0) ? "---" : string.Format("{0}", ((float)num / (float)num2 * 100f).ToString("F0")));
				_barFriendShip.Max = num2;
				_barFriendShip.Value = 0f;
				_barFriendShip.UpdateToValue(num);
				_craftInfo.SetRole(_role);
			}
			else
			{
				_spRoleHead.gameObject.SetGoActive(bActive: false);
				_spElement.gameObject.SetGoActive(bActive: false);
				_rarity.gameObject.SetGoActive(bActive: false);
				_lbLevel.text = _EMPTY_TEXT;
				_lbName.text = _EMPTY_TEXT;
				_lbFriendShipPercentage.text = _EMPTY_TEXT;
				_barFriendShip.Max = 1f;
				_barFriendShip.Value = 0f;
				_craftInfo.SetRole(_role);
			}
		}

		private void SpriteNotifyFinish(UISprite uiSprite)
		{
			uiSprite.MakePixelPerfect();
		}
	}
}
