using UnityEngine;

namespace Game.Res.Character
{
	public sealed class CharPartConf : MonoBehaviour
	{
		[SerializeField]
		private CharPartType _partType;

		public CharPartType PartType => _partType;
	}
}
