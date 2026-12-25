using Game.Battle.TargetHandler;
using Game.Battle.TargetHandler.Handler;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;

namespace Game.Battle.FSM.States
{
	public class ATBonusState : HandlerStateBase
	{
		protected class EnHook : Hook
		{
		}

		private bool _isFirstEnter = true;

		public ATBonusState(StateMachineBase machine)
			: base(machine)
		{
			AddHandler(0, EnHandler.RPCHandler);
		}

		protected override void OnEnter()
		{
			_panelBattle.UIBattleInfo.Focus(_timeLineMng.GetFirst);
			_panelBattle.ChallengeScore.SetScore(SingletonBase<PlayerBattle>.Instance.TotalDamage);
			_panelBattle.ChallengeScore.Show();
			WaitForSeconds(0.2f, Start);
		}

		protected override void OnUpdate()
		{
			base.OnUpdate();
		}

		protected override void OnLeave()
		{
			base.OnLeave();
		}

		protected override void OnHandleCB()
		{
			_panelBattle.ATBonus.SyncAT(SingletonBase<PlayerBattle>.Instance.ATBonusDatas);
			_panelBattle.ATBonus.ActiveFirst();
		}

		private void Start()
		{
			base.Request = new HandlerRequest();
			base.Request.RPCType = RPCType.ATBonus;
			base.Request.OnHandleCB = OnHandleCB;
			base.Request.OnRPCEndCB = base.StartPerform;
			ExcuteHandler(0);
		}
	}
}
