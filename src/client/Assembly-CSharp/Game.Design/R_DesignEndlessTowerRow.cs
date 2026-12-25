using System.Collections.Generic;
using System.Reflection;
using Defines;
using Game.Core.Design;
using Game.Gui.Component.RewardReport;
using Game.Player.Trigger.Action;

namespace Game.Design
{
	public struct R_DesignEndlessTowerRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__RTYPES = 3;

		private const byte C_FIELD_LEN__RIDS = 3;

		private const byte C_FIELD_LEN__RAMOUNTS = 3;

		private const byte C_FIELD_LEN__STAGEACHVS = 3;

		private const int _MAX_GIFT_NUMBER = 3;

		private const int _MAX_STAGE_ACHV_NUMBER = 3;

		private int _group;

		private int _quest;

		private int _sort;

		private int _nameId;

		private int _describeId;

		private int _bannerId;

		private int _attr;

		private BytesString _battleScore;

		private int _costKey;

		private int _trigger;

		private int _treasureFacade;

		private int _treasureFacadeOpen;

		private int _stageBg;

		private BytesString _rExp;

		private int _rRewardTextId;

		private int[] _rTypes;

		private int[] _rIds;

		private int[] _rAmounts;

		private int[] _stageAchvs;

		private int _unlockAchvSum;

		private int _unlockDescribeId;

		private int _wipeOutGift;

		private int _id;

		private List<RRewardReport> _prizeInfos;

		private int _firstReward;

		public int Index;

		private bool _mbIsAvailable;

		public int Group => _group;

		public int Quest => _quest;

		public int Sort => _sort;

		public int NameId => _nameId;

		public int DescribeId => _describeId;

		public int BannerId => _bannerId;

		public int Attr => _attr;

		public string BattleScore => _battleScore.ToString();

		public int CostKey => _costKey;

		public int Trigger => _trigger;

		public int TreasureFacade => _treasureFacade;

		public int TreasureFacadeOpen => _treasureFacadeOpen;

		public int StageBg => _stageBg;

		public int[] StageAchvs => _stageAchvs;

		public int UnlockAchvSum => _unlockAchvSum;

		public int UnlockDescribeId => _unlockDescribeId;

		public int WipeOutGift => _wipeOutGift;

		public int Id => _id;

		public List<RRewardReport> PrizeInfos => _prizeInfos;

		public int RewardTextId => _rRewardTextId;

		public int FirstReward => _firstReward;

		public R_DesignEndlessTowerRow(byte[] aryBys, ref int iPos)
		{
			_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_quest = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_sort = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_nameId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_describeId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_bannerId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_attr = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_battleScore = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_costKey = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_trigger = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_treasureFacade = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_treasureFacadeOpen = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_stageBg = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_rExp = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_rRewardTextId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_rTypes = new int[3];
			for (int i = 0; i < _rTypes.Length; i++)
			{
				_rTypes[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_rIds = new int[3];
			for (int j = 0; j < _rIds.Length; j++)
			{
				_rIds[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_rAmounts = new int[3];
			for (int k = 0; k < _rAmounts.Length; k++)
			{
				_rAmounts[k] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_stageAchvs = new int[3];
			for (int l = 0; l < _stageAchvs.Length; l++)
			{
				_stageAchvs[l] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_unlockAchvSum = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_unlockDescribeId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_wipeOutGift = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_prizeInfos = null;
			_firstReward = 0;
			Index = 0;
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
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			for (int i = 0; i < 3; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int j = 0; j < 3; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int k = 0; k < 3; k++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int l = 0; l < 3; l++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public bool Equals(R_DesignEndlessTowerRow rTar)
		{
			FieldInfo[] fields = typeof(R_DesignEndlessTowerRow).GetFields();
			if (fields == null || fields.Length <= 0)
			{
				return true;
			}
			for (int i = 0; i < fields.Length; i++)
			{
				if (fields[i].GetValue(this) != fields[i].GetValue(rTar))
				{
					return false;
				}
			}
			return true;
		}

		public override string ToString()
		{
			return $"[DesignEndlessTowerRow: Id={Id}, Sort={Sort}, Quest={Quest}";
		}

		public void OnParsed()
		{
			if ((_treasureFacade == 0 && _treasureFacadeOpen != 0) || (_treasureFacade != 0 && _treasureFacadeOpen == 0))
			{
				throw new DesignException(2, Id, $"treasure facade should be a pair:{_treasureFacade}<->{_treasureFacadeOpen}");
			}
			if (_rTypes.Length != _rIds.Length || _rTypes.Length != _rAmounts.Length || _rIds.Length != _rAmounts.Length)
			{
				throw new DesignException(2, Id, $"prize info length should equal:{_rTypes.Length}, {_rIds.Length}, {_rAmounts.Length}");
			}
			_prizeInfos = new List<RRewardReport>();
			int result = 0;
			if (int.TryParse(_rExp.ToString(), out result))
			{
				_prizeInfos.Add(new RRewardReport(RewardReportItemType.Level, 1, result));
			}
			for (int i = 0; i < _rTypes.Length; i++)
			{
				if (_rAmounts[i] > 0)
				{
					_prizeInfos.Add(new RRewardReport((RewardReportItemType)_rTypes[i], _rIds[i], _rAmounts[i]));
				}
			}
			R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(_quest);
			ITriggerAction[] actions = RTDesignUtil.TriggerForm.GetActions(row.TriggerOnReward, 8209);
			if (actions != null && actions.Length > 0)
			{
				_firstReward = ((OpenGiftboxAction)actions[0]).Id;
			}
		}

		public void Dispose()
		{
			_battleScore.Dispose();
			_rExp.Dispose();
			if (_prizeInfos != null && _prizeInfos.Count > 0)
			{
				_prizeInfos.Clear();
			}
			_prizeInfos = null;
			_rTypes = null;
			_rIds = null;
			_rAmounts = null;
			_stageAchvs = null;
		}
	}
}
