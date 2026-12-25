using System.Collections.Generic;
using Game.Design;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIClassStringMap : MonoBehaviour
	{
		[SerializeField]
		private List<ClassStringData> _defineMap = new List<ClassStringData>();

		public string GetClassString(ClassType type)
		{
			for (int i = 0; i < _defineMap.Count; i++)
			{
				if (_defineMap[i].Type == type)
				{
					if (RTDesignUtil.TextForm.HasRow(_defineMap[i].StringID))
					{
						return RTDesignUtil.TextForm.GetRow(_defineMap[i].StringID).Text;
					}
					return string.Empty;
				}
			}
			return string.Empty;
		}
	}
}
