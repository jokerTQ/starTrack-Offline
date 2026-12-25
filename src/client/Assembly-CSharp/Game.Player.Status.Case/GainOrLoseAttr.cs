using Game.Player.Common;
using Game.Player.Role;
using UnityEngine;

namespace Game.Player.Status.Case
{
	public abstract class GainOrLoseAttr : Basic
	{
		private bool _addition;

		public RoleAttribute Id { get; private set; }

		public ValueType ValueType => (ValueType)status.GetCaseParam(0);

		public int Value
		{
			get
			{
				int caseParam = status.GetCaseParam(1);
				return (!_addition) ? (-caseParam) : caseParam;
			}
		}

		public bool CapReached => StatusUtil.IsAttrCapReached(Id, ValueType, Mathf.Abs(Value));

		public override StatusIcon Icon
		{
			get
			{
				if (CapReached)
				{
					return base.Row.IconOnCap;
				}
				return base.Row.Icon;
			}
		}

		public override int TickCounterCap => -1;

		public GainOrLoseAttr(Status status, RoleAttribute id, bool addition)
			: base(status)
		{
			Id = id;
			_addition = addition;
		}

		public override bool HasIcon()
		{
			if (CapReached)
			{
				return base.Row.HasIconOnCap();
			}
			return base.Row.HasIcon();
		}

		public override int GetCaseParam(int i, int v)
		{
			if (i == 1)
			{
				return StatusUtil.CapAttr(Id, ValueType, v);
			}
			return v;
		}
	}
}
