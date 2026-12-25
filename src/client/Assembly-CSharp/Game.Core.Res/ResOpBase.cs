using System;
using Game.Core.Async;
using Game.Core.Common;
using UnityEngine;

namespace Game.Core.Res
{
	public abstract class ResOpBase : AsyncOpBase
	{
		private UnityEngine.Object _resObj;

		private ExceptionBase _resException;

		public IResSpec ResSpec { get; protected set; }

		public ResAcquireOptions ResAcquireOptions { get; protected set; }

		public bool IsFromWWW { get; set; }

		public UnityEngine.Object ResObj => _resObj;

		public virtual Type ResInstanceType => typeof(UnityEngine.Object);

		public override ExceptionBase Error => (_resException == null) ? base.InternalError : _resException;

		public ResOpBase(ulong id, float timeout)
			: base(id, timeout)
		{
			ResSpec = null;
			ResAcquireOptions = ResAcquireOptions.None;
			_resObj = null;
			_resException = null;
		}

		public override void Dispose()
		{
			ResSpec = null;
			_resObj = null;
			_resException = null;
			base.Dispose();
		}

		~ResOpBase()
		{
			Dispose();
		}

		public void Done(UnityEngine.Object resObj, ExceptionBase resException)
		{
			_resObj = resObj;
			_resException = resException;
			Done();
		}

		public override string ToString()
		{
			string arg = ((ResSpec == null) ? string.Empty : ResSpec.GetUid());
			return $"[{GetType()}, {arg}]";
		}
	}
}
