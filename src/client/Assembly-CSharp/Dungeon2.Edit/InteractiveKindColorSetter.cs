using System.Collections.Generic;
using UnityEngine;

namespace Dungeon2.Edit
{
	public class InteractiveKindColorSetter : MonoBehaviour
	{
		[SerializeField]
		private List<KindColorSetting> _settings;

		private Dictionary<InteractiveKind, int> _map;

		private void Awake()
		{
			_map = new Dictionary<InteractiveKind, int>(InteractiveKindComparer.CommInst);
			for (int i = 0; i < _settings.Count; i++)
			{
				KindColorSetting kindColorSetting = _settings[i];
				_map[kindColorSetting.kind] = i;
			}
		}

		public Color GetColor(InteractiveKind kind)
		{
			if (!_map.ContainsKey(kind))
			{
				return Color.red;
			}
			return _settings[_map[kind]].color;
		}
	}
}
