using System;
using Game.Common;
using Game.Gui.Panel.Dungeon.Handler;
using Game.Gui.Panel.Dungeon.Request;
using UnityEngine;

namespace Game.Gui.Panel.Dungeon
{
	internal class MapScroller : IMapScroller
	{
		public const float PER_OFFSET = 20f;

		private MapUnit _target;

		private GameObject _map;

		private int _mapSize;

		private float _nowDist;

		private float _maxDist;

		private float _offset;

		private Vector3 _vecRole = new Vector3(0f, 0f, 0f);

		private Vector3 _vecNormal;

		private Vector3 _central;

		private float _maxOffset;

		public MapScroller(GameObject map, int scaleSize)
		{
			_map = map;
			_maxOffset = 20f * (float)scaleSize;
			_vecNormal = map.transform.rotation * Vector3.right;
			_vecNormal.Normalize();
		}

		public void SetMapInfo(MapInfoCollector collector)
		{
			_target = collector.Target;
			_mapSize = collector.MapSize;
			_maxDist = (float)Math.Round(Vector3.Distance(Vector3.zero, new Vector3((float)_mapSize / 2f, (float)_mapSize / 2f, 0f)), 2);
			_offset = (float)Math.Round(_maxOffset / _maxDist, 2);
			float num = ((float)_mapSize + 1f) / 2f;
			_central = new Vector3(num, num, 0f);
			SetMapPosition();
		}

		public void Update()
		{
			if (!(_maxDist <= 0f) && !(_nowDist >= _maxDist))
			{
				SetMapPosition();
			}
		}

		private void SetMapPosition()
		{
			ValidationUtil.ArgumentNotNull(_target, "MapScroller._target", "primary role is empty, check you have added the player spawner ");
			float num = _target.x;
			float num2 = _target.y;
			if (_vecRole.x != num || _vecRole.y != num2)
			{
				_vecRole.x = num - _central.x;
				_vecRole.y = num2 - _central.y;
				Vector3 b = Vector3.Project(_vecRole, _vecNormal);
				float num3 = (float)Math.Round(Vector3.Distance(Vector3.zero, b), 2);
				float num4 = Vector3.Dot(_vecNormal, _vecRole);
				float num5 = ((num4 != 0f) ? (-1f * num4 / Mathf.Abs(num4)) : 0f);
				_nowDist = num3;
				if (_nowDist >= _maxDist)
				{
					_nowDist = _maxDist;
				}
				float y = (float)Math.Round(num5 * num3 * _offset, 2);
				_map.transform.localPosition = new Vector3(0f, y, 0f);
			}
		}
	}
}
