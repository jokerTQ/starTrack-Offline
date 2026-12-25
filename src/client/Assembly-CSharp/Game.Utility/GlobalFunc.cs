using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Game.Core.Common;
using UnityEngine;

namespace Game.Utility
{
	public static class GlobalFunc
	{
		public const int C_MethodIdx_Current = 1;

		public const int C_MethodIdx_WhoCallMe = 2;

		public const int C_MethodIdx_MaxTrace = 20;

		private const int C_AutoGCAfterDelThisCount = 200;

		private const int C_AutoGCAfterDelSciptObjThisCount = 1200;

		private static int DestroyObjectCount = 0;

		private static int DestroyScriptableObjCount = 0;

		private static StringBuilder _tmpSB1 = new StringBuilder();

		private static StringBuilder _tmpSB2 = new StringBuilder();

		private static bool _bAutoGC = true;

		public static string UserDataPath
		{
			get
			{
				if (Application.platform == RuntimePlatform.WindowsWebPlayer || Application.platform == RuntimePlatform.OSXWebPlayer)
				{
					return Application.dataPath + "/";
				}
				if (Application.platform == RuntimePlatform.Android)
				{
					return "file:///mnt/sdcard/";
				}
				return Application.dataPath + "/";
			}
		}

		public static string GetMethodName(int iCallIdx, bool bTracMethodClass = true)
		{
			try
			{
				StackTrace stackTrace = new StackTrace();
				StackFrame frame = stackTrace.GetFrame(iCallIdx);
				if (frame == null)
				{
					return string.Empty;
				}
				MethodBase method = frame.GetMethod();
				if (method == null)
				{
					return string.Empty;
				}
				if (method.Name.IndexOf("Can't Get ") >= 0)
				{
					return string.Empty;
				}
				string text = string.Empty;
				if (bTracMethodClass && method.DeclaringType != null)
				{
					text = method.DeclaringType.Name + ".";
				}
				return text + method.Name;
			}
			catch
			{
				return "(Can't Get MethodName)";
			}
		}

		public static string GetTraceMethodName(int iTargetCallIdx = 20, int iStartJump = 0, string strSplitKey = "\r\n", bool bTracMethodClass = true)
		{
			int num = 2 + iStartJump;
			iTargetCallIdx += num;
			if (iTargetCallIdx < num)
			{
				return GetMethodName(iTargetCallIdx, bTracMethodClass);
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int num2 = iTargetCallIdx; num2 >= num; num2--)
			{
				string methodName = GetMethodName(num2);
				if (!string.IsNullOrEmpty(methodName))
				{
					stringBuilder.Append(methodName);
					stringBuilder.Append(strSplitKey);
				}
			}
			return stringBuilder.ToString();
		}

		public static void DoOnceTryReleaseMem(bool bUnloadRsc = false)
		{
			if (bUnloadRsc)
			{
				Resources.UnloadUnusedAssets();
			}
			GC.WaitForPendingFinalizers();
			GC.Collect();
		}

		public static bool IsOnStartRealTime(float fLastRecRealTime, float fInterval)
		{
			return Time.realtimeSinceStartup >= fLastRecRealTime + fInterval;
		}

		public static string IntToLengthStr(int iValue)
		{
			return iValue.ToString().Length.ToString() + iValue;
		}

		private static float AngleToRadians(float fAngle)
		{
			return fAngle * (float)Math.PI / 180f;
		}

		public static void Swap<T>(ref T lhs, ref T rhs)
		{
			T val = lhs;
			lhs = rhs;
			rhs = val;
		}

		public static string FixPathSlash(string strPath)
		{
			if (string.IsNullOrEmpty(strPath))
			{
				return strPath;
			}
			if (strPath.Contains("\\\\"))
			{
				return strPath.Replace("\\\\", "/");
			}
			if (strPath.Contains("\\"))
			{
				return strPath.Replace('\\', '/');
			}
			return strPath;
		}

