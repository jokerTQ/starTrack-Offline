using Game.Common;
using Game.Core.Common;
using Game.Gui.UIBasse;
using Game.Player.Raid;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Panel.Raid
{
	public class UIWaitingRoomItem : UIAutoCreateItemBase
	{
		[SerializeField]
		private UILabel _playerName;

		[SerializeField]
		private UILabel _readyText;

		private MemberData _memberData;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		protected override void ShowData(bool isUpdate)
		{
			_memberData = SingletonBase<PlayerRaid>.Instance.GetMemberData(slotIndex);
			_playerName.text = _memberData.name;
			if (_memberData.ready)
			{
				_readyText.text = CommonUtil.GetText(200009606);
			}
			else
			{
				_readyText.text = CommonUtil.GetText(200009605);
			}
			RefreshRoleSlot("MainRole", 1);
			RefreshRoleSlot("SubRole", 2);
		}

		private void RefreshRoleSlot(string slotName, int teamIndex)
		{
			Transform slot = transform.Find(slotName);
			if (slot == null)
			{
				return;
			}
			Transform charObj = slot.Find("CharObj");
			if (charObj == null)
			{
				return;
			}
			RaidRoleData roleData = null;
			if (_memberData.raidRoleDataDic != null)
			{
				_memberData.raidRoleDataDic.TryGetValue(teamIndex, out roleData);
			}
			RoleData role = null;
			if (roleData != null && roleData.roleUid > 0)
			{
				SingletonBase<PlayerRole>.Instance.RolePool.TryGetValue(roleData.roleUid, out role);
			}
			Transform addT = charObj.Find("Sprite_Add");
			if (addT != null)
			{
				addT.gameObject.SetGoActive(role == null);
			}
			Transform charT = charObj.Find("Sprite_Char");
			bool portrait = role != null && role.Portrait256 > 0;
			if (charT != null)
			{
				UISprite sp = charT.GetComponent<UISprite>();
				if (portrait && sp != null)
				{
					charT.gameObject.SetGoActive(true);
					AtlasUtil.LoadAtlas(role.Portrait256, sp);
				}
				else
				{
					charT.gameObject.SetGoActive(false);
				}
			}
			Transform lockT = slot.Find("Sprite_Lock");
			if (lockT != null)
			{
				lockT.gameObject.SetGoActive(false);
			}
			Transform lvT = charObj.Find("Sprite_bgLevel/Label");
			if (lvT != null)
			{
				UILabel lv = lvT.GetComponent<UILabel>();
				if (lv != null)
				{
					lv.text = roleData != null ? roleData.level.ToString() : string.Empty;
				}
			}
		}
	}
}
