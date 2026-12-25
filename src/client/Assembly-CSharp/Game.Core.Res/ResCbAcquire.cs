using Game.Core.Common;
using UnityEngine;

namespace Game.Core.Res
{
	public delegate void ResCbAcquire<T>(T resObj, ExceptionBase resException, params object[] args) where T : Object;
}
