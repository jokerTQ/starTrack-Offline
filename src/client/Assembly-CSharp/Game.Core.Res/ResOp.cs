using System;
using UnityEngine;

namespace Game.Core.Res
{
	public class ResOp<T> : ResOpBase where T : UnityEngine.Object
	{
		private ResCbAcquire<T> _cb;

		private object[] _cbArgs;

		public new T ResObj => base.ResObj as T;

		public override Type ResInstanceType => typeof(T);

		public ResOp(ulong id, float timeout)
			: base(id, timeout)
		{
			_cb = null;
			_cbArgs = null;
		}

		protected override void OnInit(params object[] args)
		{
			IResSpec resSpec = (IResSpec)args[0];
			ResAcquireOptions resAcquireOptions = (ResAcquireOptions)(int)args[1];
			ResCbAcquire<T> cb = args[2] as ResCbAcquire<T>;
			object[] cbArgs = args[3] as object[];
			base.ResSpec = resSpec;
			base.ResAcquireOptions = resAcquireOptions;
			_cb = cb;
			_cbArgs = cbArgs;
		}

		protected override void OnDone()
		{
			if (_cb != null)
			{
				_cb(ResObj, Error, _cbArgs);
			}
		}
	}
}
