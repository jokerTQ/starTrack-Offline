using System;
using System.Reflection;
using Game.Battle.FSM.Conditions;
using Game.Battle.FSM.States;
using Game.Battle.Mouse;
using Game.Core.Common.FSM;
using UnityEngine;

namespace Game.Battle.FSM
{
	public class BattleStateMachine : StateMachineBase
	{
		public static BattleStateMachine Create(StateUserData userData)
		{
			BR.gLogRuntime("BattleStateMachine.Create()");
			BattleStateMachine battleStateMachine = ScriptableObject.CreateInstance<BattleStateMachine>();
			StateMachineBase.OnBaseCreate(battleStateMachine, userData);
			ResumeState resumeState = new ResumeState(battleStateMachine);
			StartState startState = new StartState(battleStateMachine);
			StartStatusState startStatusState = new StartStatusState(battleStateMachine);
			PerformState performState = new PerformState(battleStateMachine);
			ATBonusState aTBonusState = new ATBonusState(battleStateMachine);
			PerformState performState2 = new PerformState(battleStateMachine);
			SituationJudgeState situationJudgeState = new SituationJudgeState(battleStateMachine);
			SBreakState sBreakState = new SBreakState(battleStateMachine);
			PerformState state = new PerformState(battleStateMachine);
			ArtCastState artCastState = new ArtCastState(battleStateMachine);
			AIState aIState = new AIState(battleStateMachine);
			DiscState discState = new DiscState(battleStateMachine);
			ChangeState changeState = new ChangeState(battleStateMachine);
			PerformState performState3 = new PerformState(battleStateMachine);
			WatchState watchState = new WatchState(battleStateMachine);
			SBreakUIBeginState sBreakUIBeginState = new SBreakUIBeginState(battleStateMachine);
			StandbyState standbyState = new StandbyState(battleStateMachine);
			MoveState moveState = new MoveState(battleStateMachine);
			AttackState attackState = new AttackState(battleStateMachine);
			CraftState craftState = new CraftState(battleStateMachine);
			CraftUIState craftUIState = new CraftUIState(battleStateMachine);
			ArtState artState = new ArtState(battleStateMachine);
			ArtUIState artUIState = new ArtUIState(battleStateMachine);
			ItemState itemState = new ItemState(battleStateMachine);
			ItemUIState itemUIState = new ItemUIState(battleStateMachine);
			FleeState fleeState = new FleeState(battleStateMachine);
			PerformState performState4 = new PerformState(battleStateMachine);
			DeathCheckState deathCheckState = new DeathCheckState(battleStateMachine);
			DeathChangeState deathChangeState = new DeathChangeState(battleStateMachine);
			PerformState performState5 = new PerformState(battleStateMachine);
			TurnEndState turnEndState = new TurnEndState(battleStateMachine);
			GameWinState gameWinState = new GameWinState(battleStateMachine);
			GameLoseState gameLoseState = new GameLoseState(battleStateMachine);
			ContinuePerformState continuePerformState = new ContinuePerformState(battleStateMachine);
			SBreakUIEndState sBreakUIEndState = new SBreakUIEndState(battleStateMachine);
			JointBatWatchState jointBatWatchState = new JointBatWatchState(battleStateMachine);
			PerformState state2 = new PerformState(battleStateMachine);
			battleStateMachine.AddState(resumeState);
			battleStateMachine.AddState(startState);
			battleStateMachine.AddState(startStatusState);
			battleStateMachine.AddState(performState);
			battleStateMachine.AddState(aTBonusState);
			battleStateMachine.AddState(performState2);
			battleStateMachine.AddState(situationJudgeState);
			battleStateMachine.AddState(sBreakState);
			battleStateMachine.AddState(artCastState);
			battleStateMachine.AddState(aIState);
			battleStateMachine.AddState(discState);
			battleStateMachine.AddState(sBreakUIBeginState);
			battleStateMachine.AddState(standbyState);
			battleStateMachine.AddState(moveState);
			battleStateMachine.AddState(attackState);
			battleStateMachine.AddState(craftState);
			battleStateMachine.AddState(craftUIState);
			battleStateMachine.AddState(artState);
			battleStateMachine.AddState(artUIState);
			battleStateMachine.AddState(itemState);
			battleStateMachine.AddState(itemUIState);
			battleStateMachine.AddState(fleeState);
			battleStateMachine.AddState(changeState);
			battleStateMachine.AddState(performState3);
			battleStateMachine.AddState(watchState);
			battleStateMachine.AddState(performState4);
			battleStateMachine.AddState(deathCheckState);
			battleStateMachine.AddState(deathChangeState);
			battleStateMachine.AddState(performState5);
			battleStateMachine.AddState(turnEndState);
			battleStateMachine.AddState(gameWinState);
			battleStateMachine.AddState(gameLoseState);
			battleStateMachine.AddState(continuePerformState);
			battleStateMachine.AddState(sBreakUIEndState);
			battleStateMachine.AddState(state);
			battleStateMachine.AddState(jointBatWatchState);
			battleStateMachine.AddState(state2);
			StateConditionBase stateConditionBase = new GameStartCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase2 = new StartSkillCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase3 = new TurnStartCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase4 = new JudgeCondition(battleStateMachine.UserData);
			StateConditionBase stateConditionBase5 = new PlayerCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase6 = new SBreakCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase7 = new SBreakUICond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase8 = new AICond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase9 = new ArtCastCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase10 = new ChangeCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase11 = new WatchCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase12 = new SelectStandbyCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase13 = new SelectMoveCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase14 = new SelectAttackCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase15 = new SelectCraftCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase16 = new SelectArtCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase17 = new SelectItemCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase18 = new SelectFleeCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase19 = new SelectCancelCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase20 = new UISelectCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase21 = new PerformCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase22 = new PerformEndCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase23 = new GameWinCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase24 = new GameLoseCond(battleStateMachine.UserData);
			StateConditionBase stateConditionBase25 = new JointBatWatchCond(battleStateMachine.UserData);
			battleStateMachine.CreateTransition(resumeState, startState, stateConditionBase);
			battleStateMachine.CreateTransition(resumeState, startStatusState, stateConditionBase2);
			battleStateMachine.CreateTransition(resumeState, aTBonusState, stateConditionBase3);
			battleStateMachine.CreateTransition(resumeState, turnEndState, stateConditionBase22);
			battleStateMachine.CreateTransition(startState, startStatusState, stateConditionBase3);
			battleStateMachine.CreateTransition(startStatusState, performState, stateConditionBase21);
			battleStateMachine.CreateTransition(performState, sBreakUIBeginState, stateConditionBase7);
			battleStateMachine.CreateTransition(performState, aTBonusState, stateConditionBase22);
			battleStateMachine.CreateTransition(aTBonusState, performState2, stateConditionBase21);
			battleStateMachine.CreateTransition(performState2, situationJudgeState, stateConditionBase22);
			battleStateMachine.CreateTransition(situationJudgeState, sBreakState, stateConditionBase6);
			battleStateMachine.CreateTransition(situationJudgeState, aIState, stateConditionBase8);
			battleStateMachine.CreateTransition(situationJudgeState, discState, stateConditionBase5);
			battleStateMachine.CreateTransition(situationJudgeState, artCastState, stateConditionBase9);
			battleStateMachine.CreateTransition(situationJudgeState, jointBatWatchState, stateConditionBase25);
			battleStateMachine.CreateTransition(discState, sBreakUIBeginState, stateConditionBase7);
			battleStateMachine.CreateTransition(discState, standbyState, stateConditionBase12);
			battleStateMachine.CreateTransition(discState, moveState, stateConditionBase13);
			battleStateMachine.CreateTransition(discState, attackState, stateConditionBase14);
			battleStateMachine.CreateTransition(discState, craftUIState, stateConditionBase15);
			battleStateMachine.CreateTransition(discState, artUIState, stateConditionBase16);
			battleStateMachine.CreateTransition(discState, itemUIState, stateConditionBase17);
			battleStateMachine.CreateTransition(discState, fleeState, stateConditionBase18);
			battleStateMachine.CreateTransition(discState, changeState, stateConditionBase10);
			battleStateMachine.CreateTransition(discState, watchState, stateConditionBase11);
			battleStateMachine.CreateTransition(discState, aIState, stateConditionBase8);
			battleStateMachine.CreateTransition(discState, performState4, stateConditionBase21);
			battleStateMachine.CreateTransition(sBreakUIBeginState, aTBonusState, stateConditionBase19);
			battleStateMachine.CreateTransition(sBreakUIBeginState, situationJudgeState, stateConditionBase4);
			battleStateMachine.CreateTransition(craftUIState, discState, stateConditionBase19);
			battleStateMachine.CreateTransition(craftUIState, craftState, stateConditionBase20);
			battleStateMachine.CreateTransition(artUIState, discState, stateConditionBase19);
			battleStateMachine.CreateTransition(artUIState, artState, stateConditionBase20);
			battleStateMachine.CreateTransition(itemUIState, discState, stateConditionBase19);
			battleStateMachine.CreateTransition(itemUIState, itemState, stateConditionBase20);
			battleStateMachine.CreateTransition(moveState, discState, stateConditionBase19);
			battleStateMachine.CreateTransition(moveState, performState4, stateConditionBase21);
			battleStateMachine.CreateTransition(attackState, discState, stateConditionBase19);
			battleStateMachine.CreateTransition(attackState, performState4, stateConditionBase21);
			battleStateMachine.CreateTransition(craftState, craftUIState, stateConditionBase19);
			battleStateMachine.CreateTransition(craftState, performState4, stateConditionBase21);
			battleStateMachine.CreateTransition(artState, artUIState, stateConditionBase19);
			battleStateMachine.CreateTransition(artState, performState4, stateConditionBase21);
			battleStateMachine.CreateTransition(itemState, itemUIState, stateConditionBase19);
			battleStateMachine.CreateTransition(itemState, performState4, stateConditionBase21);
			battleStateMachine.CreateTransition(fleeState, discState, stateConditionBase19);
			battleStateMachine.CreateTransition(fleeState, performState4, stateConditionBase21);
			battleStateMachine.CreateTransition(changeState, discState, stateConditionBase19);
			battleStateMachine.CreateTransition(changeState, performState3, stateConditionBase21);
			battleStateMachine.CreateTransition(performState3, situationJudgeState, stateConditionBase22);
			battleStateMachine.CreateTransition(watchState, discState, stateConditionBase19);
			battleStateMachine.CreateTransition(standbyState, performState4, stateConditionBase21);
			battleStateMachine.CreateTransition(aIState, performState4, stateConditionBase21);
			battleStateMachine.CreateTransition(sBreakState, performState4, stateConditionBase21);
			battleStateMachine.CreateTransition(sBreakState, discState, stateConditionBase19);
			battleStateMachine.CreateTransition(artCastState, performState4, stateConditionBase21);
			battleStateMachine.CreateTransition(artCastState, turnEndState, stateConditionBase23);
			battleStateMachine.CreateTransition(artCastState, turnEndState, stateConditionBase24);
			battleStateMachine.CreateTransition(performState4, deathCheckState, stateConditionBase22);
			battleStateMachine.CreateTransition(deathCheckState, deathChangeState, stateConditionBase10);
			battleStateMachine.CreateTransition(deathCheckState, turnEndState, stateConditionBase22);
			battleStateMachine.CreateTransition(deathChangeState, deathCheckState, stateConditionBase19);
			battleStateMachine.CreateTransition(deathChangeState, performState5, stateConditionBase21);
			battleStateMachine.CreateTransition(performState5, deathCheckState, stateConditionBase22);
			battleStateMachine.CreateTransition(turnEndState, aTBonusState, stateConditionBase3);
			battleStateMachine.CreateTransition(turnEndState, gameWinState, stateConditionBase23);
			battleStateMachine.CreateTransition(turnEndState, gameLoseState, stateConditionBase24);
			battleStateMachine.CreateTransition(turnEndState, sBreakUIEndState, stateConditionBase7);
			battleStateMachine.CreateTransition(gameLoseState, continuePerformState, stateConditionBase21);
			battleStateMachine.CreateTransition(continuePerformState, turnEndState, stateConditionBase22);
			battleStateMachine.CreateTransition(continuePerformState, aTBonusState, stateConditionBase3);
			battleStateMachine.CreateTransition(sBreakUIEndState, aTBonusState, stateConditionBase3);
			battleStateMachine.CreateTransition(jointBatWatchState, deathCheckState, stateConditionBase22);
			battleStateMachine.OnCreate(resumeState);
			BR.gLogRuntimeEnd("BattleStateMachine.Create()");
			return battleStateMachine;
		}

		public void CurrentStateDoCancel()
		{
			if (base.CurrentState == null)
			{
				return;
			}
			while (!(base.CurrentState is DiscState) && !(base.CurrentState is PerformState))
			{
				Type type = base.CurrentState.GetType();
				MethodInfo method = type.GetMethod("OnCancel", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (method != null)
				{
					ParameterInfo[] parameters = method.GetParameters();
					if (parameters != null && parameters.Length > 0)
					{
						method.Invoke(base.CurrentState, new object[1]
						{
							new BattleMouseEvent()
						});
					}
					else
					{
						method.Invoke(base.CurrentState, null);
					}
					continue;
				}
				break;
			}
		}
	}
}
