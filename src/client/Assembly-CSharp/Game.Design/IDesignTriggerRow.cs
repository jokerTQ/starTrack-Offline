using Game.Player.Trigger.Action;
using Game.Player.Trigger.Condition;

namespace Game.Design
{
	public interface IDesignTriggerRow
	{
		bool HasAnyCondition();

		bool HasAnyAction();

		bool HasCondition(int iConditionid);

		bool HasAction(int iActionId);

		int GetConditionIdCount();

		int GetActionIdCount();

		void AddCondition(ITriggerCondition condition);

		void AddAction(ITriggerAction action);
	}
}
