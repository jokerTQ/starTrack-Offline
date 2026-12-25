using System.Collections.Generic;
using UnityEngine;

namespace Game.Avg.Fx
{
	public class FxZoomIn : MonoBehaviour
	{
		private class ZoomInData
		{
			public GameObject go;

			public Vector3 OriPosition;

			public Vector3 OriScale;
		}

		[SerializeField]
		private Vector3 _position;

		[SerializeField]
		private Vector3 _scale;

		private Dictionary<GameObject, ZoomInData> _items;

		private bool _initDone;

		private void OnDestroy()
		{
			if (_initDone)
			{
				_items.Clear();
				_items = null;
			}
		}

		private void Init()
		{
			if (!_initDone)
			{
				_initDone = true;
				_items = new Dictionary<GameObject, ZoomInData>();
			}
		}

		private bool IsZoomIn(GameObject go)
		{
			return _items.ContainsKey(go);
		}

		private void AddZoomIn(GameObject go)
		{
			ZoomInData zoomInData = new ZoomInData();
			zoomInData.go = go;
			zoomInData.OriPosition = go.transform.localPosition;
			zoomInData.OriScale = go.transform.localScale;
			ZoomInData value = zoomInData;
			go.transform.localPosition += _position;
			go.transform.localScale += _scale;
			_items.Add(go, value);
		}

		private void RemoveZoomIn(GameObject go)
		{
			ZoomInData zoomInData = _items[go];
			_items.Remove(go);
			go.transform.localPosition = zoomInData.OriPosition;
			go.transform.localScale = zoomInData.OriScale;
		}

		public void ZoomIn(GameObject go)
		{
			Init();
			if (!IsZoomIn(go))
			{
				AddZoomIn(go);
			}
		}

		public void ZoomRevert(GameObject go)
		{
			Init();
			List<GameObject> list = new List<GameObject>(_items.Keys);
			for (int i = 0; i < list.Count; i++)
			{
				RemoveZoomIn(list[i]);
			}
		}

		public void ZoomRevertAll()
		{
			Init();
			List<GameObject> list = new List<GameObject>(_items.Keys);
			for (int i = 0; i < list.Count; i++)
			{
				RemoveZoomIn(list[i]);
			}
		}
	}
}
