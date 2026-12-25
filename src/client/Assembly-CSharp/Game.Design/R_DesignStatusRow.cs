using Game.Core.Design;
using Game.Player.Status;

namespace Game.Design
{
	public struct R_DesignStatusRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__CASEPARAMS = 6;

		private int _name;

		private int _context;

		private int _iconId;

		private int _iconIdOnCap;

		private int _fx;

		private int _fxOnFloatingText;

		private int _excludingGroupId;

		private StatusCase _case;

		private int[] _caseParams;

		private int _event;

		private int _eventCounterCap;

		private bool _eventCounterVisible;

		private int _id;

		private string _txtName;

		private StatusContextFlag _contextFlags;

		private StatusIcon _icon;

		private StatusIcon _iconOnCap;

		private StatusGroup _excludingGroup;

		private bool _mbIsAvailable;

		public int Fx => _fx;

		public int FxOnFloatingText => _fxOnFloatingText;

		public StatusCase Case => _case;

		public int EventCounterCap => _eventCounterCap;

		public bool EventCounterVisible => _eventCounterVisible;

		public int Id => _id;

		public string Name => _txtName;

		public StatusContextFlag ContextFlags => _contextFlags;

		public StatusIcon Icon => _icon;

		public StatusIcon IconOnCap => _iconOnCap;

		public StatusGroup ExcludingGroup => _excludingGroup;

		public R_DesignStatusRow(byte[] aryBys, ref int iPos)
		{
			_name = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_context = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_iconId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_iconIdOnCap = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_fx = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_fxOnFloatingText = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_excludingGroupId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_case = (StatusCase)DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_caseParams = new int[6];
			for (int i = 0; i < _caseParams.Length; i++)
			{
				_caseParams[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_event = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_eventCounterCap = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_eventCounterVisible = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_txtName = null;
			_contextFlags = StatusContextFlag.Any;
			_icon = null;
			_iconOnCap = null;
			_excludingGroup = null;
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			for (int i = 0; i < 6; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public bool HasIcon()
		{
			return _iconId > 0;
		}

		public bool HasIconOnCap()
		{
			return _iconIdOnCap > 0;
		}

		public bool HasFx()
		{
			return _fx > 0;
		}

		public bool HasFxOnFloatingText()
		{
			return _fxOnFloatingText > 0;
		}

		public bool HasExcludingGroup()
		{
			return _excludingGroup != null;
		}

		public bool HasEvent()
		{
			return _event != 0;
		}

		public int GetCaseParamsCount()
		{
			return _caseParams.Length;
		}

		public int GetCaseParam(int i)
		{
			return _caseParams[i];
		}

		public void OnParsed()
		{
			_txtName = RTDesignUtil.TextForm.GetText(_name);
			_contextFlags = RTDesignUtil.StatusContextForm.GetRow(_context).ContextFlags;
			_icon = ((!HasIcon()) ? null : new StatusIcon(_iconId));
			_iconOnCap = ((!HasIcon()) ? null : new StatusIcon(_iconIdOnCap));
			_excludingGroup = ((!RTDesignUtil.StatusGroupForm.HasGroup(_excludingGroupId)) ? null : RTDesignUtil.StatusGroupForm.GetGroup(_excludingGroupId));
		}

		public void Dispose()
		{
			_caseParams = null;
			_txtName = null;
			if (_icon != null)
			{
				_icon.Dispose();
			}
			_icon = null;
			if (_iconOnCap != null)
			{
				_iconOnCap.Dispose();
			}
			_iconOnCap = null;
			_excludingGroup = null;
		}
	}
}
