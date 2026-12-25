using System;
using System.Runtime.InteropServices;

namespace Game.Download
{
	[ComVisible(false)]
	[Flags]
	public enum E_DownloadOption
	{
		None = 0,
		UseKeeper = 1,
		IsUnity3dPack = 2,
		NoVersionCtrl = 4,
		IsFullUrlPath = 8,
		DontChgExtension = 0x10,
		Default = 2
	}
}
