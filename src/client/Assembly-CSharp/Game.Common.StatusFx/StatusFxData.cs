using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Game.Common.StatusFx
{
	[Serializable]
	public class StatusFxData
	{
		[SerializeField]
		private int _id;

		[SerializeField]
		private string _name = string.Empty;

		[SerializeField]
		private bool _isFreeze;

		[SerializeField]
		private bool _isInvisible;

		[SerializeField]
		[Range(-0.5f, 0.5f)]
		private float _scale;

		[SerializeField]
		private bool _oneShot;

		[SerializeField]
		private float _lifeTime;

		[SerializeField]
		[FormerlySerializedAs("_statusHotPoint")]
		private string _statusHardPoint = "hp_eff_body";

		[SerializeField]
		private GameObject _smallSize;

		[SerializeField]
		private GameObject _mediumSize;

		[SerializeField]
		private GameObject _largeSize;

		public int ID => _id;

		public string Name => _name;

		public bool IsFreeze => _isFreeze;

		public bool IsInvisible => _isInvisible;

		public bool IsScale => _scale != 0f;

		public float Scale => 1f + _scale;

		public bool IsOneShot => _oneShot;

		public float LifeTime => _lifeTime;

		public string StatusFxHp => _statusHardPoint;

		public GameObject GetCloneStatusFx(BodyType type)
		{
			switch (type)
			{
			case BodyType.Small:
				return InstantiateAndActive(_smallSize);
			case BodyType.Medium:
				return InstantiateAndActive(_mediumSize);
			case BodyType.Large:
				return InstantiateAndActive(_largeSize);
			default:
				return InstantiateAndActive(_smallSize);
			}
		}

		private GameObject InstantiateAndActive(GameObject go)
		{
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(go);
			gameObject.SetGoActive(bActive: true);
			return gameObject;
		}

		public static StatusFxData NewEmpty(Transform parent)
		{
			GameObject gameObject = new GameObject("empty");
			gameObject.transform.SetParent(parent);
			StatusFxData statusFxData = new StatusFxData();
			statusFxData._id = 0;
			statusFxData._name = "empty";
			statusFxData._isFreeze = false;
			statusFxData._smallSize = gameObject;
			statusFxData._mediumSize = gameObject;
			statusFxData._largeSize = gameObject;
			return statusFxData;
		}
	}
}
