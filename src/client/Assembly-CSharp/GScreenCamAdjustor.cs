using TitanUtil;
using UnityEngine;

public static class GScreenCamAdjustor
{
	private static Vector2 _mv2TarWH = Vector2.zero;

	private static Vector2 _mv2NowWH = Vector2.zero;

	private static float _mfRootTargetToScreenRatio = 1f;

	public static float Screen2DCamSize
	{
		get
		{
			return _mfRootTargetToScreenRatio;
		}
		private set
		{
			_mfRootTargetToScreenRatio = value;
		}
	}

	public static float FullUIShrinkScale => 1f / _mfRootTargetToScreenRatio;

	private static bool CalcRatio()
	{
		float num = _mv2TarWH.x / _mv2TarWH.y;
		float num2 = _mv2NowWH.x / _mv2NowWH.y;
		float num3 = num2 / num;
		if (!_mfRootTargetToScreenRatio.Equals(num3))
		{
			_mfRootTargetToScreenRatio = num3;
			return true;
		}
		return false;
	}

	private static void DoAdjAll2DMaskedCam(int[] aryLayers = null)
	{
		float num = Screen2DCamSize;
		if (num < 1f)
		{
			num = 1f;
		}
		if (aryLayers == null || aryLayers.Length <= 0)
		{
			aryLayers = new int[2] { 8, 9 };
		}
		Camera[] allCameras = Camera.allCameras;
		if (allCameras == null || allCameras.Length <= 0)
		{
			return;
		}
		foreach (int iLayer in aryLayers)
		{
			for (int j = 0; j < allCameras.Length; j++)
			{
				if (allCameras[j].Is2DCullingMask(iLayer))
				{
					if (allCameras[j].orthographicSize >= 1f)
					{
						allCameras[j].orthographicSize = num;
					}
					else
					{
						allCameras[j].orthographicSize *= num;
					}
				}
			}
		}
	}

	public static bool Is2DCullingMask(this Camera cCam, int iLayer)
	{
		if (!cCam || !cCam.isOrthoGraphic)
		{
			return false;
		}
		if (iLayer == 0)
		{
			return cCam.cullingMask == 0;
		}
		int num = 1 << iLayer;
		return (cCam.cullingMask & num) == num;
	}

	public static bool Is2DCullingMasks(this Camera cCam, int[] aryLayers)
	{
		if (!cCam || !cCam.isOrthoGraphic)
		{
			return false;
		}
		if (aryLayers == null || aryLayers.Length <= 0)
		{
			return cCam.cullingMask == 0;
		}
		for (int i = 0; i < aryLayers.Length; i++)
		{
			if (!cCam.Is2DCullingMask(aryLayers[i]))
			{
				return false;
			}
		}
		return true;
	}

	public static bool Init(GameObject objUIRoot)
	{
		if (!objUIRoot)
		{
			return false;
		}
		UIRoot component = objUIRoot.GetComponent<UIRoot>();
		if (!component)
		{
			return false;
		}
		_mv2TarWH = new Vector2(component.manualWidth, component.manualHeight);
		DoOnceAdjust();
		return true;
	}

	public static void Reset()
	{
		_mv2NowWH = Vector2.zero;
		_mfRootTargetToScreenRatio = 1f;
	}

	internal static bool DoOnceAdjust()
	{
		Vector2 vector = new Vector2(Screen.width, Screen.height);
		if (_mv2NowWH.x == vector.x && _mv2NowWH.y == vector.y)
		{
			return false;
		}
		if (!_mv2NowWH.Equals(Vector2.zero))
		{
			Log.Info("畫面尺寸發生變化 ! 原始:{0} 新值:{1}", _mv2NowWH, vector);
		}
		_mv2NowWH = vector;
		if (CalcRatio())
		{
			DoAdjAll2DMaskedCam();
			return true;
		}
		return false;
	}
}
