using System.Collections.Generic;
using TitanUtil;
using UnityEngine;

namespace Game.Res.Common
{
	public class AnimatorConf : MonoBehaviour
	{
		[SerializeField]
		private List<AnimatorData> _datas = new List<AnimatorData>();

		private Dictionary<string, AnimatorData> _dataMap;

		public bool HasData(string controllerName)
		{
			return _dataMap.ContainsKey(controllerName);
		}

		public AnimatorData GetData(string controllerName)
		{
			return _dataMap[controllerName];
		}

		private void Awake()
		{
			_dataMap = new Dictionary<string, AnimatorData>();
			for (int i = 0; i < _datas.Count; i++)
			{
				AnimatorData animatorData = _datas[i];
				animatorData.Awake();
				if (_dataMap.ContainsKey(animatorData.Controller))
				{
					Log.Warn("Duplicate ControllerName '{0}' detected", animatorData.Controller);
				}
				_dataMap.Add(animatorData.Controller, animatorData);
			}
		}
	}
}
