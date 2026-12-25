using System;
using System.Collections;
using System.Collections.Generic;
using Game.Core.Common;

namespace Game.Core.Async
{
	public interface IAsyncOpYieldable : IEnumerator, IDisposable, IEnumerator<float>
	{
		bool IsDone { get; }

		ExceptionBase Error { get; }
	}
}
