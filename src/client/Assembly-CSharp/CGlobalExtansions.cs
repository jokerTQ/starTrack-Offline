using Game.Utility;
using UnityEngine;

public static class CGlobalExtansions
{
	public static void SetGoActive(this GameObject go, bool bActive)
	{
		GlobalFunc.SetGOActive(go, bActive);
	}
}
