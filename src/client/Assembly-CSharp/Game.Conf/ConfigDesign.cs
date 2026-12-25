using System.Collections.Generic;
using UnityEngine;

namespace Game.Conf
{
	public sealed class ConfigDesign : ScriptableObject
	{
		[SerializeField]
		private List<OverWriteDesignData> _overWriteDesignDatas;

		public List<OverWriteDesignData> OverWriteDesignDatas
		{
			get
			{
				return _overWriteDesignDatas;
			}
			set
			{
				_overWriteDesignDatas = value;
			}
		}
	}
}
