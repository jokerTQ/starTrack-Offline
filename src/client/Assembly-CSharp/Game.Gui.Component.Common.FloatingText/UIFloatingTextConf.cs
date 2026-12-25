using System.Collections.Generic;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Common.FloatingText
{
	public class UIFloatingTextConf : MonoBehaviour
	{
		[SerializeField]
		[HideInInspector]
		private float _spacingTime = 0.5f;

		[HideInInspector]
		[SerializeField]
		private List<FloatingTextData> _datas = new List<FloatingTextData>();

		private Dictionary<int, FloatingTextData> _tables;

		private GameObject _pool;

		private Transform Pool
		{
			get
			{
				if (!_pool)
				{
					_pool = new GameObject("Pool");
					_pool.transform.SetParent(base.transform, worldPositionStays: false);
				}
				return _pool.transform;
			}
		}

		public float SpacingTime => _spacingTime;

		public Dictionary<int, FloatingTextData> Tabels
		{
			get
			{
				if (_tables == null)
				{
					_tables = new Dictionary<int, FloatingTextData>();
					for (int i = 0; i < _datas.Count; i++)
					{
						if (!_tables.ContainsKey(_datas[i].Id))
						{
							_tables.Add(_datas[i].Id, _datas[i]);
							continue;
						}
						Log.Error("There aready have same ID in Pool !", _datas[i].Id);
					}
				}
				return _tables;
			}
		}

		public Camera MainCamera { get; set; }

		public void CloneAndPlay(FTData data)
		{
			if (Tabels.ContainsKey(data.id))
			{
				GameObject gameObject = (GameObject)Object.Instantiate(Tabels[data.id].Prefab);
				gameObject.transform.SetParent(Pool, worldPositionStays: false);
				gameObject.SetGoActive(bActive: true);
				if (data.camera == null)
				{
					data.camera = MainCamera;
				}
				if (data.spacingTimeRatio > 0)
				{
					data.delay = _spacingTime * (float)data.spacingTimeRatio;
				}
				UIFloatingText component = gameObject.GetComponent<UIFloatingText>();
				component.Play(data);
			}
		}

		private void Awake()
		{
			if (Tabels == null)
			{
				base.gameObject.SetGoActive(bActive: false);
			}
		}
	}
}
