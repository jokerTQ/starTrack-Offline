using Game.Player.MonsterBook;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.ContentPage
{
	public class UICombatRecord : MonoBehaviour
	{
		[SerializeField]
		private UILabel _totalCombatTimes;

		[SerializeField]
		private UILabel _commonCombatTimes;

		[SerializeField]
		private UILabel _breachTimes;

		[SerializeField]
		private UILabel _victoryTimes;

		[SerializeField]
		private UILabel _dungeonTimes;

		[SerializeField]
		private UILabel _bossTimes;

		[SerializeField]
		private UILabel _ambushTimes;

		[SerializeField]
		private UILabel _initiativeTimes;

		[SerializeField]
		private UILabel _enemyAmbushTimes;

		[SerializeField]
		private UILabel _SBreakTimes;

		[SerializeField]
		private UILabel _evadeTimes;

		[SerializeField]
		private UILabel _disarmTimes;

		[SerializeField]
		private UILabel _arenaTimes;

		[SerializeField]
		private UILabel _arenaWins;

		[SerializeField]
		private UILabel _arenaHighRank;

		[SerializeField]
		private UILabel _recordNumber;

		public void SetRecord(CombatRecordData data)
		{
			_totalCombatTimes.text = data.totalCombatTimes.ToString();
			_commonCombatTimes.text = data.commonCombatTimes.ToString();
			_breachTimes.text = data.breachTimes.ToString();
			_victoryTimes.text = data.victoryTimes.ToString();
			_dungeonTimes.text = data.dungeonTimes.ToString();
			_bossTimes.text = data.bossTimes.ToString();
			_ambushTimes.text = data.ambushTimes.ToString();
			_initiativeTimes.text = data.initiativeTimes.ToString();
			_enemyAmbushTimes.text = data.enemyAmbushTimes.ToString();
			_SBreakTimes.text = data.SBreakTimes.ToString();
			_evadeTimes.text = data.evadeTimes.ToString();
			_disarmTimes.text = data.disarmTimes.ToString();
			_arenaTimes.text = data.arenaTimes.ToString();
			_arenaWins.text = data.arenaWins.ToString();
			_arenaHighRank.text = data.arenaHighRank.ToString();
			_recordNumber.text = $"{data.recordNumber}/{data.totalRecordNumber}";
		}
	}
}
