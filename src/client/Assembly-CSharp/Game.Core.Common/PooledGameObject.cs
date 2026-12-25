using UnityEngine;

namespace Game.Core.Common
{
	public class PooledGameObject : MonoBehaviour
	{
		public int ID { get; private set; }

		private GameObjectPool Pool { get; set; }

		public void Initialize(GameObjectPool pool)
		{
			if (Pool == null && pool != null)
			{
				Pool = pool;
				ID = Pool.GetHashCode();
			}
		}

		public void Recycle()
		{
			if (Pool != null)
			{
				Pool.Recycle(this);
			}
		}
	}
}
