using System;
using System.Text;

namespace Dungeon2
{
	public class InteractData : ICloneable
	{
		public string Uid { get; set; }

		public int Sid { get; set; }

		public string ModelName { get; set; }

		public InteractiveKind Kind { get; set; }

		public InteractDirection Dir { get; set; }

		public string[] Params { get; set; }

		public void AssignValue(string[] values)
		{
			Uid = values[0];
			Sid = int.Parse(values[1]);
			ModelName = values[2];
			Kind = (InteractiveKind)int.Parse(values[3]);
			Dir = (InteractDirection)int.Parse(values[4]);
			Params = values[5].Split('&');
		}

		public bool HasData()
		{
			return Kind != InteractiveKind.None;
		}

		public string GetParam(int index)
		{
			if (Params == null)
			{
				return string.Empty;
			}
			if (index >= Params.Length)
			{
				return string.Empty;
			}
			return Params[index];
		}

		public bool GetIntParam(int index, out int value)
		{
			string param = GetParam(index);
			return int.TryParse(param, out value);
		}

		public bool GetBoolParam(int index, out bool value)
		{
			string param = GetParam(index);
			if (string.IsNullOrEmpty(param))
			{
				value = false;
				return false;
			}
			if (param.Trim() == "1" || param.Trim().ToLower() == "true")
			{
				value = true;
			}
			else
			{
				value = false;
			}
			return true;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append((!string.IsNullOrEmpty(Uid)) ? Uid : "0");
			stringBuilder.Append(":");
			stringBuilder.Append(Sid);
			stringBuilder.Append(":");
			stringBuilder.Append(ModelName);
			stringBuilder.Append(":");
			stringBuilder.Append((int)Kind);
			stringBuilder.Append(":");
			stringBuilder.Append((int)Dir);
			stringBuilder.Append(":");
			stringBuilder.Append((Params != null) ? string.Join("&", Params) : string.Empty);
			return stringBuilder.ToString();
		}

		public object Clone()
		{
			InteractData interactData = (InteractData)MemberwiseClone();
			interactData.Params = (string[])Params.Clone();
			return interactData;
		}
	}
}
