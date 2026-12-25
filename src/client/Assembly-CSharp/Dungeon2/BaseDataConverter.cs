using System;

namespace Dungeon2
{
	public abstract class BaseDataConverter<T> : IDataConverter
	{
		protected string[] values;

		protected string[] seperators;

		public void StartParse(string v, string seps = "=")
		{
			string[] array = v.Split(new string[3] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
			values = array;
			seperators = new string[1] { seps };
			if (values == null)
			{
				return;
			}
			int num = values.Length;
			string[] separator = seperators;
			for (int i = 0; i < num; i++)
			{
				string text = values[i];
				string[] array2 = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
				if (array2.Length == 2)
				{
					ParseKeyValue(array2[0], array2[1]);
				}
			}
			PostParse();
		}

		public abstract void Reset();

		public abstract object Get();

		protected abstract void ParseKeyValue(string key, string value);

		protected abstract void PostParse();
	}
}
