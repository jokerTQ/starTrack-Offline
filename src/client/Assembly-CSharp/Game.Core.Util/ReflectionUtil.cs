using System;
using System.Collections.Generic;
using System.Reflection;
using TitanUtil;

namespace Game.Core.Util
{
	public static class ReflectionUtil
	{
		private static List<FieldAttributeInfo> mfAttrList = new List<FieldAttributeInfo>();

		public static T[] GetPublicConstOrStaticReadOnlyFieldValues<T>(Type sourceClass, bool recursive = false)
		{
			BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy;
			return GetFieldValues<T>(sourceClass, flags, (FieldInfo fi) => fi.IsLiteral || fi.IsInitOnly, recursive);
		}

		public static T[] GetFieldValues<T>(Type sourceClass, BindingFlags flags, Func<FieldInfo, bool> filter = null, bool recursive = false)
		{
			List<FieldInfo> fields = GetFields(sourceClass, flags, (FieldInfo fi) => fi.FieldType == typeof(T) && (filter == null || filter(fi)), recursive);
			T[] array = new T[fields.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (T)fields[i].GetValue(null);
			}
			return array;
		}

		public static List<FieldAttributeInfo> GetFieldAttributes<T>(Type sourceClass, BindingFlags flags, Func<FieldInfo, bool> filter = null, bool recursive = false) where T : Attribute
		{
			mfAttrList.Clear();
			List<FieldInfo> fields = GetFields(sourceClass, flags, (FieldInfo fi) => filter == null || filter(fi), recursive);
			Attribute[] array = null;
			for (int i = 0; i < fields.Count; i++)
			{
				array = (Attribute[])fields[i].GetCustomAttributes(typeof(T), inherit: true);
				for (int j = 0; j < array.Length; j++)
				{
					mfAttrList.Add(new FieldAttributeInfo(fields[i], array[j]));
				}
			}
			fields.Clear();
			return mfAttrList;
		}

		public static void AssignPropertiesValue(object instance, Dictionary<string, string> propertiesValue)
		{
			if (propertiesValue == null)
			{
				Log.Error("propertiesValue is null");
				return;
			}
			using (Dictionary<string, string>.Enumerator enumerator = propertiesValue.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Log.Info("**{0}**{1}", enumerator.Current.Key, enumerator.Current.Value);
					PropertyInfo property = instance.GetType().GetProperty(enumerator.Current.Key);
					if (property != null && property.GetSetMethod() != null && !string.IsNullOrEmpty(enumerator.Current.Value))
					{
						try
						{
							property.SetValue(instance, ConvertValue(property.PropertyType, enumerator.Current.Value), null);
							Log.Info("property[\"{0}\"] value is :{1}", enumerator.Current.Key, property.GetGetMethod().Invoke(instance, null));
						}
						catch (Exception ex)
						{
							Log.Warn("property[\"{0}\"] set failed : {1}", enumerator.Current.Key, ex.Message);
						}
					}
				}
			}
		}

		public static Dictionary<string, string> GetPropertiesValue(object instance)
		{
			if (instance == null)
			{
				Log.Error("instance is null");
				return null;
			}
			PropertyInfo[] properties = instance.GetType().GetProperties();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			for (int i = 0; i < properties.Length; i++)
			{
				if (properties[i].GetGetMethod() == null)
				{
					continue;
				}
				try
				{
					object value = properties[i].GetValue(instance, null);
					if (value == null)
					{
						continue;
					}
					if (value.GetType().IsArray)
					{
						object[] array = value as object[];
						string text = string.Empty;
						for (int j = 0; j < array.Length; j++)
						{
							if (j != 0)
							{
								text += ",";
							}
							text += array[j].ToString();
						}
						dictionary.Add(properties[i].Name, text);
					}
					else
					{
						dictionary.Add(properties[i].Name, value.ToString());
					}
				}
				catch (Exception ex)
				{
					Log.Warn("property[\"{0}\"] get failed : {1}", properties[i].Name, ex.Message);
				}
			}
			return dictionary;
		}

		public static List<T> ScanClassAttributes<T>() where T : Attribute
		{
			List<T> list = new List<T>();
			Type typeFromHandle = typeof(T);
			Type[] types = typeFromHandle.Assembly.GetTypes();
			object[] array = null;
			for (int i = 0; i < types.Length; i++)
			{
				array = types[i].GetCustomAttributes(typeFromHandle, inherit: true);
				if (array != null && array.Length > 0)
				{
					for (int j = 0; j < array.Length; j++)
					{
						list.Add((T)array[j]);
					}
				}
			}
			return list;
		}

		private static object ConvertValue(Type propertyType, string value)
		{
			if (propertyType.IsEnum)
			{
				return Enum.Parse(propertyType, value);
			}
			if (propertyType.IsArray)
			{
				value = value.Trim();
				if (value == "null")
				{
					return null;
				}
				string[] array = value.Split(',');
				Type elementType = propertyType.GetElementType();
				if (elementType == typeof(int))
				{
					return Array.ConvertAll(array, int.Parse);
				}
				if (elementType == typeof(string))
				{
					return array;
				}
				if (elementType == typeof(bool))
				{
					return Array.ConvertAll(array, bool.Parse);
				}
				if (elementType == typeof(float))
				{
					return Array.ConvertAll(array, float.Parse);
				}
				throw new Exception($"There has no option to convert string to {elementType.ToString()}");
			}
			return Convert.ChangeType(value, propertyType, null);
		}

		private static List<FieldInfo> GetFields(Type sourceClass, BindingFlags flags, Func<FieldInfo, bool> filter = null, bool recursive = false)
		{
			List<FieldInfo> list = new List<FieldInfo>();
			FieldInfo[] fields = sourceClass.GetFields(flags);
			for (int i = 0; i < fields.Length; i++)
			{
				if (filter == null || filter(fields[i]))
				{
					list.Add(fields[i]);
				}
			}
			if (recursive && sourceClass.BaseType != null)
			{
				list.AddRange(GetFields(sourceClass.BaseType, flags, filter));
			}
			return list;
		}
	}
}
