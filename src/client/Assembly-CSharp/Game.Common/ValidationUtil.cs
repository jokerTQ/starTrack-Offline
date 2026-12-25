using System;
using TitanUtil;

namespace Game.Common
{
	public class ValidationUtil
	{
		public static void ArgumentNotNull(object value, string parameterName, string message = "")
		{
			if (value == null)
			{
				Log.Error("ValidationUtil.ArgumentNotNull: {0}, msg: {1}", parameterName, message);
				throw new ArgumentNullException(parameterName, message);
			}
		}

		public static void NumericIsNullOrZero(object value, string parameterName)
		{
			if (((float)Convert.ChangeType(value, typeof(float))).Equals(0f))
			{
				Log.Error("ValidationUtil.NumericIsNullOrZero: {0}", parameterName);
				throw new ArgumentException("Numeric should NOT be 0", parameterName);
			}
		}

		public static void StringNotNullOrEmpty(string value, string parameterName)
		{
			if (string.IsNullOrEmpty(value))
			{
				Log.Error("ValidationUtil.StringNotNullOrEmpty: {0}", parameterName);
				throw new ArgumentException("String value is null or empty", parameterName);
			}
		}
	}
}
