using Game.Player.Trigger.Condition;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(CheckItemConditionParser))]
	public class CheckItemConditionParser : BaseTriggerInfoParser
	{
		public override void Parse(IDesignTriggerDataRow dataRow, IDesignTriggerRow rtRow)
		{
			if (dataRow.CItemEnabled)
			{
				if (dataRow.CItem1Id > 0)
				{
					CheckItemCondition checkItemCondition = new CheckItemCondition();
					checkItemCondition.BpType = dataRow.CItem1Backpack;
					checkItemCondition.ItemId = dataRow.CItem1Id;
					checkItemCondition.Cmp = GetCompareFunc(dataRow.CItem1Cmp);
					checkItemCondition.Val = dataRow.CItem1Val;
					rtRow.AddCondition(checkItemCondition);
				}
				if (dataRow.CItem2Id > 0)
				{
					CheckItemCondition checkItemCondition = new CheckItemCondition();
					checkItemCondition.BpType = dataRow.CItem2Backpack;
					checkItemCondition.ItemId = dataRow.CItem2Id;
					checkItemCondition.Cmp = GetCompareFunc(dataRow.CItem2Cmp);
					checkItemCondition.Val = dataRow.CItem2Val;
					rtRow.AddCondition(checkItemCondition);
				}
				if (dataRow.CItem3Id > 0)
				{
					CheckItemCondition checkItemCondition = new CheckItemCondition();
					checkItemCondition.BpType = dataRow.CItem3Backpack;
					checkItemCondition.ItemId = dataRow.CItem3Id;
					checkItemCondition.Cmp = GetCompareFunc(dataRow.CItem3Cmp);
					checkItemCondition.Val = dataRow.CItem3Val;
					rtRow.AddCondition(checkItemCondition);
				}
			}
		}
	}
}
