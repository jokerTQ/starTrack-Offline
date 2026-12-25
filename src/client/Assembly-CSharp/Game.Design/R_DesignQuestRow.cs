using System;
using Defines;
using Game.Core.Design;
using Game.Player.Quest;

namespace Game.Design
{
	public struct R_DesignQuestRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__STEPDESCSONPENDING = 20;

		private const byte C_FIELD_LEN__STEPDESCSONCOMPLETE = 20;

		private const byte C_FIELD_LEN__STEPTRIGGERSONCHECK = 20;

		private const byte C_FIELD_LEN__STEPNOTIFYONCOMPLETE = 20;

		private QuestType _type;

		private bool _repeatable;

		private bool _expirable;

		private int _dateTimeZone;

		private BytesString _dateStart;

		private BytesString _dateEnd;

		private int _dateCycle;

		private int _name;

		private int _client;

		private int _recommendedLv;

		private int _avgOnIntro;

		private int _descOnQualify;

		private int _descOnPending;

		private int _descOnComplete;

		private int _descOnFail;

		private int _triggerOnBrowse;

		private int _triggerOnQualify;

		private int _triggerOnReward;

		private BytesString _notifyOnComplete;

		private int _notifyRemoveOnFinish;

		private int _stepCount;

		private int[] _stepDescsOnPending;

		private int[] _stepDescsOnComplete;

		private int[] _stepTriggersOnCheck;

		private int[] _stepNotifyOnComplete;

		private int _id;

		private string _txtName;

		private string _txtClient;

		private string _txtDescOnQualify;

		private string _txtDescOnPending;

		private string _txtDescOnComplete;

		private string _txtDescOnFail;

		private string[] _txtStepDescsOnPending;

		private string[] _txtStepDescsOnComplete;

		private int[] _notifiesOnComplete;

		public DateTime UtcDateStart;

		public DateTime UtcDateEnd;

		private bool _mbIsAvailable;

		public QuestType Type => _type;

		public bool Repeatable => _repeatable;

		public bool Expirable => _expirable;

		public int RecommendedLv => _recommendedLv;

		public int AvgOnIntro => _avgOnIntro;

		public int TriggerOnBrowse => _triggerOnBrowse;

		public int TriggerOnQualify => _triggerOnQualify;

		public int TriggerOnReward => _triggerOnReward;

		public int NotifyRemoveOnFinish => _notifyRemoveOnFinish;

		public int StepCount => _stepCount;

		public int Id => _id;

		public int Cycle => _dateCycle * 60;

		public string Name => _txtName;

		public string Client => _txtClient;

		public string DescOnQualify => _txtDescOnQualify;

		public string DescOnPending => _txtDescOnPending;

		public string DescOnComplete => _txtDescOnComplete;

		public string DescOnFail => _txtDescOnFail;

		public int[] NotifiesOnComplete => _notifiesOnComplete;

