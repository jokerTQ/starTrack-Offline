using UnityEngine;

namespace Game.Common.StatusFx
{
	public class CharStatusFxConf : MonoBehaviour
	{
		[SerializeField]
		private BodyType _body = BodyType.Medium;

		public BodyType BodyType => _body;
	}
}
