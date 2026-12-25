using System;
using System.Collections.Generic;
using MovementEffects;
using UnityEngine;

namespace Game.Scene.Init.Initiator
{
	public abstract class InitiatorBase : MonoBehaviour
	{
		public enum E_InitErrLv
		{
			PASS,
			RETRY,
			HALT
		}

		public abstract E_InitErrLv ErrorLevel { get; }

		public Exception Error { get; protected set; }

		public InitiatorBase()
		{
			Error = null;
		}

		public IEnumerator<float> Execute()
		{
			IEnumerator<float> enumerator = OnExecute();
			while (true)
			{
				bool more = false;
				try
				{
					more = enumerator.MoveNext();
				}
				catch (Exception ex)
				{
					Exception e = ex;
					Error = e;
				}
				if (more && Error == null)
				{
					yield return Timing.WaitForOneFrame;
					continue;
				}
				break;
			}
		}

		protected abstract IEnumerator<float> OnExecute();
	}
}
