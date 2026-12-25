using System;
using System.Text;
using UnityEngine;

namespace Dungeon2
{
	public class NodeData : ICloneable
	{
		public string KeyName { get; set; }

		public bool Movable { get; set; }

		public InteractData Interact { get; set; }

		public void Init(string key)
		{
			KeyName = key;
			Movable = false;
			Interact = null;
		}

		public bool HasData()
		{
			return string.IsNullOrEmpty(KeyName);
		}

		public bool HasInteract()
		{
			return Interact != null && Interact.HasData();
		}

		public void ClearInteract()
		{
			Interact = null;
		}

		public Vector3 GetCoordinate()
		{
			if (string.IsNullOrEmpty(KeyName))
			{
				return Vector3.one;
			}
			string[] array = KeyName.Split('_');
			if (array.Length != 2)
			{
				return Vector3.one;
			}
			int result = -1;
			int result2 = -1;
			bool flag = int.TryParse(array[0].Replace("$C", string.Empty), out result);
			bool flag2 = int.TryParse(array[1], out result2);
			if (!flag || !flag2)
			{
				return Vector3.one;
			}
			return new Vector3(result, 0f, result2);
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append((!Movable) ? "0" : "1");
			stringBuilder.Append(",");
			if (HasInteract())
			{
				stringBuilder.Append(Interact.ToString());
			}
			return stringBuilder.ToString();
		}

		public object Clone()
		{
			NodeData nodeData = (NodeData)MemberwiseClone();
			if (HasInteract())
			{
				nodeData.Interact = (InteractData)Interact.Clone();
			}
			return nodeData;
		}
	}
}
