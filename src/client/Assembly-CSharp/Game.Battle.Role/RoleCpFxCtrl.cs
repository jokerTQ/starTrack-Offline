using Game.Battle.Role.Doll;
using Game.Common.StatusFx;
using UnityEngine;

namespace Game.Battle.Role
{
	public class RoleCpFxCtrl : MonoBehaviour
	{
		private BattleRoleProperty _property;

		private BattleDoll _doll;

		private float _lastCp;

		private float CP => _property.Cp;

		private bool IsModify => _lastCp != CP;

		private bool NeedDisPlay
		{
			get
			{
				if (_lastCp < 100f && CP >= 100f)
				{
					return true;
				}
				if (_lastCp < 200f && CP >= 200f)
				{
					return true;
				}
				return false;
			}
		}

		public void Init(BattleRoleProperty property)
		{
			_property = property;
			_doll = GetComponent<BattleDoll>();
			_lastCp = CP;
		}

		public void Play()
		{
			if ((bool)_doll && _property != null && _property.GameTeam != EnTeam.Enemy && IsModify)
			{
				if (NeedDisPlay)
				{
					_doll.AddStatusFx(StatusFxUtil.StatusFxConf.GetStatusFx(7));
				}
				_lastCp = CP;
			}
		}
	}
}
