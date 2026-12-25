using System.Collections.Generic;
using UnityEngine;

namespace Game.Common.Example
{
	public class ActiveTool : MonoBehaviour
	{
		[SerializeField]
		private List<GameObject> _targets = new List<GameObject>();

		[SerializeField]
		private float _delay = 0.5f;

		private bool _active;

		private bool Active
		{
			get
			{
				return _active;
			}
			set
			{
				if (_active != value)
				{
					for (int i = 0; i < _targets.Count; i++)
					{
						_targets[i].SetGoActive(value);
					}
					_active = value;
				}
			}
		}

		private void OnEnable()
		{
			Invoke("SetTargetActive", _delay);
		}

		private void OnDisable()
		{
			Active = false;
		}

		private void SetTargetActive()
		{
			Active = true;
		}
	}
}
