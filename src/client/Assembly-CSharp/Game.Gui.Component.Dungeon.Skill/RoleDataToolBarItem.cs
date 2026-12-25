#define LOG_DEBUG
using System;
using Dungeon2;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Player.Role;
using Game.Res;
using Game.Res.Cutin;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Skill
{
	public class RoleDataToolBarItem : UIClickBase
	{
		[SerializeField]
		private UISprite _portrait;

		private RoleData _roleData;

		public Action<RoleData> OnItemClick { get; set; }

		public void OnBtnClick(GameObject go)
		{
			if (OnItemClick != null)
			{
				OnItemClick(_roleData);
			}
		}

		public void Clear()
		{
			if (_roleData != null)
			{
				_portrait.atlas = null;
				_roleData = null;
			}
		}

		public void UpdateItem(RoleData roleData)
		{
			if (roleData == null)
			{
				_portrait.atlas = null;
				base.gameObject.SetActive(value: false);
				return;
			}
			_roleData = roleData;
			Log.Debug("role uid:{0}", roleData.uid);
			if (!base.gameObject.activeSelf)
			{
				base.gameObject.SetActive(value: true);
			}
			CutInRes resObject = SingletonBase<DungeonManager>.Instance.GetResObject<CutInRes>(ResType.CutIn, roleData.BattleFacePortrait.ToString());
			if (!(resObject == null))
			{
				resObject.SpriteSetAtlas(_portrait, roleData.BattleFacePortrait);
			}
		}
	}
}