		public static string GetLocalRootPath()
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				return "jar:file://";
			}
			return Directory.GetDirectoryRoot(Application.dataPath);
		}

		public static string CutStrBeforeKey(ref string strText, string strKey)
		{
			if (string.IsNullOrEmpty(strText))
			{
				return strText;
			}
			int num = strText.IndexOf(strKey);
			if (num < 0)
			{
				string result = strText;
				strText = string.Empty;
				return result;
			}
			StringBuilder tmpSB = _tmpSB1;
			StringBuilder tmpSB2 = _tmpSB2;
			try
			{
				for (int i = 0; i < num; i++)
				{
					tmpSB.Append(strText[i]);
				}
				for (int j = num + strKey.Length; j < strText.Length; j++)
				{
					tmpSB2.Append(strText[j]);
				}
				strText = tmpSB2.ToString();
				return tmpSB.ToString();
			}
			finally
			{
				tmpSB.Remove(0, tmpSB.Length);
				tmpSB2.Remove(0, tmpSB2.Length);
			}
		}

		public static string CutStrAfterKey(ref string strText, string strKey)
		{
			if (string.IsNullOrEmpty(strText))
			{
				return strText;
			}
			int num = strText.IndexOf(strKey);
			if (num < 0)
			{
				return string.Empty;
			}
			int length = strKey.Length;
			int length2 = strText.Length;
			StringBuilder stringBuilder = new StringBuilder(length2 - num - length);
			for (int i = num + length; i < length2; i++)
			{
				stringBuilder.Append(strText[i]);
			}
			StringBuilder stringBuilder2 = new StringBuilder(num);
			for (int j = 0; j < num; j++)
			{
				stringBuilder2.Append(strText[j]);
			}
			strText = stringBuilder2.ToString();
			return stringBuilder.ToString();
		}

		public static int OutKeyInStr(ref string strSource, string[] aryKeys)
		{
			int result = -1;
			for (int i = 0; i < aryKeys.Length; i++)
			{
				if (strSource.IndexOf(aryKeys[i]) >= 0)
				{
					CutStrBeforeKey(ref strSource, aryKeys[i]);
					strSource = strSource.Trim();
					result = i;
					break;
				}
			}
			return result;
		}

		public static int OutKeyInStr(ref string strSource, string strKeyWord)
		{
			return OutKeyInStr(ref strSource, new string[1] { strKeyWord });
		}

		public static string GetFullObjPathName(UISprite tpic, GameObject srcgameobj)
		{
			if (tpic == null)
			{
				return string.Empty;
			}
			if (srcgameobj == null)
			{
				return string.Empty;
			}
			int num = 0;
			string empty = string.Empty;
			GameObject gameObject = tpic.gameObject;
			empty = gameObject.name;
			while (num < 10)
			{
				num++;
				if (gameObject.transform.parent == null || gameObject.transform.parent.name == srcgameobj.name || gameObject.transform.parent.parent == null || (srcgameobj.transform.parent != null && gameObject.transform.parent.parent.name == srcgameobj.transform.parent.name))
				{
					break;
				}
				empty = gameObject.transform.parent.name + "/" + empty;
				gameObject = gameObject.transform.parent.gameObject;
			}
			return empty;
		}

		public static float URANGE(float fMin, float fCurrent, float fMax)
		{
			return Mathf.Min(fMax, Mathf.Max(fMin, fCurrent));
		}

		public static int URANGE(int iMin, int iCurrent, int iMax)
		{
			return Mathf.Min(iMax, Mathf.Max(iMin, iCurrent));
		}

		public static string KeyCodeToString(KeyCode keycode)
		{
			switch (keycode)
			{
			case KeyCode.Escape:
				return "Esc";
			case KeyCode.BackQuote:
				return "~";
			case KeyCode.Tab:
				return "Tab";
			case KeyCode.CapsLock:
				return "Cap";
			case KeyCode.LeftShift:
				return "LShi";
			case KeyCode.RightShift:
				return "RShi";
			case KeyCode.LeftControl:
				return "LCtr";
			case KeyCode.RightControl:
				return "RCtr";
			case KeyCode.Alpha0:
				return "Alp0";
			case KeyCode.Alpha1:
				return "Alp1";
			case KeyCode.Alpha2:
				return "Alp2";
			case KeyCode.Alpha3:
				return "Alp3";
			case KeyCode.Alpha4:
				return "Alp4";
			case KeyCode.Alpha5:
				return "Alp5";
			case KeyCode.Alpha6:
				return "Alp6";
			case KeyCode.Alpha7:
				return "Alp7";
			case KeyCode.Alpha8:
				return "Alp8";
			case KeyCode.Alpha9:
				return "Alp9";
			case KeyCode.Minus:
				return "-";
			case KeyCode.Equals:
				return "=";
			case KeyCode.Backspace:
				return "Bac";
			case KeyCode.LeftBracket:
				return "[";
			case KeyCode.RightBracket:
				return "]";
			case KeyCode.Semicolon:
				return ";";
			case KeyCode.Quote:
				return "Quo";
			case KeyCode.Return:
				return "Ent";
			case KeyCode.Comma:
				return "<";
			case KeyCode.Period:
				return ">";
			case KeyCode.Slash:
				return "?";
			case KeyCode.LeftCommand:
				return "LApp";
			case KeyCode.RightCommand:
				return "RApp";
			case KeyCode.LeftAlt:
				return "LAlt";
			case KeyCode.RightAlt:
				return "RAlt";
			case KeyCode.Space:
				return "Spa";
			case KeyCode.Menu:
				return "Menu";
			case KeyCode.SysReq:
				return "SysR";
			case KeyCode.ScrollLock:
				return "Scr";
			case KeyCode.Pause:
				return "Pau";
			case KeyCode.Delete:
				return "Del";
			case KeyCode.PageUp:
				return "PgUp";
			case KeyCode.PageDown:
				return "PgDn";
			case KeyCode.UpArrow:
				return "ArUp";
			case KeyCode.DownArrow:
				return "ArDn";
			case KeyCode.LeftArrow:
				return "ArLt";
			case KeyCode.RightArrow:
				return "ArRt";
			case KeyCode.Numlock:
				return "Num";
			case KeyCode.KeypadDivide:
				return "/";
			case KeyCode.KeypadMultiply:
				return "*";
			case KeyCode.KeypadMinus:
				return "-";
			case KeyCode.Keypad0:
				return "Key0";
			case KeyCode.Keypad1:
				return "Key1";
			case KeyCode.Keypad2:
				return "Key2";
			case KeyCode.Keypad3:
				return "Key3";
			case KeyCode.Keypad4:
				return "Key4";
			case KeyCode.Keypad5:
				return "Key5";
			case KeyCode.Keypad6:
				return "Key6";
			case KeyCode.Keypad7:
				return "Key7";
			case KeyCode.Keypad8:
				return "Key8";
			case KeyCode.Keypad9:
				return "Key9";
			case KeyCode.KeypadPlus:
				return "+";
			case KeyCode.KeypadPeriod:
				return ".";
			case KeyCode.KeypadEnter:
				return "KEnt";
			case KeyCode.Backslash:
				return "|";
			default:
				return keycode.ToString();
			}
		}

		public static GameObject GetObjMasterParent(GameObject cObj, string strStopParentName)
		{
			if (cObj == null)
			{
				return null;
			}
			Transform parent = cObj.transform.parent;
			if (parent == null)
			{
				return cObj;
			}
			int num = 1;
			while (parent.parent != null)
			{
				num++;
				if (num > 50 || parent.parent == null || (!string.IsNullOrEmpty(strStopParentName) && string.Equals(parent.parent.name, strStopParentName)))
				{
					break;
				}
				parent = parent.parent;
			}
			return parent.gameObject;
		}

		public static int GetMasterParentLv(GameObject cTarObj, string strStopParentName)
		{
			if (string.IsNullOrEmpty(strStopParentName))
			{
				return -1;
			}
			if (!cTarObj)
			{
				return -1;
			}
			if (cTarObj.name == strStopParentName)
			{
				return 0;
			}
			int num = 0;
			string text = null;
			Transform transform = cTarObj.transform;
			do
			{
				text = transform.name;
				transform = transform.parent;
				if (!transform)
				{
					break;
				}
				num++;
				if (transform.name == strStopParentName)
				{
					text = transform.name;
					break;
				}
				if (num > 50)
				{
					text = transform.name;
					break;
				}
			}
			while (transform != null);
			if (text != strStopParentName)
			{
				return -1;
			}
			return num;
		}

		public static GameObject GetNameParent(GameObject tObj, string strParentName)
		{
			if (tObj == null)
			{
				return null;
			}
			if (string.IsNullOrEmpty(strParentName))
			{
				return null;
			}
			Transform parent = tObj.transform.parent;
			int num = 1;
			GameObject result = null;
			while (parent.parent != null)
			{
				num++;
				if (num > 50)
				{
					break;
				}
				if (parent.gameObject != null && (string.Equals(parent.name, strParentName) || string.Equals(parent.name, strParentName + "(Clone)")))
				{
					result = parent.gameObject;
					break;
				}
				if (parent.parent == null)
				{
					break;
				}
				parent = parent.parent;
			}
			return result;
		}

		public static string GetFullParentsRelationPath(Transform cLast, string strStopParentName = null, bool bObjToParentPath = false)
		{
			if (!cLast)
			{
				return string.Empty;
			}
			string text = cLast.name;
			int num = 0;
			Transform transform = cLast;
			while (transform.parent != null)
			{
				text = (bObjToParentPath ? (text + "/" + transform.parent.name) : (transform.parent.name + "/" + text));
				num++;
				if (num > 50 || transform.parent == null || (!string.IsNullOrEmpty(strStopParentName) && string.Equals(transform.parent.name, strStopParentName)))
				{
					break;
				}
				transform = transform.parent;
			}
			return text;
		}

		public static string GetRelationPath(Transform trLast, string strBreakParentName, int iHeadLen = 0)
		{
			if (!trLast || string.IsNullOrEmpty(strBreakParentName))
			{
				return string.Empty;
			}
			string text = null;
			Transform transform = trLast;
			while ((bool)transform && !transform.name.Equals(strBreakParentName, StringComparison.Ordinal))
			{
				text = (string.IsNullOrEmpty(text) ? transform.name : ((iHeadLen > 0) ? (transform.name.Substring(0, iHeadLen) + "/" + text) : (transform.name + "/" + text)));
				if (!transform.parent)
				{
					break;
				}
				transform = transform.parent;
			}
			return text;
		}

		public static string GetChildIndexRelation(Transform trLast, string strBreakParentName)
		{
			if (!trLast || string.IsNullOrEmpty(strBreakParentName))
			{
				return string.Empty;
			}
			string text = null;
			Transform transform = trLast;
			while ((bool)transform && !transform.name.Equals(strBreakParentName, StringComparison.Ordinal))
			{
				Transform parent = transform.parent;
				if (!parent)
				{
					break;
				}
				for (int i = 0; i < parent.childCount; i++)
				{
					if (parent.GetChild(i) == transform)
					{
						text = ((!string.IsNullOrEmpty(text)) ? (i + "/" + text) : i.ToString());
					}
				}
				transform = parent;
			}
			return text;
		}

		public static Transform GetRelationChild(Transform trStart, int[] aryIndexRelation)
		{
			Transform transform = trStart;
			for (int i = 0; i < aryIndexRelation.Length; i++)
			{
				transform = transform.GetChild(aryIndexRelation[i]);
				if (!transform)
				{
					break;
				}
			}
			return transform;
		}

		public static GameObject FindGameObj(string strObjectName)
		{
			GameObject gameObject = GameObject.Find(strObjectName);
			if (gameObject == null)
			{
				gameObject = GameObject.Find(strObjectName + "(Clone)");
			}
			return gameObject;
		}

		public static GameObject FindGameObjectAny(string strObjectName)
		{
			if (string.IsNullOrEmpty(strObjectName))
			{
				return null;
			}
			GameObject gameObject = FindGameObj(strObjectName);
			if (!gameObject && Resources.FindObjectsOfTypeAll(typeof(GameObject)) is GameObject[] array && array.Length > 0)
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (string.Equals(array[i].name, strObjectName))
					{
						return array[i];
					}
				}
			}
			return gameObject;
		}

		public static bool CheckObjName_WithClone(GameObject tObj, string strCheckName)
		{
			if (tObj == null)
			{
				return false;
			}
			if (string.IsNullOrEmpty(strCheckName))
			{
				return false;
			}
			if (string.Equals(tObj.name, strCheckName))
			{
				return true;
			}
			return string.Equals(tObj.name, strCheckName + "(Clone)");
		}

		public static string DoReplaceWord(string strSrc, string strCheckWord, string strReplaceWord)
		{
			int num = -1;
			string empty = string.Empty;
			string text = strSrc;
			while ((num = text.IndexOf(strCheckWord)) >= 0)
			{
				empty = string.Empty;
				for (int i = 1; i <= strCheckWord.Length; i++)
				{
					empty += strReplaceWord;
				}
				text = text.Remove(num, strCheckWord.Length);
				text = text.Insert(num, empty);
			}
			return text;
		}

		public static GameObject FindObjChild(GameObject tParent, string strChildName, bool bRecurrence = false)
		{
			if (!tParent)
			{
				return null;
			}
			if (tParent.transform.childCount <= 0)
			{
				return null;
			}
			Transform transform = tParent.transform.FindChild(strChildName);
			if (transform != null)
			{
				return transform.gameObject;
			}
			if (bRecurrence)
			{
				transform = tParent.transform;
				GameObject gameObject = null;
				for (int i = 0; i < transform.childCount; i++)
				{
					Transform child = transform.GetChild(i);
					if (!(child == transform) && (bool)child)
					{
						gameObject = FindObjChild(child.gameObject, strChildName, bRecurrence);
						if ((bool)gameObject)
						{
							break;
						}
					}
				}
				return gameObject;
			}
			return null;
		}

		public static GameObject LocateObjWithModifyPath(GameObject oParent, string strPath, int iMaxShrink)
		{
			if (!oParent)
			{
				return null;
			}
			GameObject gameObject = FindObjChild(oParent, strPath);
			if ((bool)gameObject || iMaxShrink <= 0)
			{
				return gameObject;
			}
			string strText = strPath;
			int num = 0;
			while (++num <= iMaxShrink)
			{
				int num2 = strText.IndexOf("/");
				if (num2 <= 0)
				{
					break;
				}
				strText = CutStrBeforeKey(ref strText, "/");
				gameObject = FindObjChild(oParent, strText);
				if ((bool)gameObject)
				{
					break;
				}
			}
			return gameObject;
		}

		public static void KillGameObjMaterials(GameObject oGame)
		{
			if (GameRuntime.IsShuttingDown)
			{
				return;
			}
			Material[] array = null;
			Renderer component = oGame.GetComponent<Renderer>();
			if (component != null)
			{
				if (component.material != null)
				{
					UnityEngine.Object.Destroy(component.material);
				}
				array = component.materials;
				if (array != null && array.Length > 0)
				{
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] != null)
						{
							UnityEngine.Object.Destroy(array[i]);
						}
					}
				}
			}
			if (oGame.transform.childCount <= 0)
			{
				return;
			}
			Transform transform = null;
			for (int j = 0; j < oGame.transform.childCount; j++)
			{
				transform = oGame.transform.GetChild(j);
				if ((bool)transform && (bool)transform.gameObject && transform.gameObject != oGame)
				{
					KillGameObjMaterials(transform.gameObject);
				}
			}
		}

		public static void AutoGCSwitch(bool bSwitch)
		{
			_bAutoGC = bSwitch;
		}

		public static void DestroyAndGC(object tObj, bool bUseDestroyImmediate = false)
		{
			try
			{
				if (tObj == null || (tObj is UnityEngine.Object && !(tObj as UnityEngine.Object)))
				{
					return;
				}
				if (_bAutoGC)
				{
					if (tObj is ScriptableObject)
					{
						DestroyScriptableObjCount++;
					}
					else if (tObj is UnityEngine.Object || tObj is IDisposable)
					{
						DestroyObjectCount++;
					}
				}
				if (tObj is UnityEngine.Object)
				{
					if (tObj is GameObject)
					{
						KillGameObjMaterials(tObj as GameObject);
					}
					if (bUseDestroyImmediate)
					{
						UnityEngine.Object.DestroyImmediate(tObj as UnityEngine.Object, allowDestroyingAssets: false);
					}
					else
					{
						UnityEngine.Object.Destroy(tObj as UnityEngine.Object);
					}
				}
				else if (tObj is IDisposable)
				{
					(tObj as IDisposable).Dispose();
				}
				tObj = null;
				if (_bAutoGC)
				{
					if (DestroyScriptableObjCount > 1200)
					{
						DoOnceTryReleaseMem();
						DestroyScriptableObjCount = 0;
					}
					else if (DestroyObjectCount > 200)
					{
						DoOnceTryReleaseMem();
						DestroyObjectCount = 0;
					}
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError(ex.Message + " trace: " + ex.StackTrace);
			}
		}

		public static T GetComponent<T>(GameObject gameObj, bool bAddOnMissing = false) where T : Component
		{
			try
			{
				if (gameObj == null)
				{
					return (T)null;
				}
				T val = gameObj.GetComponent<T>();
				if (!val && bAddOnMissing)
				{
					val = gameObj.AddComponent<T>();
				}
				return val;
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError(ex.Message + " trace: " + ex.StackTrace);
				return (T)null;
			}
		}

		public static Component GetComponent(string strCompTypeName, GameObject gameObj, bool bAddOnMissing = false)
		{
			try
			{
				if (!gameObj || string.IsNullOrEmpty(strCompTypeName))
				{
					return null;
				}
				Component component = null;
				component = gameObj.GetComponent(strCompTypeName);
				if (!component && bAddOnMissing)
				{
					Type type = Type.GetType(strCompTypeName);
					if (type != null)
					{
						component = gameObj.AddComponent(type);
					}
				}
				return component;
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError(ex.Message + " trace: " + ex.StackTrace);
				return null;
			}
		}

		public static T GetChildComponent<T>(GameObject gameObj, string strChildName, bool bRecurrence = false) where T : Component
		{
			try
			{
				if (string.IsNullOrEmpty(strChildName) || gameObj == null)
				{
					return (T)null;
				}
				if (gameObj.transform.childCount <= 0)
				{
					return (T)null;
				}
				Component component = null;
				Transform transform = gameObj.transform.Find(strChildName);
				if (transform != null)
				{
					return transform.gameObject.GetComponent<T>();
				}
				Component[] componentsInChildren = gameObj.transform.GetComponentsInChildren<T>(includeInactive: true);
				if (componentsInChildren.Length > 0)
				{
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						if (componentsInChildren[i] != null && componentsInChildren[i].gameObject != null && (string.IsNullOrEmpty(strChildName) || componentsInChildren[i].gameObject.name == strChildName))
						{
							component = componentsInChildren[i];
							break;
						}
					}
				}
				if (!component && bRecurrence)
				{
					for (int j = 0; j < gameObj.transform.childCount; j++)
					{
						Transform child = gameObj.transform.GetChild(j);
						if ((bool)child && !(child.gameObject == gameObj))
						{
							component = GetChildComponent<T>(child.gameObject, strChildName, bRecurrence);
							if (component != null)
							{
								break;
							}
						}
					}
				}
				return (T)component;
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError(ex.Message + " trace: " + ex.StackTrace);
				return (T)null;
			}
		}

		public static Component GetChildComponent(string strCompTypeName, GameObject gameObj, string strChildName, bool bRecurrence = false)
		{
			try
			{
				if (!gameObj)
				{
					return null;
				}
				if (string.IsNullOrEmpty(strCompTypeName) || string.IsNullOrEmpty(strChildName))
				{
					return null;
				}
				Type type = Type.GetType(strCompTypeName);
				if (type == null)
				{
					return null;
				}
				Component component = null;
				Transform transform = null;
				bool flag = strChildName.Contains("/");
				if (!string.IsNullOrEmpty(strChildName))
				{
					transform = gameObj.transform.Find(strChildName);
				}
				if ((bool)transform)
				{
					return transform.gameObject.GetComponent(type);
				}
				Component[] componentsInChildren = gameObj.transform.GetComponentsInChildren(type, includeInactive: true);
				if (componentsInChildren.Length > 0)
				{
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						if (!(componentsInChildren[i] != null) || !(componentsInChildren[i].gameObject != null))
						{
							continue;
						}
						if (flag)
						{
							string text = GetFullParentsRelationPath(componentsInChildren[i].transform, gameObj.name);
							if (text.Contains(gameObj.name + "/"))
							{
								text = text.Replace(gameObj.name + "/", string.Empty);
							}
							if (string.Equals(strChildName, text))
							{
								component = componentsInChildren[i];
								break;
							}
						}
						else if (string.IsNullOrEmpty(strChildName) || componentsInChildren[i].gameObject.name == strChildName)
						{
							component = componentsInChildren[i];
							break;
						}
					}
				}
				if (!component && !flag && bRecurrence)
				{
					for (int j = 0; j < gameObj.transform.childCount; j++)
					{
						Transform child = gameObj.transform.GetChild(j);
						if ((bool)child && !(child.gameObject == gameObj))
						{
							component = GetChildComponent(strCompTypeName, child.gameObject, strChildName, bRecurrence);
							if (component != null)
							{
								break;
							}
						}
					}
				}
				return component;
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError(ex.Message + " trace: " + ex.StackTrace);
				return null;
			}
		}

		public static Component IdxGetChildComponent(GameObject gameObj, string strChildName, int iChildIdx, string strCompTypeName, bool bRecurrence = false)
		{
			if (string.IsNullOrEmpty(strCompTypeName))
			{
				return null;
			}
			if (iChildIdx < 0)
			{
				return null;
			}
			Type type = Type.GetType(strCompTypeName);
			if (type == null)
			{
				return null;
			}
			GameObject gameObject = FindObjChild(gameObj, strChildName, bRecurrence);
			if (!gameObject)
			{
				return null;
			}
			Component[] components = gameObject.GetComponents(type);
			if (components == null || components.Length <= 0 || components.Length - 1 < iChildIdx)
			{
				return null;
			}
			return components[iChildIdx];
		}

		public static T[] GetOneChildComponents<T>(GameObject oParent, string strTargetParentName) where T : Component
		{
			if (!oParent)
			{
				return null;
			}
			if (string.IsNullOrEmpty(strTargetParentName))
			{
				return null;
			}
			GameObject gameObject = FindObjChild(oParent, strTargetParentName, bRecurrence: true);
			if (!gameObject)
			{
				return null;
			}
			return gameObject.GetComponentsInChildren<T>(includeInactive: true);
		}

		public static Component[] GetOneChildComponents(GameObject oParent, string strTargetParentName, string strCompTypeName, int iShrinkLevel)
		{
			if (!oParent)
			{
				return null;
			}
			if (string.IsNullOrEmpty(strTargetParentName))
			{
				return null;
			}
			if (string.IsNullOrEmpty(strCompTypeName))
			{
				return null;
			}
			Type type = Type.GetType(strCompTypeName);
			if (type == null)
			{
				return null;
			}
			GameObject gameObject = FindObjChild(oParent, strTargetParentName, bRecurrence: true);
			if (!gameObject && iShrinkLevel > 0)
			{
				gameObject = LocateObjWithModifyPath(oParent, strTargetParentName, iShrinkLevel);
				if (!gameObject)
				{
					return null;
				}
			}
			return gameObject.GetComponentsInChildren(type, includeInactive: true);
		}

		public static void GetAllComponentsWithChildren<T>(Transform trTarget, ref List<T> tList) where T : Component
		{
			if (!trTarget)
			{
				return;
			}
			T[] components = trTarget.GetComponents<T>();
			if (components != null && components.Length > 0)
			{
				if (tList == null)
				{
					tList = new List<T>();
				}
				tList.AddRange(components);
			}
			if (trTarget.childCount <= 0)
			{
				return;
			}
			for (int i = 0; i < trTarget.childCount; i++)
			{
				Transform child = trTarget.GetChild(i);
				if ((bool)child && !(child == trTarget))
				{
					GetAllComponentsWithChildren(child, ref tList);
				}
			}
		}

		public static void GetAllComponentsWithChildren(Type tp, Transform trTarget, ref List<Component> tList)
		{
			if (!trTarget)
			{
				return;
			}
			Component[] components = trTarget.GetComponents(tp);
			if (components != null && components.Length > 0)
			{
				if (tList == null)
				{
					tList = new List<Component>();
				}
				tList.AddRange(components);
			}
			if (trTarget.childCount <= 0)
			{
				return;
			}
			for (int i = 0; i < trTarget.childCount; i++)
			{
				Transform child = trTarget.GetChild(i);
				if ((bool)child && !(child == trTarget))
				{
					GetAllComponentsWithChildren(tp, child, ref tList);
				}
			}
		}

		public static Component IdxGetOneChildComponent(GameObject oParent, string strTarParentName, string strCompTypeName, int iCompIdx, int iShrinkLevel)
		{
			Component[] oneChildComponents = GetOneChildComponents(oParent, strTarParentName, strCompTypeName, iShrinkLevel);
			if (oneChildComponents == null || oneChildComponents.Length <= 0 || oneChildComponents.Length - 1 < iCompIdx)
			{
				return null;
			}
			return oneChildComponents[iCompIdx];
		}

		public static T AddComponent<T>(GameObject gameObj) where T : Component
		{
			Component component = null;
			if (gameObj == null)
			{
				return (T)component;
			}
			component = GetComponent<T>(gameObj);
			if (component != null)
			{
				return (T)component;
			}
			return gameObj.AddComponent<T>();
		}

		public static T AddComponent<T>(GameObject gameObj, string strName) where T : Component
		{
			Component component = null;
			if (gameObj == null)
			{
				return (T)component;
			}
			component = GetChildComponent<T>(gameObj, strName);
			if (component != null)
			{
				return (T)component;
			}
			GameObject gameObject = new GameObject();
			gameObject.name = strName;
			Transform transform = gameObject.transform;
			transform.parent = gameObj.transform;
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			gameObject.layer = gameObj.layer;
			component = gameObject.AddComponent<T>();
			return (T)component;
		}

		public static T AddChildComponent<T>(GameObject oParent, string strObjName) where T : Component
		{
			Component component = null;
			if (oParent == null)
			{
				return (T)component;
			}
			Transform transform = oParent.transform.FindChild(strObjName);
			if (!transform)
			{
				return (T)component;
			}
			component = transform.gameObject.AddComponent<T>();
			return (T)component;
		}

		public static UIButton UIBtnAddClickMethod(GameObject oParent, string strBtnName, MonoBehaviour cCtrl, string strMethodName, bool bClearOld = true, bool bObjParam = false)
		{
			if (!oParent)
			{
				return null;
			}
			if (string.IsNullOrEmpty(strBtnName))
			{
				return null;
			}
			if (string.IsNullOrEmpty(strMethodName))
			{
				return null;
			}
			UIButton childComponent = GetChildComponent<UIButton>(oParent, strBtnName);
			if (childComponent != null)
			{
				if (bClearOld)
				{
					childComponent.onClick.Clear();
				}
				EventDelegate eventDelegate = new EventDelegate(cCtrl, strMethodName);
				if (bObjParam)
				{
					eventDelegate.parameters[0] = new EventDelegate.Parameter(childComponent.gameObject, "gameObject");
				}
				childComponent.onClick.Add(eventDelegate);
			}
			return childComponent;
		}

		public static void AddEventDelegate(List<EventDelegate> tarList, MonoBehaviour methodMono, string strMethodName, bool bOneShot = false, params object[] args)
		{
			if (tarList == null)
			{
				return;
			}
			EventDelegate eventDelegate = new EventDelegate(methodMono, strMethodName);
			eventDelegate.oneShot = bOneShot;
			if (args != null && args.Length > 0)
			{
				for (int i = 0; i < args.Length; i++)
				{
					if (args[i] is UnityEngine.Object)
					{
						eventDelegate.parameters[i] = new EventDelegate.Parameter(args[i] as UnityEngine.Object, args[i].GetType().Name);
					}
					else
					{
						eventDelegate.parameters[i] = new EventDelegate.Parameter(args[i]);
					}
				}
			}
			tarList.Add(eventDelegate);
		}

		public static UIAtlas GetInGameObjAtlasWithPicName(GameObject tObj, string strSpriteName)
		{
			if (tObj == null)
			{
				return null;
			}
			if (tObj.transform == null)
			{
				return null;
			}
			UISprite[] componentsInChildren = tObj.transform.GetComponentsInChildren<UISprite>(includeInactive: true);
			if (componentsInChildren.Length > 0)
			{
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					if (componentsInChildren[i] != null && componentsInChildren[i].atlas != null && componentsInChildren[i].atlas.GetSprite(strSpriteName) != null)
					{
						return componentsInChildren[i].atlas;
					}
				}
			}
			UIAtlas[] componentsInChildren2 = tObj.transform.GetComponentsInChildren<UIAtlas>(includeInactive: true);
			if (componentsInChildren2.Length > 0)
			{
				for (int j = 0; j < componentsInChildren2.Length; j++)
				{
					if (componentsInChildren2[j] != null && componentsInChildren2[j].GetSprite(strSpriteName) != null)
					{
						return componentsInChildren2[j];
					}
				}
			}
			return null;
		}

		public static bool HasAnyComponent(Transform tr)
		{
			Component[] components = tr.GetComponents<Component>();
			if (components == null || components.Length <= 0)
			{
				return false;
			}
			for (int i = 0; i < components.Length; i++)
			{
				if (!(components[i] is Transform))
				{
					return true;
				}
			}
			return false;
		}

		public static void SetZPos(Transform transf, float fZPos)
		{
			if (!(transf == null))
			{
				Vector3 localPosition = transf.localPosition;
				localPosition.z = fZPos;
				transf.localPosition = localPosition;
			}
		}

		public static void SetspriteName(UISprite uiSprite, string spriteName)
		{
			if (!string.IsNullOrEmpty(spriteName) && !(uiSprite == null))
			{
				uiSprite.spriteName = spriteName;
				float z = uiSprite.transform.localPosition.z;
				uiSprite.MakePixelPerfect();
				SetZPos(uiSprite.transform, z);
			}
		}

		public static void SetspriteNameAndNoSnap(UISprite uiSprite, string spriteName)
		{
			if (!string.IsNullOrEmpty(spriteName) && !(uiSprite == null))
			{
				uiSprite.spriteName = spriteName;
				float z = uiSprite.transform.localPosition.z;
				SetZPos(uiSprite.transform, z);
			}
		}

		public static void SetGOActive(GameObject _go, bool _bActive)
		{
			if (!_go)
			{
				if (BR.GDeveLog)
				{
					UnityEngine.Debug.LogWarning("警告: SetGOActive 目標物件不存在 ");
				}
			}
			else if (_go.activeSelf != _bActive)
			{
				_go.SetActive(_bActive);
			}
		}

		public static void SetGOActive(Component _Comp, bool bActive)
		{
			if ((bool)_Comp)
			{
				SetGOActive(_Comp.gameObject, bActive);
			}
		}

		public static void SetGOActive(Transform _go, bool _bActive)
		{
			if ((bool)_go && (bool)_go.gameObject)
			{
				SetGOActive(_go.gameObject, _bActive);
			}
		}

		public static void SetGOActive(object _go, bool _bActive)
		{
			if (_go != null)
			{
				if (_go is GameObject)
				{
					SetGOActive(_go as GameObject, _bActive);
				}
				else if (_go is Component)
				{
					SetGOActive(_go as Component, _bActive);
				}
			}
		}

		public static void SetGOParentActive(GameObject _go, bool _bActive)
		{
			if (!(_go == null) && !(_go.transform.parent.gameObject == null))
			{
				SetGOActive(_go.transform.parent.gameObject, _bActive);
			}
		}

		public static void SetLabelShow(UILabel uilabel, string strMsg, float fZPos)
		{
			if (!(uilabel == null))
			{
				uilabel.text = strMsg;
				uilabel.transform.localPosition = new Vector3(uilabel.transform.localPosition.x, uilabel.transform.localPosition.y, uilabel.transform.localPosition.z + fZPos);
			}
		}

		public static void SetLabelShow(UILabel uilabel, string strMsg)
		{
			if (!(uilabel == null))
			{
				uilabel.text = strMsg;
			}
		}

		public static void PureCallUITwnnerPlay<T>(GameObject _goHaveUITweener, int _iIndex) where T : UITweener
		{
			if (!(_goHaveUITweener == null))
			{
				T[] components = _goHaveUITweener.GetComponents<T>();
				if (components != null && components.Length >= _iIndex + 1 && components[_iIndex] != null)
				{
					components[_iIndex].Play(forward: true);
				}
			}
		}

		public static void PureCallUITwnnerPlay(GameObject _goHaveUITweener, int _iIndex)
		{
			PureCallUITwnnerPlay<UITweener>(_goHaveUITweener, _iIndex);
		}

		public static int TimeSecToShowHour(float fSec)
		{
			if (fSec < 1f)
			{
				return 0;
			}
			return (int)fSec / 3600;
		}

		public static int TimeSecToShowMin(float fSec)
		{
			if (fSec < 1f)
			{
				return 0;
			}
			return (int)fSec % 3600 / 60;
		}

		public static int TimeSecToShowSec(float fSec)
		{
			if (fSec < 1f)
			{
				return 0;
			}
			return (int)fSec % 3600 % 60;
		}

		public static float CountAngle(Vector3 a, Vector3 b)
		{
			float num = Mathf.Atan2(b.y - a.y, b.x - a.x) / (float)Math.PI * 180f;
			if (num < 0f)
			{
				num += 360f;
			}
			return num;
		}

		public static int g_Round(float fValue)
		{
			string s = fValue.ToString("0");
			return int.Parse(s);
		}

		public static long IpToLong(string IPAddr)
		{
			int num = int.Parse(IPAddr.Substring(0, IPAddr.IndexOf(".")));
			IPAddr = IPAddr.Substring(IPAddr.IndexOf(".") + 1);
			int num2 = int.Parse(IPAddr.Substring(0, IPAddr.IndexOf(".")));
			IPAddr = IPAddr.Substring(IPAddr.IndexOf(".") + 1);
			int num3 = int.Parse(IPAddr.Substring(0, IPAddr.IndexOf(".")));
			IPAddr = IPAddr.Substring(IPAddr.IndexOf(".") + 1);
			int num4 = int.Parse(IPAddr);
			return (num << 24) | (num2 << 16) | (num3 << 8) | num4;
		}

		public static int GetScrollStepValue(UIScrollBar _sb, int _iStepNumber)
		{
			int result = -1;
			if (_iStepNumber <= 1)
			{
				return result;
			}
			if (_sb == null)
			{
				return result;
			}
			float value = _sb.value;
			float num = 1f / (float)_iStepNumber;
			float num2 = 0f;
			for (int i = 0; i < _iStepNumber; i++)
			{
				num2 += num;
				if (value <= num2)
				{
					result = i;
					break;
				}
				if (i == _iStepNumber - 1 && value > num2)
				{
					result = i;
					break;
				}
			}
			return result;
		}

		public static bool WaitTime(ref DateTime DateTime, float fSeconds)
		{
			if (DateTime.Now.TimeOfDay.TotalSeconds >= DateTime.TimeOfDay.TotalSeconds + (double)fSeconds)
			{
				DateTime = DateTime.Now;
				return true;
			}
			return false;
		}

		public static string GetCompWithParentName(Component cComp)
		{
			if (cComp == null)
			{
				return "NotExistComponent";
			}
			string empty = string.Empty;
			empty = ((cComp.transform == null || cComp.transform.parent == null) ? "UnknowParent" : (string.IsNullOrEmpty(cComp.transform.parent.name) ? "NoNameParent" : cComp.transform.parent.name));
			if (string.IsNullOrEmpty(cComp.name))
			{
				return empty + ":NoNameComponent";
			}
			return empty + ":" + cComp.name;
		}

		public static byte[] CombineListByteArray(List<byte[]> _lst, bool bClearOnOutput = false)
		{
			if (_lst == null || _lst.Count <= 0)
			{
				return null;
			}
			int num = 0;
			for (int i = 0; i < _lst.Count; i++)
			{
				num += _lst[i].Length;
			}
			byte[] array = new byte[num];
			int num2 = 0;
			for (int j = 0; j < _lst.Count; j++)
			{
				Buffer.BlockCopy(_lst[j], 0, array, num2, _lst[j].Length);
				num2 += _lst[j].Length;
			}
			if (bClearOnOutput)
			{
				_lst.Clear();
			}
			return array;
		}

		public static GameObject LoadPrefabFormResources(string strName, Transform Parent)
		{
			UnityEngine.Object @object = Resources.Load(strName);
			if (!@object)
			{
				return null;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(@object) as GameObject;
			if ((bool)gameObject)
			{
				gameObject.transform.SetParent(Parent, worldPositionStays: false);
				gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
				@object = null;
			}
			return gameObject;
		}

		public static UIButton CreateBtnClick(GameObject goParent, string BtnName, string TagName, MonoBehaviour target, string methodName, bool bClearOld = true)
		{
			Transform transform = goParent.transform.Find(BtnName);
			UIButton uIButton = null;
			if (transform != null)
			{
				uIButton = transform.GetComponent<UIButton>();
			}
			if (uIButton != null)
			{
				if (bClearOld)
				{
					uIButton.onClick.Clear();
				}
				uIButton.name = TagName;
				EventDelegate eventDelegate = new EventDelegate(target, methodName);
				eventDelegate.parameters[0] = new EventDelegate.Parameter(uIButton, "gameObject");
				uIButton.onClick.Add(eventDelegate);
			}
			return uIButton;
		}

		public static void Nothing()
		{
		}

		public static Action DoNothing()
		{
			return delegate
			{
				Nothing();
			};
		}

		public static int AnalyseBit(int iWord, byte byBitCount, byte byGetPos)
		{
			int num = 0;
			return (int)((float)(iWord >> byBitCount * (byGetPos - 1)) % Mathf.Round(Mathf.Pow(2f, (int)byBitCount)));
		}

		public static void DoDestoryDictObj(IEnumerable<GameObject> IColObjs)
		{
			if (IColObjs == null)
			{
				return;
			}
			List<GameObject> list = null;
			list = ((!(IColObjs is List<GameObject>)) ? new List<GameObject>(IColObjs) : ((List<GameObject>)IColObjs));
			if (list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if ((bool)list[i])
					{
						UnityEngine.Object.Destroy(list[i]);
						list[i] = null;
					}
				}
			}
			list.Clear();
		}

		public static string DoDirPathFixTail(string strPath)
		{
			if (string.IsNullOrEmpty(strPath))
			{
				return strPath;
			}
			if (strPath.LastIndexOf("/") != strPath.Length - 1)
			{
				strPath += "/";
			}
			return strPath;
		}

		public static bool IsTxtFile(string strFilePathName)
		{
			strFilePathName = strFilePathName.ToLower();
			if (strFilePathName.EndsWith(".txt") || strFilePathName.EndsWith(".bytes"))
			{
				return true;
			}
			return false;
		}

		public static GameObject LoadGameObj(GameObject oPrefab, GameObject oParent)
		{
			if (!oPrefab)
			{
				return null;
			}
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(oPrefab);
			if ((bool)gameObject)
			{
				gameObject.name = oPrefab.name;
				Transform transform = gameObject.transform;
				if ((bool)oParent)
				{
					transform.parent = oParent.transform;
					transform.localPosition = oPrefab.transform.localPosition;
					transform.localScale = oPrefab.transform.localScale;
					transform.localRotation = oPrefab.transform.localRotation;
				}
				else
				{
					transform.localPosition = Vector3.zero;
					transform.localScale = Vector3.one;
					transform.localRotation = Quaternion.identity;
				}
				DoFixJustNewObjShader(transform);
			}
			return gameObject;
		}

		public static void DoFixJustNewObjShader(Transform trNew, bool bFixToMobile = false)
		{
			List<Material> list = new List<Material>();
			UIAtlas[] components = trNew.GetComponents<UIAtlas>();
			if (components != null && components.Length > 0)
			{
				for (int i = 0; i < components.Length; i++)
				{
					if (!(components[i].spriteMaterial == null) && !(components[i].spriteMaterial.shader == null) && !list.Contains(components[i].spriteMaterial))
					{
						list.Add(components[i].spriteMaterial);
					}
				}
			}
			Renderer[] components2 = trNew.GetComponents<Renderer>();
			if (components2 != null && components2.Length > 0)
			{
				for (int j = 0; j < components2.Length; j++)
				{
					if (components2[j].sharedMaterials == null || components2[j].sharedMaterials.Length <= 0)
					{
						continue;
					}
					for (int k = 0; k < components2[j].sharedMaterials.Length; k++)
					{
						if ((bool)components2[j].sharedMaterials[k] && !list.Contains(components2[j].sharedMaterials[k]))
						{
							list.Add(components2[j].sharedMaterials[k]);
						}
					}
				}
			}
			if (list != null && list.Count > 0)
			{
				string text = null;
				for (int l = 0; l < list.Count; l++)
				{
					text = list[l].shader.name;
					Shader shader = null;
					if (bFixToMobile)
					{
						shader = Shader.Find("Mobile/" + text);
					}
					if (shader == null)
					{
						shader = Shader.Find(text);
					}
					list[l].shader = shader;
				}
				list.Clear();
			}
			if (trNew.childCount <= 0)
			{
				return;
			}
			for (int m = 0; m < trNew.childCount; m++)
			{
				Transform child = trNew.GetChild(m);
				if (!(child == null) && !(child == trNew))
				{
					DoFixJustNewObjShader(child);
				}
			}
		}

		public static void OrigLoadingShow()
		{
			Handheld.SetActivityIndicatorStyle(AndroidActivityIndicatorStyle.Small);
			Handheld.StartActivityIndicator();
		}

		public static void OrigLoadingStop()
		{
			Handheld.StopActivityIndicator();
		}

		public static UnityEngine.Object FindObjectOfType(string strObjTypeName)
		{
			Type type = Type.GetType(strObjTypeName);
			if (type == null)
			{
				return null;
			}
			return UnityEngine.Object.FindObjectOfType(type);
		}

		public static T AryObjtoT<T>(object[] oAry, int iIndex = 0)
		{
			if (oAry == null || oAry.Length <= 0 || iIndex < 0 || oAry.Length - 1 < iIndex)
			{
				return default(T);
			}
			object obj = oAry[iIndex];
			if (obj == null)
			{
				return default(T);
			}
			if (!(obj is T))
			{
				return default(T);
			}
			return (T)obj;
		}

		public static T AryObjtoT<T>(object[] oAry, int iIndex, T defaultValue)
		{
			if (oAry == null || oAry.Length <= 0 || iIndex < 0 || oAry.Length - 1 < iIndex)
			{
				return defaultValue;
			}
			object obj = oAry[iIndex];
			if (obj == null)
			{
				return defaultValue;
			}
			if (!(obj is T))
			{
				return defaultValue;
			}
			return (T)obj;
		}

		public static bool ObjIsNumber(object o)
		{
			return o is sbyte || o is byte || o is short || o is ushort || o is int || o is uint || o is long || o is ulong || o is float || o is double || o is decimal;
		}

		public static void TangentSolver(Mesh theMesh)
		{
			int vertexCount = theMesh.vertexCount;
			Vector3[] vertices = theMesh.vertices;
			Vector3[] normals = theMesh.normals;
			Vector2[] uv = theMesh.uv;
			int[] triangles = theMesh.triangles;
			int num = triangles.Length / 3;
			Vector4[] array = new Vector4[vertexCount];
			Vector3[] array2 = new Vector3[vertexCount];
			Vector3[] array3 = new Vector3[vertexCount];
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				int num3 = triangles[num2];
				int num4 = triangles[num2 + 1];
				int num5 = triangles[num2 + 2];
				Vector3 vector = vertices[num3];
				Vector3 vector2 = vertices[num4];
				Vector3 vector3 = vertices[num5];
				Vector2 vector4 = uv[num3];
				Vector2 vector5 = uv[num4];
				Vector2 vector6 = uv[num5];
				float num6 = vector2.x - vector.x;
				float num7 = vector3.x - vector.x;
				float num8 = vector2.y - vector.y;
				float num9 = vector3.y - vector.y;
				float num10 = vector2.z - vector.z;
				float num11 = vector3.z - vector.z;
				float num12 = vector5.x - vector4.x;
				float num13 = vector6.x - vector4.x;
				float num14 = vector5.y - vector4.y;
				float num15 = vector6.y - vector4.y;
				float num16 = 1f / (num12 * num15 - num13 * num14);
				Vector3 vector7 = new Vector3((num15 * num6 - num14 * num7) * num16, (num15 * num8 - num14 * num9) * num16, (num15 * num10 - num14 * num11) * num16);
				Vector3 vector8 = new Vector3((num12 * num7 - num13 * num6) * num16, (num12 * num9 - num13 * num8) * num16, (num12 * num11 - num13 * num10) * num16);
				array2[num3] += vector7;
				array2[num4] += vector7;
				array2[num5] += vector7;
				array3[num3] += vector8;
				array3[num4] += vector8;
				array3[num5] += vector8;
				num2 += 3;
			}
			for (int j = 0; j < vertexCount; j++)
			{
				Vector3 normal = normals[j];
				Vector3 tangent = array2[j];
				Vector3.OrthoNormalize(ref normal, ref tangent);
				array[j].x = tangent.x;
				array[j].y = tangent.y;
				array[j].z = tangent.z;
				array[j].w = ((!((double)Vector3.Dot(Vector3.Cross(normal, tangent), array3[j]) < 0.0)) ? 1f : (-1f));
			}
			theMesh.tangents = array;
		}

		public static string CombineStr(List<string> lst, string strSplit = null)
		{
			if (lst == null || lst.Count <= 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < lst.Count; i++)
			{
				if (!string.IsNullOrEmpty(strSplit) && i > 0)
				{
					stringBuilder.Append(strSplit);
				}
				stringBuilder.Append(lst[i]);
			}
			return stringBuilder.ToString();
		}

		public static string CombineStr(params object[] objParam)
		{
			if (objParam == null || objParam.Length <= 0)
			{
				return string.Empty;
			}
			if (objParam.Length <= 4)
			{
				string text = string.Empty;
				for (int i = 0; i < objParam.Length; i++)
				{
					text += objParam[i];
				}
				return text;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int j = 0; j < objParam.Length; j++)
			{
				stringBuilder.Append(objParam[j]);
			}
			return stringBuilder.ToString();
		}

		public static T GetFirstParentComponent<T>(Component cComp) where T : Component
		{
			if (!cComp)
			{
				return (T)null;
			}
			return GetFirstParentComponent<T>(cComp.gameObject);
		}

		public static T GetFirstParentComponent<T>(GameObject obj) where T : Component
		{
			if (!obj)
			{
				return (T)null;
			}
			T val = obj.GetComponent<T>();
			if (!val)
			{
				val = obj.GetComponentInParent<T>();
			}
			return val;
		}

		public static string MemSafeToString(string strOrig, int iNewValue, StringComparison eCompOpt = StringComparison.Ordinal)
		{
			int result = iNewValue;
			if (!int.TryParse(strOrig, out result) || result != iNewValue)
			{
				return MemSafeToString(strOrig, iNewValue.ToString(), eCompOpt);
			}
			return strOrig;
		}

		public static string MemSafeToString(string strOrig, string strNewValue, StringComparison eCompOpt = StringComparison.Ordinal)
		{
			if (!string.Equals(strOrig, strNewValue, eCompOpt))
			{
				return strNewValue;
			}
			return strOrig;
		}

		public static Encoding GetEncoding(string filename)
		{
			byte[] array = new byte[4];
			using (FileStream fileStream = new FileStream(filename, FileMode.Open, FileAccess.Read))
			{
				fileStream.Read(array, 0, 4);
			}
			if (array[0] == 43 && array[1] == 47 && array[2] == 118)
			{
				return Encoding.UTF7;
			}
			if (array[0] == 239 && array[1] == 187 && array[2] == 191)
			{
				return Encoding.UTF8;
			}
			if (array[0] == byte.MaxValue && array[1] == 254)
			{
				return Encoding.Unicode;
			}
			if (array[0] == 254 && array[1] == byte.MaxValue)
			{
				return Encoding.BigEndianUnicode;
			}
			if (array[0] == 0 && array[1] == 0 && array[2] == 254 && array[3] == byte.MaxValue)
			{
				return Encoding.UTF32;
			}
			return Encoding.ASCII;
		}

		public static bool IsDigitString(string strInput, bool bAllowSpace = false)
		{
			for (int i = 0; i < strInput.Length; i++)
			{
				if ((strInput[i] < '0' || strInput[i] > '9') && (strInput[i] != ' ' || !bAllowSpace))
				{
					return false;
				}
			}
			return true;
		}

		public static void Split<T>(T[] refArray, int size, out T[][] outArray)
		{
			outArray = new T[size][];
			for (int i = 0; i < size; i++)
			{
				if (i + 1 < size)
				{
					outArray[i] = refArray.Skip(refArray.Length / size * i).Take(refArray.Length / size).ToArray();
				}
				else
				{
					outArray[i] = refArray.Skip(refArray.Length / size * i).Take(refArray.Length / size + refArray.Length % size).ToArray();
				}
			}
		}
	}
}
