using System.Collections.Generic;
using Game.Core.Event;
using Game.Gui.Component.Common.Disc;

namespace Game.Gui.Component.Battle.Disc
{
	public class UIBattleDisc : UIDiscBase<EnBattleBtn, UIBattleDiscBtn>
	{
		private static readonly int PlayIn = 1;

		private static readonly int PlayOut = 99;

		private Dictionary<EnBattleBtn, int> _eventType;

		private EventDispatcher<BattleDiscEvent> _event;

		public EventDispatcher<BattleDiscEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<BattleDiscEvent>();
				}
				return _event;
			}
		}

		protected override void On_UIDisc_Awake()
		{
			InitEvent();
		}

		protected override void OnDestroy()
		{
			_eventType.Clear();
			_eventType = null;
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			base.OnDestroy();
		}

		protected override void OnPlay()
		{
			if (base.TweenDic.ContainsKey(PlayIn))
			{
				base.TweenDic[PlayIn].Play(forward: true);
			}
		}

		protected override void OnReset()
		{
			if (base.TweenDic != null && base.TweenDic.ContainsKey(PlayOut))
			{
				base.TweenDic[PlayOut].Play(forward: true);
			}
		}

		protected override void OnButtonClick(EnBattleBtn enBtn, bool isHeavy)
		{
			if (_eventType.ContainsKey(enBtn))
			{
				Event.Dispatch(_eventType[enBtn], new BattleDiscEvent(isHeavy));
			}
		}

		private void InitEvent()
		{
			_eventType = new Dictionary<EnBattleBtn, int>(EnBattleBtnComparer.CommInst);
			_eventType.Add(EnBattleBtn.Attack, BattleDiscEvent.ATTACK_BUTTON);
			_eventType.Add(EnBattleBtn.Combat, BattleDiscEvent.CRAFT_BUTTON);
			_eventType.Add(EnBattleBtn.Item, BattleDiscEvent.ITEM_BUTTON);
			_eventType.Add(EnBattleBtn.Flee, BattleDiscEvent.FLEE_BUTTON);
			_eventType.Add(EnBattleBtn.Move, BattleDiscEvent.MOVE_BUTTON);
			_eventType.Add(EnBattleBtn.Magic, BattleDiscEvent.ART_BUTTON);
			_eventType.Add(EnBattleBtn.Standby, BattleDiscEvent.STANDBY_BUTTON);
			_eventType.Add(EnBattleBtn.Look, BattleDiscEvent.WATCH_BUTTON);
			_eventType.Add(EnBattleBtn.Change, BattleDiscEvent.CHANGE_BUTTON);
			_eventType.Add(EnBattleBtn.SBreak, BattleDiscEvent.SBREAK_BUTTON);
		}
	}
}
