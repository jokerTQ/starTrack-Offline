#define LOG_DEBUG
using System.Collections.Generic;
using System.Text;
using Game.Battle.Role;
using Game.Core.Common;
using Game.Design;
using Game.Item;
using Game.Player.Battle;
using Game.Player.Currency;
using TitanUtil;

namespace Game.Battle
{
	public class ResultData
	{
		private Reward _reward;

		private List<BattleUnit> _units;

		private Dictionary<BattleUnit, List<string>> _noteTable;

		private Dictionary<BattleUnit, Reward.Exp> _levelExps;

		private Dictionary<BattleUnit, Reward.Exp> _masterQuartzExps;

		private Dictionary<CurrencyType, int> _sepiths;

		public List<ItemStruct> Items { get; private set; }

		public int Rate => _reward.death;

		public ResultData(List<BattleUnit> units)
		{
			_units = units;
			_reward = SingletonBase<PlayerBattle>.Instance.RewardData;
			_noteTable = new Dictionary<BattleUnit, List<string>>();
			_levelExps = new Dictionary<BattleUnit, Reward.Exp>();
			_masterQuartzExps = new Dictionary<BattleUnit, Reward.Exp>();
			_sepiths = new Dictionary<CurrencyType, int>(CurrencyTypeComparer.CommInst);
			Items = new List<ItemStruct>();
			using (Dictionary<int, Reward.Exp[]>.Enumerator enumerator = _reward.exps.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CreateUnitResult(enumerator.Current.Key, enumerator.Current.Value);
				}
			}
			using (Dictionary<CurrencyType, int>.Enumerator enumerator2 = _reward.sepiths.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					_sepiths.Add(enumerator2.Current.Key, enumerator2.Current.Value);
				}
			}
			using (Dictionary<int, int>.Enumerator enumerator3 = _reward.items.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					if (enumerator3.Current.Value > 0)
					{
						ItemStruct itemStruct = RTDesignUtil.ItemForm.GetItemStruct(enumerator3.Current.Key);
						if (itemStruct != null)
						{
							itemStruct.Id = enumerator3.Current.Key;
							itemStruct.Amount = enumerator3.Current.Value;
							Items.Add(itemStruct);
						}
					}
				}
			}
		}

		~ResultData()
		{
			_units = null;
			_noteTable = null;
			_levelExps = null;
			_masterQuartzExps = null;
			_sepiths = null;
			Items = null;
		}

		public int GetRoleExp(BattleUnit unit)
		{
			Reward.Exp value = null;
			if (!_levelExps.TryGetValue(unit, out value))
			{
				return 0;
			}
			return value.exp;
		}

		public int GetMasterQuartzExp(BattleUnit unit)
		{
			Reward.Exp value = null;
			if (!_masterQuartzExps.TryGetValue(unit, out value))
			{
				return 0;
			}
			return value.exp;
		}

		public List<string> GetNotes(BattleUnit unit)
		{
			List<string> value = null;
			if (!_noteTable.TryGetValue(unit, out value))
			{
				return new List<string>(0);
			}
			return value;
		}

		public int GetSepith(CurrencyType sepith)
		{
			int value = 0;
			if (!_sepiths.TryGetValue(sepith, out value))
			{
				return 0;
			}
			return value;
		}

		private void CreateUnitResult(int order, Reward.Exp[] exp)
		{
			BattleUnit unit = GetUnit(order);
			if (unit == null)
			{
				if (BR.GDeveLog)
				{
					Log.Error("({0}) Unit: is null !", order);
				}
				return;
			}
			_noteTable.Add(unit, new List<string>());
			if (exp[0].oldLv != exp[0].newLv)
			{
				_noteTable[unit].Add(GetLvUpNote(exp[0].oldLv, exp[0].newLv));
			}
			if (unit.Property.Data.quartz[0] != 0 && exp[1].oldLv != exp[1].newLv)
			{
				_noteTable[unit].Add(GetMasterQuartzNote(unit.Property.Data.quartz[0], exp[1].newLv));
			}
			_levelExps.Add(unit, exp[0]);
			_masterQuartzExps.Add(unit, exp[1]);
		}

		private string GetLvUpNote(int from, int to)
		{
			string text = RTDesignUtil.TextForm.GetText(7201);
			return string.Format(text, from, to);
		}

		private string GetSkillNote(int id)
		{
			string text = RTDesignUtil.TextForm.GetText(7202);
			string skillName = RTDesignUtil.SkillForm.GetSkillName(id);
			return string.Format(text, skillName);
		}

		private string GetMasterQuartzNote(int id, int lv)
		{
			string text = RTDesignUtil.TextForm.GetText(7203);
			return string.Format(text, RTDesignUtil.ItemForm.GetRow(id).ItemName, lv);
		}

		private BattleUnit GetUnit(int order)
		{
			for (int i = 0; i < _units.Count; i++)
			{
				if (_units[i].Property.Order == order)
				{
					return _units[i];
				}
			}
			return null;
		}

		private void LogData()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(string.Empty);
			stringBuilder.AppendLine("----------------------------------------------------------------------------------");
			using (Dictionary<BattleUnit, Reward.Exp>.KeyCollection.Enumerator enumerator = _levelExps.Keys.GetEnumerator())
			{
				BattleUnit battleUnit = null;
				while (enumerator.MoveNext())
				{
					battleUnit = enumerator.Current;
					Reward.Exp exp = _levelExps[battleUnit];
					stringBuilder.AppendLine($"({battleUnit.Property.Order}) Role Exp:{exp.exp} LV {exp.oldLv} -> {exp.newLv}");
					exp = _masterQuartzExps[battleUnit];
					stringBuilder.AppendLine($"({battleUnit.Property.Order}) MQuartz Exp:{exp.exp} LV {exp.oldLv} -> {exp.newLv}");
				}
			}
			stringBuilder.AppendLine("----------------------------------------------------------------------------------");
			using (Dictionary<CurrencyType, int>.Enumerator enumerator2 = _sepiths.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					stringBuilder.AppendLine($"{enumerator2.Current.Key} : {enumerator2.Current.Value}");
				}
			}
			stringBuilder.AppendLine("----------------------------------------------------------------------------------");
			using (Dictionary<int, int>.Enumerator enumerator3 = _reward.items.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					stringBuilder.AppendLine($"ID: {enumerator3.Current.Key} X {enumerator3.Current.Value}");
				}
			}
			stringBuilder.AppendLine("----------------------------------------------------------------------------------");
			Log.Debug(stringBuilder.ToString());
		}
	}
}
