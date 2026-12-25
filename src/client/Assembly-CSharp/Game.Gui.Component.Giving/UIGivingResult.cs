using System;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Gui.Component.Common.Bar;
using Game.Player.Level;
using Game.Player.Role;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Giving
{
	public class UIGivingResult : MonoBehaviour
	{
		[SerializeField]
		private BoxCollider _boxColliderNext;

		[SerializeField]
		private UILabel _lbFriendshipName;

		[SerializeField]
		private UILabel _lbFriendshipValueUpContent;

		[SerializeField]
		private UISprite _spRolePortrait;

		[SerializeField]
		private UIBar _barFriendship;

		private readonly int _FRIENDSHIP_ALREADY_VALUE_MAX = 7917;

		private bool _friendshipBarPerforming;

		private Action _buttonNextOnClickAction;

		private void Awake()
		{
			_boxColliderNext.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonNextOnClick;
		}

		public void SetButtonNextOnClickAction(Action action)
		{
			_buttonNextOnClickAction = action;
		}

		public void Show(string roleUID, int beforeRelationship)
		{
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(roleUID);
			if (role == null)
			{
				Log.Warn("Invalid role UID {0}", roleUID);
				return;
			}
			Level relationshipLevelData = SingletonBase<PlayerRole>.Instance.GetRelationshipLevelData(roleUID);
			int lv = relationshipLevelData.Lv;
			int xp = relationshipLevelData.Xp;
			int xpCap = relationshipLevelData.XpCap;
			AtlasUtil.LoadAtlas(role.CharAvgHead, _spRolePortrait, LoadAtlasOptions.None, SpriteNotifyFinish);
			_lbFriendshipName.text = $"{CommonUtil.GetRelatioLevelName(lv)}";
			_friendshipBarPerforming = true;
			_barFriendship.Max = xpCap;
			_barFriendship.OnFinish = FriendshipBarOnFinished;
			_barFriendship.Value = beforeRelationship;
			_barFriendship.UpdateToValue(xp);
			if (xp - beforeRelationship <= 0)
			{
				BR.GSceneMgr.ShowConfirmMsg(_FRIENDSHIP_ALREADY_VALUE_MAX, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		private void ButtonNextOnClick(GameObject go)
		{
			if (!_friendshipBarPerforming && _buttonNextOnClickAction != null)
			{
				_buttonNextOnClickAction();
			}
		}

		private void FriendshipBarOnFinished()
		{
			_friendshipBarPerforming = false;
		}

		private void SpriteNotifyFinish(UISprite uiSprite)
		{
			uiSprite.MakePixelPerfect();
		}
	}
}