		public R_DesignQuestRow(byte[] aryBys, ref int iPos)
		{
			_type = (QuestType)DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_repeatable = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_expirable = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_dateTimeZone = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_dateStart = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_dateEnd = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_dateCycle = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_name = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_client = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_recommendedLv = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_avgOnIntro = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_descOnQualify = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_descOnPending = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_descOnComplete = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_descOnFail = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_triggerOnBrowse = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_triggerOnQualify = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_triggerOnReward = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_notifyOnComplete = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_notifyRemoveOnFinish = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_stepCount = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_stepDescsOnPending = new int[20];
			for (int i = 0; i < _stepDescsOnPending.Length; i++)
			{
				_stepDescsOnPending[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_stepDescsOnComplete = new int[20];
			for (int j = 0; j < _stepDescsOnComplete.Length; j++)
			{
				_stepDescsOnComplete[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_stepTriggersOnCheck = new int[20];
			for (int k = 0; k < _stepTriggersOnCheck.Length; k++)
			{
				_stepTriggersOnCheck[k] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_stepNotifyOnComplete = new int[20];
			for (int l = 0; l < _stepNotifyOnComplete.Length; l++)
			{
				_stepNotifyOnComplete[l] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_txtName = null;
			_txtClient = null;
			_txtDescOnQualify = null;
			_txtDescOnPending = null;
			_txtDescOnComplete = null;
			_txtDescOnFail = null;
			_txtStepDescsOnPending = null;
			_txtStepDescsOnComplete = null;
			_notifiesOnComplete = null;
			UtcDateStart = default(DateTime);
			UtcDateEnd = default(DateTime);
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			for (int i = 0; i < 20; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int j = 0; j < 20; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int k = 0; k < 20; k++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int l = 0; l < 20; l++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public bool HasAvgOnIntro()
		{
			return _avgOnIntro != 0;
		}

		public bool HasTriggerOnBrowse()
		{
			return _triggerOnBrowse != 0;
		}

		public bool HasTriggerOnQualify()
		{
			return _triggerOnQualify != 0;
		}

		public bool HasTriggerOnReward()
		{
			return _triggerOnReward != 0;
		}

		public string GetStepDescOnPending(int step)
		{
			return _txtStepDescsOnPending[step - 1];
		}

		public string GetStepDescOnComplete(int step)
		{
			return _txtStepDescsOnComplete[step - 1];
		}

		public int GetStepTriggerOnCheck(int step)
		{
			return _stepTriggersOnCheck[step - 1];
		}

		public int GetStepNotifyOnComplete(int step)
		{
			return _stepNotifyOnComplete[step - 1];
		}

		public void OnParsed()
		{
			if (Expirable)
			{
				UtcDateStart = QuestUtil.ToUtcDate(_dateStart.ToString(), _dateTimeZone);
				UtcDateEnd = QuestUtil.ToUtcDate(_dateEnd.ToString(), _dateTimeZone);
				if (UtcDateStart >= UtcDateEnd)
				{
					throw new Exception("Start date should not later than end date");
				}
			}
			_txtName = RTDesignUtil.TextForm.GetText(_name);
			_txtClient = RTDesignUtil.TextForm.GetText(_client);
			_txtDescOnQualify = RTDesignUtil.TextForm.GetText(_descOnQualify);
			_txtDescOnPending = RTDesignUtil.TextForm.GetText(_descOnPending);
			_txtDescOnComplete = RTDesignUtil.TextForm.GetText(_descOnComplete);
			_txtDescOnFail = RTDesignUtil.TextForm.GetText(_descOnFail);
			_txtStepDescsOnPending = GetStepDescs(_stepDescsOnPending);
			_txtStepDescsOnComplete = GetStepDescs(_stepDescsOnComplete);
			string[] array = (_notifyOnComplete.IsNullOrEmpty() ? new string[0] : _notifyOnComplete.ToString().Split(','));
			_notifiesOnComplete = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					_notifiesOnComplete[i] = int.Parse(array[i].Trim());
				}
			}
		}

		public void Dispose()
		{
			_txtName = null;
			_txtClient = null;
			_txtDescOnQualify = null;
			_txtDescOnPending = null;
			_txtDescOnComplete = null;
			_txtDescOnFail = null;
			_txtStepDescsOnPending = null;
			_txtStepDescsOnComplete = null;
			_notifiesOnComplete = null;
			_stepDescsOnPending = null;
			_stepDescsOnComplete = null;
			_stepTriggersOnCheck = null;
			_stepNotifyOnComplete = null;
		}

		private string[] GetStepDescs(params int[] stepDescs)
		{
			string[] array = new string[StepCount];
			for (int i = 0; i < StepCount; i++)
			{
				if (!RTDesignUtil.TextForm.HasRow(stepDescs[i]))
				{
					array[i] = string.Empty;
				}
				else
				{
					array[i] = RTDesignUtil.TextForm.GetRow(stepDescs[i]).Text;
				}
			}
			return array;
		}
	}
}
