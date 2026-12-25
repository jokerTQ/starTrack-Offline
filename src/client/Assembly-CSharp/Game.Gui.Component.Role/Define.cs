using Game.Player.Role;

namespace Game.Gui.Component.Role
{
	public static class Define
	{
		public const int MWNU_WIDTH = 8;

		public static UIRoleType Normal => UIRoleType.BackGround | UIRoleType.Behavior | UIRoleType.Element | UIRoleType.Face | UIRoleType.Lock | UIRoleType.Rarity | UIRoleType.AvatarConsume | UIRoleType.SupAddValue;

		public static UIRoleType Select => UIRoleType.Mask | UIRoleType.Select;

		public static UIRoleType SelectNew => UIRoleType.Mask | UIRoleType.SelectNew;

		public static UIRoleType MainSelect => UIRoleType.Mask | UIRoleType.MainSelect;

		public static UIRoleType GetUIRoleType(SortType sortType)
		{
			switch (sortType)
			{
			case SortType.Lv:
				return UIRoleType.Lv;
			case SortType.Score:
				return UIRoleType.Score;
			case SortType.Rarity:
				return UIRoleType.Lv;
			case SortType.Getting:
				return UIRoleType.Lv;
			case SortType.Luck:
				return UIRoleType.Luck;
			case SortType.Group:
				return UIRoleType.Lv;
			case SortType.AttrBonus:
				return UIRoleType.AttrBonus;
			default:
				return UIRoleType.None;
			}
		}
	}
}
