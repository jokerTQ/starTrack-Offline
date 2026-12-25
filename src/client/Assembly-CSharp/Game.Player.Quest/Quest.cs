using System.Runtime.Serialization;
using Game.Core.Common.Json;
using Game.Design;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using TitanUtil;

namespace Game.Player.Quest
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class Quest
	{
		[JsonProperty("id")]
		private int _id;

		[JsonProperty("status")]
		private QuestStatus _status;

		[JsonProperty("completed_step")]
		private int _completedStep;

		[JsonProperty("pending_step")]
		private int _pendingStep;

		[JsonProperty("pending_step_data")]
		[JsonConverter(typeof(LuaTableConverter))]
		private QuestPendingStepData _pendingStepData;

		private static R_DesignQuestRow _mrTmpRow;

		private R_DesignQuestRow Row
		{
			get
			{
				if (_id <= 0)
				{
					return default(R_DesignQuestRow);
				}
				if (_id == _mrTmpRow.Id)
				{
					return _mrTmpRow;
				}
				if (RTDesignUtil.QuestForm == null)
				{
					return default(R_DesignQuestRow);
				}
				_mrTmpRow = RTDesignUtil.QuestForm.GetRow(_id);
				return _mrTmpRow;
			}
		}

		public int Id => _id;

		public QuestStatus Status
		{
			get
			{
				return _status;
			}
			set
			{
				_status = value;
			}
		}

		public QuestType Type => Row.Type;

		public string Name => Row.Name;

		public string Client => Row.Client;

		public int RecommendedLv => Row.RecommendedLv;

		public string Desc
		{
			get
			{
				switch (Status)
				{
				case QuestStatus.Pending:
					return Row.DescOnPending;
				case QuestStatus.Completed:
					return Row.DescOnComplete;
				case QuestStatus.Failed:
					return Row.DescOnFail;
				default:
					return string.Empty;
				}
			}
		}

		public int StepCount => Row.StepCount;

		public bool QuestFinished => CompletedStep >= StepCount && Status == QuestStatus.Completed;

		public bool AllStepsCompleted
		{
			get
			{
				switch (Status)
				{
				case QuestStatus.Completed:
					return true;
				case QuestStatus.Pending:
					return !HasPendingStep() && CompletedStep >= StepCount;
				default:
					return false;
				}
			}
		}

		public int CompletedStep
		{
			get
			{
				switch (Status)
				{
				case QuestStatus.Pending:
					return _completedStep;
				case QuestStatus.Completed:
					return StepCount;
				default:
					return 0;
				}
			}
			set
			{
				_completedStep = value;
			}
		}

		public int PendingStep
		{
			get
			{
				QuestStatus status = Status;
				if (status == QuestStatus.Pending)
				{
					return _pendingStep;
				}
				return 0;
			}
			set
			{
				_pendingStep = value;
			}
		}

		public QuestPendingStepData PendingStepData
		{
			get
			{
				QuestStatus status = Status;
				if (status == QuestStatus.Pending)
				{
					return (_pendingStepData == null) ? new QuestNullPendingStepData() : _pendingStepData;
				}
				return QuestNullPendingStepData.Default;
			}
			set
			{
				if (_pendingStepData != null && _pendingStepData != value)
				{
					_pendingStepData.Dispose();
					_pendingStepData = null;
				}
				_pendingStepData = value;
			}
		}

		public Quest(int id)
		{
			_id = id;
			_status = QuestStatus.None;
			_completedStep = 0;
			_pendingStep = 0;
			_pendingStepData = null;
		}

		~Quest()
		{
			_pendingStepData = null;
		}

		public bool HasPendingStep()
		{
			return PendingStep > 0;
		}

		public string GetStepDesc(int step)
		{
			if (HasPendingStep() && step == PendingStep)
			{
				return Row.GetStepDescOnPending(step);
			}
			if (step <= CompletedStep)
			{
				return Row.GetStepDescOnComplete(step);
			}
			return string.Empty;
		}

		[OnError]
		private void OnJsonError(StreamingContext context, ErrorContext errorContext)
		{
			Log.Error("{0}", errorContext.Error.ToString());
		}
	}
}
