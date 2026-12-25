using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Utility;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Core.Res
{
	public abstract class ResAgentBase : MonoBehaviour
	{
		private class ExceptionCenter
		{
			private Dictionary<ResAgentCmdBase, LimitCounter> Counters;

			internal List<ResAgentCmdBase> Handling;

			internal List<ResAgentCmdBase> Failure;

			internal Action UpdataProgress;

			public bool IsHandling => (Handling != null && Handling.Count > 0) ? true : false;

			public bool IsFailure => (Failure != null && Failure.Count > 0) ? true : false;

			~ExceptionCenter()
			{
				Handling = null;
				Failure = null;
				Counters = null;
				UpdataProgress = null;
			}

			public void AddExceptionCmd(ResAgentCmdBase cmd)
			{
				if (Failure == null)
				{
					Failure = new List<ResAgentCmdBase>(1);
				}
				if (Failure.Contains(cmd))
				{
					return;
				}
				if (Handling == null)
				{
					Handling = new List<ResAgentCmdBase>(1);
				}
				if (Counters == null)
				{
					Counters = new Dictionary<ResAgentCmdBase, LimitCounter>(1);
				}
				if (!Handling.Contains(cmd))
				{
					Handling.Add(cmd);
					Counters.Add(cmd, new LimitCounter(cmd.TryMaxLimit));
				}
				else
				{
					Counters[cmd].Accumulate();
				}
				if (Counters[cmd].IsOverLimit)
				{
					if (cmd.AcceptFailure)
					{
						ExceptionCmdSolve(cmd);
						UpdataProgress();
					}
					else
					{
						Failure.Add(cmd);
						Handling.Remove(cmd);
						Counters.Remove(cmd);
					}
				}
			}

			public void ExceptionCmdSolve(ResAgentCmdBase cmd)
			{
				if (Handling != null && Handling.Contains(cmd))
				{
					Handling.Remove(cmd);
					Counters.Remove(cmd);
				}
			}

			public void Clear()
			{
				if (Handling != null)
				{
					Handling.Clear();
				}
				if (Failure != null)
				{
					Failure.Clear();
				}
				if (Counters != null)
				{
					Counters.Clear();
				}
			}
		}

		private class LimitCounter
		{
			private int MaxLimit { get; set; }

			public int CurrCount { get; private set; }

			public bool IsOverLimit => (CurrCount >= MaxLimit) ? true : false;

			public LimitCounter(int maxlimit)
			{
				MaxLimit = maxlimit;
			}

			public void Accumulate()
			{
				if (!IsOverLimit)
				{
					CurrCount++;
				}
			}
		}

		private ResAgentPool _pool = new ResAgentPool();

		private List<string> _cmdDetect = new List<string>();

		private Queue<ResAgentCmdBase> _resAgentCmds = new Queue<ResAgentCmdBase>();

		private CoroutineAggregator _aggregator;

		private ExceptionCenter _exCenter = new ExceptionCenter();

		private Action _stoppedCallBack;

		private float _interval;

		private bool _pause;

		private bool _stop;

		private GameObject _resLibrary;

		private int _totals;

		private int _successCount;

		private float _progressScale;

		private float _mainProgress;

		protected GameObject Library
		{
			get
			{
				GetLibraryObj();
				return _resLibrary;
			}
		}

		protected abstract string LibraryName { get; }

		public bool IsAgentExecuting { get; private set; }

		public float Progress
		{
			get
			{
				return _mainProgress;
			}
			set
			{
				if (!(value < 0f) && !IsAgentExecuting)
				{
					_mainProgress = value;
					if (_mainProgress > 1f)
					{
						_mainProgress = 1f;
					}
				}
			}
		}

		public Action CallBack { get; set; }

		protected void GetLibraryObj()
		{
			if (_resLibrary == null)
			{
				_resLibrary = new GameObject(LibraryName);
				_resLibrary.transform.parent = base.gameObject.transform;
				_resLibrary.transform.position = new Vector3(-1000f, -1000f, -1000f);
			}
		}

		public void AddCommand(ResAgentCmdBase args)
		{
			if (IsAgentExecuting)
			{
				Log.Warn("ResAgent Is Executing!, {0} addCommand is invalid !", args);
			}
			else
			{
				AddAcquire(args);
			}
		}

		public virtual bool ExecuteAllCmd(float interval = 0f)
		{
			if (IsAgentExecuting)
			{
				Log.Warn("ResAgent is executing! The request is invalid !");
				return false;
			}
			if (_cmdDetect.Count == 0)
			{
				if (CallBack != null)
				{
					CallBack();
				}
				return true;
			}
			if (Progress == 1f)
			{
				Log.Warn("Progress is 100% , suggest reset progress to excute it!");
			}
			IsAgentExecuting = true;
			if (BR.GDeveLog)
			{
				Debug.Log("ResAgent IsAgentExecuting = true " + GlobalFunc.GetFullParentsRelationPath(base.transform), this);
			}
			_progressScale = 1f - Progress;
			_successCount = 0;
			_totals = _cmdDetect.Count;
			Timing.RunCoroutine(PreLoad(interval), GetInstanceID(), "ResAgentBase.ExecuteAllCmd");
			return true;
		}

		public void ResetProgress()
		{
			Progress = 0f;
		}

		public bool HasObject(IResSpec spec)
		{
			if (spec == null)
			{
				return false;
			}
			return _pool.Has(spec.GetUid());
		}

		public T GetClone<T>(IResSpec spec) where T : UnityEngine.Object
		{
			if (spec == null)
			{
				return (T)null;
			}
			string uid = spec.GetUid();
			UnityEngine.Object oRet = null;
			if (!_pool.Get(uid, out oRet))
			{
				Log.Error(" Object({0}) is not in cache ", uid);
				return (T)null;
			}
			UnityEngine.Object @object = UnityEngine.Object.Instantiate(oRet);
			GameObject oRet2 = null;
			if (typeof(T) == typeof(GameObject))
			{
				if (TryConvertToGameObject(@object, out oRet2))
				{
					return oRet2 as T;
				}
			}
			else if (typeof(T).IsSubclassOf(typeof(Component)) && TryConvertToGameObject(@object, out oRet2))
			{
				Component component = oRet2.GetComponent(typeof(T));
				if ((bool)component)
				{
					return component as T;
				}
			}
			return @object as T;
		}

		public T GetObject<T>(IResSpec spec) where T : UnityEngine.Object
		{
			if (spec == null)
			{
				return (T)null;
			}
			string uid = spec.GetUid();
			UnityEngine.Object oRet = null;
			if (!_pool.Get(uid, out oRet))
			{
				Log.Error(" Object({0}) is not in cache ", uid);
				return (T)null;
			}
			GameObject oRet2 = null;
			if (typeof(T) == typeof(GameObject))
			{
				if (TryConvertToGameObject(oRet, out oRet2))
				{
					return oRet2 as T;
				}
			}
			else if (typeof(T).IsSubclassOf(typeof(Component)) && TryConvertToGameObject(oRet, out oRet2))
			{
				Component component = oRet2.GetComponent(typeof(T));
				if ((bool)component)
				{
					return component as T;
				}
			}
			return oRet as T;
		}

		public void ReleaseRes(IResSpec spec)
		{
			if (spec != null)
			{
				string uid = spec.GetUid();
				_pool.Uncache(uid);
			}
		}

		public virtual void ReleaseAllRes()
		{
			_pool.UncacheAll();
			if ((bool)_resLibrary)
			{
				UnityEngine.Object.Destroy(_resLibrary);
			}
		}

		private void Awake()
		{
			_exCenter.UpdataProgress = AgentProgressUpdate;
			OnAwake();
		}

		private void OnDestroy()
		{
			OnAgentDestroy();
			ReleaseAllRes();
			_cmdDetect.Clear();
			_cmdDetect = null;
			if (_resAgentCmds != null)
			{
				_resAgentCmds.Clear();
			}
			Timing.KillCoroutines(GetInstanceID());
			if ((bool)_aggregator)
			{
				UnityEngine.Object.DestroyImmediate(_aggregator);
				_aggregator = null;
			}
			_exCenter = null;
			_stoppedCallBack = null;
			_resAgentCmds = null;
			_pool = null;
		}

		protected abstract void OnAwake();

		protected abstract void OnAgentDestroy();

		protected void AddAcquire(ResAgentCmdBase args)
		{
			string uid = args.Spec.GetUid();
			if (!_cmdDetect.Contains(uid) && !_pool.Has(uid))
			{
				_cmdDetect.Add(uid);
				_resAgentCmds.Enqueue(args);
			}
		}

		private IEnumerator<float> AcquireRes(ResAgentCmdBase args)
		{
			BR.gLogRuntime("AcquireRes " + args.Spec.GetType().Name + " " + args.Spec.SpecName);
			yield return Timing.WaitForOneFrame;
			using (ResOpBase op = args.Execute())
			{
				while (!op.IsDone)
				{
					yield return Timing.WaitForOneFrame;
				}
				if (op.ResObj != null)
				{
					args.Res = op.ResObj;
					_pool.Cache(args.Spec.GetUid(), args.Res);
					AddToLibrary(args.Res);
					AgentProgressUpdate();
					_exCenter.ExceptionCmdSolve(args);
					args.Success();
				}
				else
				{
					args.Exception = op.Error;
					_exCenter.AddExceptionCmd(args);
				}
			}
			BR.gLogRuntimeEnd("AcquireRes " + args.Spec.GetType().Name + " " + args.Spec.SpecName);
		}

		private IEnumerator<float> SetRunToFalse()
		{
			_pause = true;
			yield return Timing.WaitForOneFrame;
		}

		private IEnumerator<float> PreLoad(float interval)
		{
			if (!_aggregator)
			{
				_aggregator = CoroutineAggregator.Create("ResAgent [" + base.gameObject.name + "]:PreLoad");
			}
			int count = _resAgentCmds.Count;
			int amount = 1;
			int priority = 0;
			for (int i = 0; i < count; i++)
			{
				if (interval <= 0f)
				{
					if (amount > 5)
					{
						priority++;
						amount = 0;
					}
					_aggregator.AddCoroutine(AcquireRes(_resAgentCmds.Dequeue()), priority);
					amount++;
				}
				else
				{
					_aggregator.AddCoroutine(AcquireRes(_resAgentCmds.Dequeue()), i * 2);
					_aggregator.AddCoroutine(SetRunToFalse(), i * 2 + 1);
				}
			}
			_interval = interval;
			_pause = false;
			_stop = false;
			_stoppedCallBack = null;
			IEnumerator<float> enumerator = _aggregator.ExecuteAll();
			while (true)
			{
				if (_pause)
				{
					yield return Timing.WaitForSeconds(_interval);
					_pause = false;
				}
				if (!enumerator.MoveNext())
				{
					break;
				}
				yield return Timing.WaitForOneFrame;
			}
			_cmdDetect.Clear();
			_resAgentCmds.Clear();
			if ((bool)_aggregator)
			{
				UnityEngine.Object.DestroyImmediate(_aggregator);
			}
			_aggregator = CoroutineAggregator.Create("ResAgent [" + base.gameObject.name + "]:PreLoad");
			if (_exCenter.IsHandling)
			{
				ExceptionHandle(_interval);
			}
			else if (_exCenter.IsFailure)
			{
				yield return Timing.WaitForOneFrame;
				Uncomplete();
			}
			else
			{
				Complete();
				if (!_stop && CallBack != null)
				{
					CallBack();
				}
			}
			if (_stoppedCallBack != null)
			{
				_stoppedCallBack();
			}
		}

		private void ExceptionHandle(float interval)
		{
			if (_exCenter.Handling != null)
			{
				for (int i = 0; i < _exCenter.Handling.Count; i++)
				{
					AddAcquire(_exCenter.Handling[i]);
				}
				Timing.RunCoroutine(PreLoad(interval), GetInstanceID(), "ExceptionHandle");
			}
		}

		private void Complete()
		{
			ReleaseExecute();
			OnComplete();
		}

		private void Uncomplete()
		{
			List<ResAgentCmdBase> list = null;
			if (_exCenter.IsFailure)
			{
				list = new List<ResAgentCmdBase>(_exCenter.Failure);
			}
			ReleaseExecute();
			if (list != null)
			{
				OnUncomplete(list);
			}
		}

		protected abstract void OnComplete();

		protected abstract void OnUncomplete(List<ResAgentCmdBase> failureCmds);

		protected void StopExecution(Action stoppedCallBack)
		{
			_stop = true;
			_aggregator.StopAfterPriority();
			_exCenter.Clear();
			_stoppedCallBack = stoppedCallBack;
		}

		private void ReleaseExecute()
		{
			_exCenter.Clear();
			IsAgentExecuting = false;
			if (BR.GDeveLog)
			{
				Debug.Log("ResAgent IsAgentExecuting = false " + GlobalFunc.GetFullParentsRelationPath(base.transform), this);
			}
		}

		private void AddToLibrary(UnityEngine.Object obj)
		{
			GameObject oRet = null;
			if (TryConvertToGameObject(obj, out oRet))
			{
				oRet.transform.SetParent(Library.transform, worldPositionStays: false);
			}
		}

		private bool TryConvertToGameObject(UnityEngine.Object obj, out GameObject oRet)
		{
			oRet = null;
			if (obj is GameObject)
			{
				oRet = (GameObject)obj;
			}
			else
			{
				if (!(obj is Component))
				{
					return false;
				}
				oRet = ((Component)obj).gameObject;
			}
			return true;
		}

		private void AgentProgressUpdate()
		{
			_successCount++;
			_mainProgress += 1f / (float)_totals * _progressScale;
			if (_successCount == _totals)
			{
				_mainProgress = 1f;
			}
		}
	}
}
