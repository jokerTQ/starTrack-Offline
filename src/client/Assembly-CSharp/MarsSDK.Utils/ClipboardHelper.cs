using System;
using System.Reflection;
using UnityEngine;

namespace MarsSDK.Utils
{
	public sealed class ClipboardHelper
	{
		private static PropertyInfo _systemCopyBufferProperty;

		public static string clipBoard
		{
			get
			{
				PropertyInfo systemCopyBufferProperty = GetSystemCopyBufferProperty();
				return (string)systemCopyBufferProperty.GetValue(null, null);
			}
			set
			{
				PropertyInfo systemCopyBufferProperty = GetSystemCopyBufferProperty();
				systemCopyBufferProperty.SetValue(null, value, null);
			}
		}

		private static PropertyInfo GetSystemCopyBufferProperty()
		{
			if (_systemCopyBufferProperty == null)
			{
				Type typeFromHandle = typeof(GUIUtility);
				_systemCopyBufferProperty = typeFromHandle.GetProperty("systemCopyBuffer", BindingFlags.Static | BindingFlags.NonPublic);
				if (_systemCopyBufferProperty == null)
				{
					throw new Exception("Can't access internal member 'GUIUtility.systemCopyBuffer' it may have been removed / renamed");
				}
			}
			return _systemCopyBufferProperty;
		}
	}
}
