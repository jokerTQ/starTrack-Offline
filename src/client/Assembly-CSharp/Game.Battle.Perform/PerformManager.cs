using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Battle;
using MovementEffects;
using UnityEngine;

namespace Game.Battle.Perform
{
	public class PerformManager : MonoBehaviour
	{
		public int NeedQuickCount = 2;

		private bool _isNeedForcedEnd;

		private CoroutineHandle _performCorHandler;

		public bool IsPerforming { get; private set; }

		public bool IsNeedForcedEnd
		{
			get
			{
				return _isNeedForcedEnd;
			}
			set
			{
				_isNeedForcedEnd = value;
			}
		}

		public bool IsAddCmdFinish { get; set; }

		public Action OnPerformEnd { get; set; }

		private CoroutineAggregator Aggregator { get; set; }

		private int CmdCount { get; set; }

		public void AddCommand(PerformCmdBase cmd)
		{
			if (IsPerforming)
			{
				Timing.KillCoroutines(_performCorHandler);
				Reset();
			}
			if (!IsNeedForcedEnd)
			{
				Aggregator.AddCoroutine(PerformCmd(cmd), CmdCount);
			}
			else
			{
				Aggregator.AddCoroutine(PerformQuickCmd(cmd), CmdCount);
			}
			CmdCount++;
		}

		public void ExecuteAllCmd()
		{
			IsPerforming = true;
			_performCorHandler = Timing.RunCoroutine(PerformAll());
		}

		private void Awake()
		{
			Reset();
		}

		private void OnDestroy()
		{
			if ((bool)Aggregator)
			{
				UnityEngine.Object.DestroyImmediate(Aggregator);
			}
			Aggregator = null;
		}

		private IEnumerator<float> PerformCmd(PerformCmdBase cmd)
		{
			cmd.Execute();
			while (!cmd.IsEnd && !IsNeedForcedEnd)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (IsNeedForcedEnd)
			{
				cmd.ExecuteResult();
				IsNeedForcedEnd = false;
				JointBatFlag.IsReceivedRpc = false;
			}
		}

		private IEnumerator<float> PerformQuickCmd(PerformCmdBase cmd)
		{
			cmd.IsNeedQuick = true;
			cmd.Execute();
			while (!cmd.IsEnd && !IsNeedForcedEnd)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (IsNeedForcedEnd)
			{
				cmd.ExecuteResult();
				IsNeedForcedEnd = false;
				JointBatFlag.IsReceivedRpc = false;
			}
		}

		private IEnumerator<float> PerformAll()
		{
			IEnumerator<float> enumerator = Aggregator.ExecuteAll();
			while (enumerator.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			PerformEnd();
		}

		private void PerformEnd()
		{
			Reset();
			if (OnPerformEnd != null)
			{
				OnPerformEnd();
			}
		}

		private void Reset()
		{
			IsPerforming = false;
			IsAddCmdFinish = false;
			if ((bool)Aggregator)
			{
				UnityEngine.Object.DestroyImmediate(Aggregator);
			}
			Aggregator = CoroutineAggregator.Create("PerformManager");
			CmdCount = 0;
		}
	}
}
