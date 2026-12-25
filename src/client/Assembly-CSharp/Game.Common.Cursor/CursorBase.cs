using System;
using System.Collections.Generic;
using TitanUtil;
using UnityEngine;

namespace Game.Common.Cursor
{
	[Serializable]
	public abstract class CursorBase<T, V> : MonoBehaviour where V : CursorHash<T>
	{
		[SerializeField]
		private List<V> _cursors;

		protected Dictionary<T, CursorConf> _nary;

		protected T _currState;

		public void CursorState(T cursor)
		{
			OnCursorState(cursor);
		}

		public void FollowTarget(Transform target)
		{
			OnFollowTarget(target);
		}

		private void Awake()
		{
			_nary = new Dictionary<T, CursorConf>();
			_currState = default(T);
			for (int i = 0; i < _cursors.Count; i++)
			{
				Dictionary<T, CursorConf> nary = _nary;
				V val = _cursors[i];
				if (nary.ContainsKey(val.EnKey))
				{
					V val2 = _cursors[i];
					Log.Error(string.Concat(val2.EnKey, " key Is already have!"));
					continue;
				}
				V val3 = _cursors[i];
				if (val3.Conf == null)
				{
					V val4 = _cursors[i];
					Log.Error(string.Concat(" There isn't have ", val4.EnKey, " MonoBehaviour!"));
					continue;
				}
				Dictionary<T, CursorConf> nary2 = _nary;
				V val5 = _cursors[i];
				T enKey = val5.EnKey;
				V val6 = _cursors[i];
				nary2.Add(enKey, val6.Conf);
				V val7 = _cursors[i];
				val7.GameObject.SetGoActive(bActive: false);
			}
			OnAwake();
		}

		private void Start()
		{
			OnStart();
		}

		private void Update()
		{
			OnUpdate();
		}

		protected abstract void OnAwake();

		protected abstract void OnStart();

		protected abstract void OnUpdate();

		protected abstract void OnCursorState(T cursor);

		protected abstract void OnFollowTarget(Transform target);
	}
}
