using System;
using System.Collections;
using System.Reflection;
using Game.Design;

namespace Game.Player.Role
{
	public static class Utility
	{
		private static void DoClearObject(FieldInfo fInfo, object target)
		{
			Type @interface = fInfo.FieldType.GetInterface("IDisposable", ignoreCase: true);
			if (@interface != null)
			{
				((IDisposable)fInfo.GetValue(target))?.Dispose();
			}
			Type interface2 = fInfo.FieldType.GetInterface("IDictionary", ignoreCase: true);
			if (interface2 != null)
			{
				((IDictionary)fInfo.GetValue(target))?.Clear();
			}
			Type interface3 = fInfo.FieldType.GetInterface("IList", ignoreCase: true);
			if (interface3 != null)
			{
				((IList)fInfo.GetValue(target))?.Clear();
			}
		}

		internal static void CloneToObject<T>(T objSource, ref T objTarget) where T : ICloneable
		{
			if (objSource == null)
			{
				objTarget = objSource;
				return;
			}
			if (objTarget == null)
			{
				objTarget = Activator.CreateInstance<T>();
			}
			Type typeFromHandle = typeof(T);
			FieldInfo[] fields = typeFromHandle.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo fieldInfo in fields)
			{
				try
				{
					DoClearObject(fieldInfo, objTarget);
					fieldInfo.SetValue(objTarget, CloneObject(fieldInfo.GetValue(objSource)));
				}
				catch (Exception ex)
				{
					throw new Exception($"CloneToObject exception:{ex.ToString()}, object type = {fieldInfo.Name}");
				}
			}
		}

		internal static object CloneObject(object objSource)
		{
			if (objSource == null)
			{
				return null;
			}
			Type type = objSource.GetType();
			object obj = null;
			if (type.Equals(typeof(string)) || type.IsValueType)
			{
				return objSource;
			}
			Type @interface = type.GetInterface("IDictionary", ignoreCase: true);
			Type interface2 = type.GetInterface("IList", ignoreCase: true);
			if (type.IsArray)
			{
				obj = Activator.CreateInstance(type, ((Array)objSource).Length);
			}
			else if (type.IsGenericType)
			{
				if (@interface != null)
				{
					int count = ((IDictionary)objSource).Count;
					PropertyInfo property = type.GetProperty("Comparer");
					object value = property.GetValue(objSource, null);
					obj = Activator.CreateInstance(type, count, value);
				}
				else if (interface2 != null)
				{
					int count2 = ((IList)objSource).Count;
					obj = Activator.CreateInstance(type, count2);
				}
			}
			if (obj == null)
			{
				obj = Activator.CreateInstance(type);
			}
			if (type.IsArray)
			{
				Array array = (Array)objSource;
				for (int i = 0; i < array.Length; i++)
				{
					((Array)obj).SetValue(CloneObject(array.GetValue(i)), i);
				}
			}
			else if (@interface != null)
			{
				IDictionary dictionary = (IDictionary)objSource;
				IDictionaryEnumerator enumerator = dictionary.GetEnumerator();
				while (enumerator.MoveNext())
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
					((IDictionary)obj).Add(dictionaryEntry.Key, CloneObject(dictionaryEntry.Value));
				}
			}
			else if (interface2 != null)
			{
				IList list = (IList)objSource;
				for (int j = 0; j < list.Count; j++)
				{
					((IList)obj).Add(CloneObject(list[j]));
				}
			}
			else
			{
				if (!(objSource is CloneableBase))
				{
					return objSource;
				}
				FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (FieldInfo fieldInfo in fields)
				{
					try
					{
						fieldInfo.SetValue(obj, CloneObject(fieldInfo.GetValue(objSource)));
					}
					catch (Exception ex)
					{
						throw new Exception($"clone exception:{ex.ToString()}, object type = {fieldInfo.Name}");
					}
				}
			}
			return obj;
		}

		public static bool GetRoleModuleNameHead(int iRowId, out string strRoleName, out int iAvgHeadId)
		{
			strRoleName = string.Empty;
			iAvgHeadId = 0;
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(iRowId);
			if (!row.IsAvailable())
			{
				return false;
			}
			R_DesignRoleModelInfoRow row2 = RTDesignUtil.RoleModelInfoForm.GetRow(row.ModelInfo);
			if (!row2.IsAvailable())
			{
				return false;
			}
			strRoleName = row2.Name;
			iAvgHeadId = row2.CharAvgHead;
			return true;
		}
	}
}
