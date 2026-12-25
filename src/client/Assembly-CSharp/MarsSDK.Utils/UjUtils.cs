using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace MarsSDK.Utils
{
	public sealed class UjUtils
	{
		public enum eMemFree
		{
			gc = 1,
			unloadUnusedAssets,
			all
		}

		private static StringBuilder _cvSb = new StringBuilder();

		public static void MemFree(eMemFree type)
		{
			if (type == eMemFree.all || type == eMemFree.unloadUnusedAssets)
			{
				Resources.UnloadUnusedAssets();
			}
			if (type == eMemFree.all || type == eMemFree.gc)
			{
				GC.Collect();
			}
		}

		public static string EncodeJsString(string s)
		{
			StringBuilder sb = new StringBuilder();
			sb.Append("\"");
			List<char> list = new List<char>(s.ToCharArray());
			list.ForEach(delegate(char c)
			{
				switch (c)
				{
				case '\'':
					sb.Append("\\'");
					break;
				case '"':
					sb.Append("\\\"");
					break;
				case '\\':
					sb.Append("\\\\");
					break;
				case '\b':
					sb.Append("\\b");
					break;
				case '\f':
					sb.Append("\\f");
					break;
				case '\n':
					sb.Append("\\n");
					break;
				case '\r':
					sb.Append("\\r");
					break;
				case '\t':
					sb.Append("\\t");
					break;
				default:
					if (c < ' ' || c > '\u007f')
					{
						sb.AppendFormat("\\u{0:X04}", (int)c);
					}
					else
					{
						sb.Append(c);
					}
					break;
				}
			});
			sb.Append("\"");
			return sb.ToString();
		}

		public static string ConvertHexStringToUnicode(string textStore)
		{
			_cvSb.Remove(0, _cvSb.Length);
			bool flag = false;
			int num = 0;
			for (int i = 0; i < textStore.Length; i++)
			{
				flag = false;
				if (i < textStore.Length - 1 && textStore[i] == '\\' && textStore[i + 1] == 'u')
				{
					num = int.Parse(textStore.Substring(i + 2, 4), NumberStyles.AllowHexSpecifier);
					_cvSb.Append(char.ConvertFromUtf32(Convert.ToInt32(num)));
					flag = true;
					i += 5;
				}
				if (!flag)
				{
					_cvSb.Append(textStore[i]);
				}
			}
			return _cvSb.ToString();
		}

		public static void ActivateRecursively(GameObject go, bool state)
		{
			if (state)
			{
				Activate(go.transform);
			}
			else
			{
				Deactivate(go.transform);
			}
		}

		public static void Deactivate(Transform t)
		{
			int i = 0;
			for (int childCount = t.childCount; i < childCount; i++)
			{
				Transform child = t.GetChild(i);
				Deactivate(child);
			}
			SetActiveSelf(t.gameObject, state: false);
		}

		public static void Activate(Transform t)
		{
			SetActiveSelf(t.gameObject, state: true);
			int i = 0;
			for (int childCount = t.childCount; i < childCount; i++)
			{
				Transform child = t.GetChild(i);
				Activate(child);
			}
		}

		public static void SetActiveChildren(GameObject go, bool state)
		{
			Transform transform = go.transform;
			if (state)
			{
				int i = 0;
				for (int childCount = transform.childCount; i < childCount; i++)
				{
					Transform child = transform.GetChild(i);
					Activate(child);
				}
			}
			else
			{
				int j = 0;
				for (int childCount2 = transform.childCount; j < childCount2; j++)
				{
					Transform child2 = transform.GetChild(j);
					Deactivate(child2);
				}
			}
		}

		public static void SetActiveSelf(GameObject go, bool state)
		{
			go.SetActive(state);
		}

		public static bool GetActive(GameObject go)
		{
			return (bool)go && go.activeInHierarchy;
		}

		public static string GetTargetLocalPath(string path)
		{
			int num = path.IndexOf("Assets");
			if (num != -1)
			{
				return path.Substring(num);
			}
			return path;
		}
	}
}
