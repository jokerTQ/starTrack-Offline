using System;
using System.Text;
using Defines;
using UnityEngine;

public class CDevicesPolicy
{
	private const int C_Knowed_RenderFMT_MAX = 20;

	private const float C_LowMem = 1024f;

	private const float C_HighMem = 3072f;

	private const string C_SaveKey = "CurrentDevicePolicy";

	private E_LvHighLow _mdefault;

	private E_LvHighLow _mCurrent;

	private Action _actOnPolicyChangeForbidden;

	private E_LvHighLow DefaultValue
	{
		get
		{
			if (_mdefault == E_LvHighLow.Undefined)
			{
				int deviceTotalRam = GetDeviceTotalRam();
				if ((float)deviceTotalRam >= 3072f)
				{
					_mdefault = E_LvHighLow.High;
				}
				else if ((float)deviceTotalRam < 3072f && (float)deviceTotalRam > 1024f)
				{
					_mdefault = E_LvHighLow.Medium;
				}
				else
				{
					_mdefault = E_LvHighLow.Low;
				}
				if (_mCurrent == E_LvHighLow.Undefined)
				{
					_mCurrent = _mdefault;
				}
			}
			return _mdefault;
		}
	}

	private E_LvHighLow SavedValue
	{
		get
		{
			int num = 0;
			if (PlayerPrefs.HasKey("CurrentDevicePolicy"))
			{
				num = PlayerPrefs.GetInt("CurrentDevicePolicy");
				if (!Enum.IsDefined(typeof(E_LvHighLow), num))
				{
					num = 0;
				}
			}
			if (num == 0)
			{
				num = (int)DefaultValue;
				_Save(DefaultValue);
			}
			return (E_LvHighLow)num;
		}
	}

	public E_LvHighLow CurrentUse
	{
		get
		{
			if (_mCurrent == E_LvHighLow.Undefined)
			{
				_mCurrent = SavedValue;
			}
			return _mCurrent;
		}
		set
		{
			if (_mCurrent == value)
			{
				return;
			}
			if (DefaultValue == E_LvHighLow.Low && value == E_LvHighLow.High)
			{
				_mCurrent = E_LvHighLow.Medium;
				if (_actOnPolicyChangeForbidden != null)
				{
					_actOnPolicyChangeForbidden();
				}
			}
			else
			{
				_mCurrent = value;
			}
			_Save(_mCurrent);
		}
	}

	public CDevicesPolicy(Action actOnForbidden)
	{
		_actOnPolicyChangeForbidden = actOnForbidden;
	}

	private static void sub_AppendStr(StringBuilder sb, string strTitle, object oTar, string strUnit = null)
	{
		sb.Append(strTitle);
		sb.Append(":\t");
		sb.Append(oTar);
		if (!string.IsNullOrEmpty(strUnit))
		{
			sb.Append(strUnit);
		}
		sb.Append('\n');
	}

	public static void LogSysInfo()
	{
		string deviceModel = SystemInfo.deviceModel;
		StringBuilder stringBuilder = new StringBuilder();
		sub_AppendStr(stringBuilder, "裝置模組", deviceModel);
		sub_AppendStr(stringBuilder, "裝置種類", SystemInfo.deviceType);
		sub_AppendStr(stringBuilder, "作業系統", SystemInfo.operatingSystem);
		sub_AppendStr(stringBuilder, "系統記憶體", SystemInfo.systemMemorySize, "MB");
		sub_AppendStr(stringBuilder, "處理器數量", SystemInfo.processorCount);
		sub_AppendStr(stringBuilder, "處理器種類", SystemInfo.processorType);
		sub_AppendStr(stringBuilder, "繪圖裝置廠商", SystemInfo.graphicsDeviceVendor);
		sub_AppendStr(stringBuilder, "繪圖裝置", SystemInfo.graphicsDeviceName);
		sub_AppendStr(stringBuilder, "裝置版本", SystemInfo.graphicsDeviceVersion);
		sub_AppendStr(stringBuilder, "繪圖記憶體", SystemInfo.graphicsMemorySize, "MB");
		sub_AppendStr(stringBuilder, "繪圖填充率", SystemInfo.graphicsPixelFillrate, "MegaPixels/sec");
		sub_AppendStr(stringBuilder, "最大圖片尺寸", SystemInfo.maxTextureSize);
		sub_AppendStr(stringBuilder, "Shader等級", SystemInfo.graphicsShaderLevel);
		sub_AppendStr(stringBuilder, "Shader支援運算", SystemInfo.supportsComputeShaders);
		sub_AppendStr(stringBuilder, "支援3D紋理", SystemInfo.supports3DTextures);
		sub_AppendStr(stringBuilder, "支援陰影", SystemInfo.supportsShadows);
		Debug.Log(stringBuilder.ToString());
	}

	public static void LogSupportRenderTexture()
	{
		StringBuilder stringBuilder = new StringBuilder();
		Type typeFromHandle = typeof(RenderTextureFormat);
		for (int i = 0; i < 20; i++)
		{
			if (Enum.IsDefined(typeFromHandle, i))
			{
				RenderTextureFormat renderTextureFormat = (RenderTextureFormat)i;
				stringBuilder.Append(renderTextureFormat.ToString());
				bool flag = SystemInfo.SupportsRenderTextureFormat(renderTextureFormat);
				stringBuilder.Append((!flag) ? " 不支援" : " 支援");
				stringBuilder.Append('\n');
			}
		}
		Debug.Log(stringBuilder.ToString());
	}

	public static int GetDeviceTotalRam()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getSystemService", new object[1] { "activity" });
		AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("android.app.ActivityManager$MemoryInfo");
		androidJavaObject.Call("getMemoryInfo", androidJavaObject2);
		return (int)(androidJavaObject2.Get<long>("totalMem") / 1048576);
	}

	private void _Save(E_LvHighLow eVal)
	{
		PlayerPrefs.SetInt("CurrentDevicePolicy", (int)eVal);
		PlayerPrefs.Save();
	}
}
