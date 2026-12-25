using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignMobGroupRow : IDesignRTRow
	{
		private BytesString _skin;

		private int _actionId;

		private int _cameraIn;

		private bool _closeAiMode;

		private bool _notShowVictory;

		private bool _notShowLoading;

		private int _mobClass;

		private int _combatState;

		private int _deployment;

		private int _bodySize;

		private int _plusCpPlayer;

		private int _plusCpEnemy;

		private int _nextMobGroup;

		private int _nextProbability;

		private bool _showRemainedBattle;

		private int _id;

		private bool _mbIsAvailable;

		public string Skin => _skin.ToString();

		public int ActionId => _actionId;

		public int CameraIn => _cameraIn;

		public bool CloseAiMode => _closeAiMode;

		public bool NotShowVictory => _notShowVictory;

		public bool NotShowLoading => _notShowLoading;

		public int MobClass => _mobClass;

		public int CombatState => _combatState;

		public int Deployment => _deployment;

		public int BodySize => _bodySize;

		public int PlusCpPlayer => _plusCpPlayer;

		public int PlusCpEnemy => _plusCpEnemy;

		public int NextMobGroup => _nextMobGroup;

		public int NextProbability => _nextProbability;

		public bool ShowRemainedBattle => _showRemainedBattle;

		public int Id => _id;

		public R_DesignMobGroupRow(byte[] aryBys, ref int iPos)
		{
			_skin = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_actionId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cameraIn = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_closeAiMode = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_notShowVictory = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_notShowLoading = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_mobClass = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_combatState = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_deployment = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_bodySize = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_plusCpPlayer = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_plusCpEnemy = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_nextMobGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_nextProbability = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_showRemainedBattle = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
		}

		public void Dispose()
		{
		}

		public int GetDeploymentCheckValue()
		{
			if (_deployment == 0)
			{
				if (_combatState == 3)
				{
					return 1;
				}
				if (_combatState == 0)
				{
					return -1;
				}
				return 0;
			}
			return _deployment;
		}
	}
}
