using Game.Battle.Skill;
using Game.Common;
using Game.Common.Map;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Map
{
	public class MapTile : Tile, IArea
	{
		[SerializeField]
		private Material _mBeAttack;

		[SerializeField]
		private Material _mBeMove;

		[SerializeField]
		private Material _mBeNormal_Hide;

		[SerializeField]
		private Material _mBeNormal_Show;

		[SerializeField]
		private Material _mBeSelect;

		private Material _lastColor;

		private Renderer _renderer;

		private bool _isMoveable;

		public Transform AreaTransform => base.transform;

		public Point AreaPoint => Data.Point;

		public new MapData Data
		{
			get
			{
				return (MapData)base.Data;
			}
			set
			{
				if (base.Data == null)
				{
					base.Data = value;
				}
			}
		}

		public bool IsMoveable => _isMoveable;

		public void Show()
		{
			_renderer.enabled = true;
			_renderer.material = _mBeNormal_Show;
		}

		public void Hide()
		{
			_renderer.enabled = false;
			_renderer.material = _mBeNormal_Hide;
			_isMoveable = false;
		}

		public void BeSelect()
		{
		}

		public void CancelSelect()
		{
			_renderer.enabled = true;
			_renderer.material = _lastColor;
		}

		public void BeMove()
		{
			_renderer.enabled = true;
			_renderer.material = _mBeMove;
			_lastColor = _mBeMove;
			_isMoveable = true;
		}

		public void BeNormal()
		{
			_renderer.enabled = true;
			_renderer.material = _mBeNormal_Show;
			_lastColor = _mBeNormal_Show;
		}

		public void BeAttack()
		{
			_renderer.enabled = true;
			_renderer.material = _mBeAttack;
			_lastColor = _mBeAttack;
		}

		private void Awake()
		{
			_renderer = base.renderer;
			BeNormal();
			if (base.gameObject.layer != 12)
			{
				Log.Error("The MapTile layer : " + LayerMask.LayerToName(base.gameObject.layer) + " Is Not the right layer");
			}
		}
	}
}
