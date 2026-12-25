using System.Collections.Generic;
using Game.Gui.Component.Common.Remote;
using UnityEngine;

public static class CGameUtil
{
	private static int DestroyUIRemotes<T>(GameObject oTar) where T : MonoBehaviour
	{
		List<T> list = new List<T>(oTar.GetComponents<T>());
		list.AddRange(oTar.GetComponentsInChildren<T>(includeInactive: true));
		int count = list.Count;
		if (list != null && list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				Object.DestroyImmediate(list[i], allowDestroyingAssets: true);
			}
		}
		list.Clear();
		list = null;
		return count;
	}

	public static int MobileRemoveUIRemoteAbout(Object obj)
	{
		if (!obj)
		{
			return 0;
		}
		GameObject oTar = null;
		if (obj is GameObject)
		{
			oTar = obj as GameObject;
		}
		else if (obj is Component)
		{
			oTar = (obj as Component).gameObject;
		}
		return MobileRemoveUIRemoteAbout(oTar);
	}

	public static int MobileRemoveUIRemoteAbout(GameObject oTar)
	{
		if (!oTar)
		{
			return 0;
		}
		int num = 0;
		num += DestroyUIRemotes<UIRemoteCtrl>(oTar);
		num += DestroyUIRemotes<UIRemoteExchangeItem>(oTar);
		num += DestroyUIRemotes<UIRemoteGroup>(oTar);
		num += DestroyUIRemotes<UIRemoteGroupManager>(oTar);
		num += DestroyUIRemotes<UIRemoteMoveItem>(oTar);
		num += DestroyUIRemotes<UIRemoteObject>(oTar);
		num += DestroyUIRemotes<UIRemoteSlider>(oTar);
		num += DestroyUIRemotes<UIRemoteSortIdSeter>(oTar);
		num += DestroyUIRemotes<UIRemoteSwitch>(oTar);
		num += DestroyUIRemotes<RemoteTableResetPositionUpdater>(oTar);
		num += DestroyUIRemotes<RemoteVisibleCustomizeChecker>(oTar);
		num += DestroyUIRemotes<RemoteCustomGridResetPositionUpdater>(oTar);
		num += DestroyUIRemotes<RemoteGroupDebug>(oTar);
		return num + DestroyUIRemotes<RemoteSortIdUpdater>(oTar);
	}
}
