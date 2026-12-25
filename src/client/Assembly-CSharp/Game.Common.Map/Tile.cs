using UnityEngine;

namespace Game.Common.Map
{
	public abstract class Tile : MonoBehaviour
	{
		[SerializeField]
		private TileData _tileData;

		public TileData Data
		{
			get
			{
				return _tileData;
			}
			protected set
			{
				_tileData = value;
				base.name = _tileData.ID;
			}
		}
	}
}
