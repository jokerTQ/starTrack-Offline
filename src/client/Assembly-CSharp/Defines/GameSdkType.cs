using System;

namespace Defines
{
	[Flags]
	public enum GameSdkType
	{
		Bili = 1,
		ShareJoy = 2,
		UO = 4,
		BiliUO = 8,
		UJMars = 0x10,
		IOS_Bili = 0x20,
		IOS_Mars = 0x40,
		UJMarsOfficial = 0x80,
		None = 0x40000000
	}
}
