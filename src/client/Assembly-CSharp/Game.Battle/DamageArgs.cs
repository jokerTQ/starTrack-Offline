using System.Collections.Generic;
using Game.Battle.Role;
using Game.Common;
using Game.Player.Battle;
using Game.Player.Status;

namespace Game.Battle
{
	public class DamageArgs
	{
		private AttackeeInfo _info;

		public BattleUnit Defender { get; private set; }

		public AttackeeInfo Info => _info;

		public bool IsDamage { get; set; }

		public bool HasHP => _info.shoHpDiff;

		public int HP { get; set; }

		public bool HasEP => _info.shoEpDiff;

		public int EP { get; set; }

		public bool HasCP => _info.shoCpDiff;

		public int CP { get; set; }

		public bool IsHit => _info.isHit;

		public bool IsAffectedDelay => _info.isDelay;

		public bool IsCritical => _info.isCritical;

		public bool IsWeakPoint => _info.isOvercoming;

		public bool IsCancelSpell => _info.cancelSpell;

		public bool IsCounter => _info.isCounterattack;

		public bool IsGuard => _info.isGuard;

		public bool IsResistant => _info.isResistant;

		public Point KnockbackPoint => _info.newPosition;

		public bool IsResurrect
		{
			get
			{
				for (int i = 0; i < status.Count; i++)
				{
					if (Defender.IsDeath && status[i].Add && status[i].status.Case == StatusCase.Resurrect)
					{
						return true;
					}
				}
				return false;
			}
		}

		public bool IsWatch => _info.showMobInfo;

		public List<StatusData> status => _info.status;

		public DamageArgs(BattleUnit unit, AttackeeInfo info)
		{
			Defender = unit;
			HP = info.diffHp;
			EP = info.diffEp;
			CP = info.diffCp;
			_info = info;
		}
	}
}
