using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Game.Core.Util;
using Game.Design;
using Game.Player.Status.Case;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using TitanUtil;

namespace Game.Player.Status
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class Status : IDisposable
	{
		[JsonProperty("id")]
		private int _id;

		[JsonProperty("case_params")]
		private List<int> _caseParams = new List<int>();

		[JsonProperty("tick_counter")]
		private int _tickCounter = -1;

		[JsonProperty("event_counter")]
		private int _eventCounter = -1;

		private R_DesignStatusRow Row => RTDesignUtil.StatusForm.GetRow(Id);

		public int Id => _id;

		public bool Alive => CheckTickCounter() && CheckEventCounter();

		public string Name => Row.Name;

		public StatusContextFlag ContextFlags => Row.ContextFlags;

		public int Fx => Row.Fx;

		public int FxOnFloatingText => Row.FxOnFloatingText;

		public StatusCase Case => Row.Case;

		public bool EventCounterVisible => Row.EventCounterVisible;

		public int EventCounterCap => Row.EventCounterCap;

		public StatusIcon Icon => CaseHandler.Icon;

		public StatusCaseHandlerBase CaseHandler { get; private set; }

		public int TickCounterCap => CaseHandler.TickCounterCap;

		public int TickCounter
		{
			get
			{
				return _tickCounter;
			}
			set
			{
				_tickCounter = value;
			}
		}

		public int TickCountdown
		{
			get
			{
				if (TickCounterCap == 0 || TickCounterCap == -1)
				{
					return 0;
				}
				return TickCounterCap - TickCounter;
			}
		}

		public int EventCounter
		{
			get
			{
				return _eventCounter;
			}
			set
			{
				_eventCounter = value;
			}
		}

		public int EventCountdown
		{
			get
			{
				if (EventCounterCap == 0 || EventCounterCap == -1)
				{
					return 0;
				}
				return EventCounterCap - EventCounter;
			}
		}

		public Status(int id, params int[] caseParamsToOverride)
		{
			_id = id;
			_caseParams = new List<int>();
			for (int i = 0; i < _caseParams.Count; i++)
			{
				_caseParams[i] = ((i >= caseParamsToOverride.Length) ? Row.GetCaseParam(i) : caseParamsToOverride[i]);
			}
			CaseHandler = StatusCaseHandlerFactory.Create(this);
		}

		public void Dispose()
		{
			if (_caseParams != null && _caseParams.Count > 0)
			{
				_caseParams.Clear();
			}
			_caseParams = null;
		}

		public bool HasFx()
		{
			return Row.HasFx();
		}

		public bool HasFxOnFloatingText()
		{
			return Row.HasFxOnFloatingText();
		}

		public bool HasEvent()
		{
			return Row.HasEvent();
		}

		public bool HasContextFlag(StatusContextFlag flag)
		{
			return BitwiseFlagHelper.HasFlag((int)ContextFlags, (int)flag);
		}

		public bool HasIcon()
		{
			return CaseHandler.HasIcon();
		}

		public int GetCaseParamsCount()
		{
			return _caseParams.Count;
		}

		public int GetCaseParam(int i)
		{
			return CaseHandler.GetCaseParam(i, _caseParams[i]);
		}

		private bool CheckTickCounter()
		{
			if (TickCounterCap == 0)
			{
				return true;
			}
			if (TickCounterCap == -1)
			{
				return false;
			}
			return TickCounter < TickCounterCap;
		}

		private bool CheckEventCounter()
		{
			if (!HasEvent())
			{
				return true;
			}
			if (EventCounterCap == 0)
			{
				return true;
			}
			if (EventCounterCap == -1)
			{
				return false;
			}
			return EventCounter < EventCounterCap;
		}

		[OnError]
		private void OnJsonError(StreamingContext context, ErrorContext errorContext)
		{
			Log.Error("{0}", errorContext.Error.ToString());
		}
	}
}
