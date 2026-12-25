using UnityEngine;

namespace Game.Common.Cursor
{
	public class CursorHash<T>
	{
		[SerializeField]
		private T _key;

		[SerializeField]
		private GameObject _gameObject;

		private CursorConf _conf;

		public T EnKey => _key;

		public CursorConf Conf
		{
			get
			{
				if (_conf == null)
				{
					_conf = _gameObject.GetComponent<CursorConf>();
				}
				return _conf;
			}
		}

		public GameObject GameObject => _gameObject;
	}
}
