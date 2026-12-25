using System;

namespace Game.Gui.Component.Role
{
	[Flags]
	public enum UIRoleType
	{
		None = 0,
		BackGround = 1,
		Behavior = 2,
		Change = 4,
		Element = 8,
		Face = 0x10,
		Lock = 0x20,
		Luck = 0x40,
		Lv = 0x80,
		Mask = 0x100,
		MaskLabel = 0x200,
		Rarity = 0x400,
		MainSelect = 0x800,
		Select = 0x1000,
		Score = 0x2000,
		UnLock = 0x4000,
		Notify = 0x8000,
		HideButton = 0x10000,
		AttrBonus = 0x20000,
		SelectNew = 0x40000,
		AvatarConsume = 0x80000,
		SupAddValue = 0x100000,
		HelpBackGround = 0x200000
	}
}
