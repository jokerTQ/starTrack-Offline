using Game.Core.Common;
using UnityEngine;

namespace Game.Core.Player
{
	public abstract class PlayerBase<T> : SingletonBase<T> where T : MonoBehaviour
	{
	}
}
