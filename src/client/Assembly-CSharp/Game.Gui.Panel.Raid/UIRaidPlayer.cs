using Game.Common;
using Game.Core.Common;
using Game.Player.General;
using Game.Player.Raid;
using Game.Raid;
using UnityEngine;

namespace Game.Gui.Panel.Raid
{
	public class UIRaidPlayer : MonoBehaviour
	{
		[SerializeField]
		private UILabel _playerName;

		[SerializeField]
		private UISprite _mainCharIcon;

		[SerializeField]
		private UISprite _subCharIcon;

		[SerializeField]
		private ProfessionType _professionType;

		[SerializeField]
		private UILabel _playerStatus;

		[SerializeField]
		private UIButton _playerRemoveBtn;

		public int slotIndex { get; set; }

		private void Awake()
		{
			if (_playerRemoveBtn != null)
			{
				UIEventListener.Get(_playerRemoveBtn.gameObject).onClick = OnRemoveClickGo;
			}
		}

		public void SetPlayerData()
		{
			PlayerRaid raid = SingletonBase<PlayerRaid>.Instance;
			MemberData member = raid.GetMemberData(slotIndex);
			if (member == null || string.IsNullOrEmpty(member.name))
			{
				base.gameObject.SetGoActive(bActive: false);
				return;
			}
			base.gameObject.SetGoActive(bActive: true);
			_playerName.text = member.name;
			_professionType = (ProfessionType)(member.job >= 1 && member.job <= 4 ? member.job : 1);
			if (_playerStatus != null)
			{
				int textId = member.ready ? RaidDefine.READY_TEXT : RaidDefine.PREPARING_TEXT;
				_playerStatus.text = CommonUtil.GetText(textId);
			}
			string icon = RaidDefine.ATTACKER_ICON;
			switch (_professionType)
			{
			case ProfessionType.MAGICIAN:
				icon = RaidDefine.MAGICIAN_ICON;
				break;
			case ProfessionType.DEFENDER:
				icon = RaidDefine.DEFENDER_ICON;
				break;
			case ProfessionType.LEADER:
				icon = RaidDefine.LEADER_ICON;
				break;
			}
			if (_mainCharIcon != null)
			{
				_mainCharIcon.spriteName = icon;
			}
			if (_subCharIcon != null)
			{
				_subCharIcon.spriteName = icon;
			}
			if (_playerRemoveBtn != null)
			{
				string myName = SingletonBase<PlayerGeneral>.Instance != null ? SingletonBase<PlayerGeneral>.Instance.Name : "";
				bool isOwner = string.IsNullOrEmpty(myName) || myName == member.name;
				_playerRemoveBtn.gameObject.SetGoActive(bActive: slotIndex != 0 && isOwner);
			}
		}

		private void OnRemoveClickGo(GameObject go)
		{
			OnRemoveClick();
		}

		private void OnRemoveClick()
		{
			if (slotIndex != 0)
			{
				SingletonBase<PlayerRaid>.Instance.RequestServerRemovePlayer(slotIndex);
			}
		}
	}
}