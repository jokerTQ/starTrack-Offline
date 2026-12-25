using Game.Gui.Component.Role;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class RarityComponent : UIRoleBase
	{
		private const int UI_SHOW_STAR_MAX = 5;

		private const string RED_STAR_NAME = "ui_gacha_info_star_red";

		[SerializeField]
		private UISprite[] _raritys;

		[SerializeField]
		private UISprite _bornSprite;

		[SerializeField]
		private UISprite _growSprite;

		public int InitialRarity { get; set; }

		public int Rarity { get; set; }

		public override int Flag => 1024;

		public void SetRarity(RoleData role)
		{
			SetRarity(role.InitialRarity, role.Rarity);
		}

		public void SetRarity(int initRarity, int rarity)
		{
			InitialRarity = initRarity;
			Rarity = rarity;
			for (int i = 0; i < _raritys.Length; i++)
			{
				_raritys[i].gameObject.SetGoActive(bActive: false);
			}
			for (int j = 0; j < InitialRarity; j++)
			{
				if (j >= 5)
				{
					int num = j - 5;
					_raritys[num].spriteName = "ui_gacha_info_star_red";
				}
				else
				{
					_raritys[j].gameObject.SetGoActive(bActive: true);
					_raritys[j].atlas = _bornSprite.atlas;
					_raritys[j].spriteName = _bornSprite.spriteName;
				}
			}
		}

		private void Awake()
		{
			_bornSprite.gameObject.SetGoActive(bActive: false);
			_growSprite.gameObject.SetGoActive(bActive: false);
		}

		protected override void OnSetData()
		{
			if (base.Data == null || base.Data.Role == null)
			{
				for (int i = 0; i < _raritys.Length; i++)
				{
					_raritys[i].spriteName = string.Empty;
				}
			}
			else
			{
				SetRarity(base.Data.Role);
			}
		}
	}
}
