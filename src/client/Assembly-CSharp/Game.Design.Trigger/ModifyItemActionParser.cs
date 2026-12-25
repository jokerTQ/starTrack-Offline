using Game.Player.Trigger.Action;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(ModifyItemActionParser))]
	public class ModifyItemActionParser : BaseTriggerInfoParser
	{
		public override void Parse(IDesignTriggerDataRow dataRow, IDesignTriggerRow rtRow)
		{
			if (dataRow.AItemEnabled)
			{
				if (dataRow.AItem1Id > 0)
				{
					ModifyItemAction modifyItemAction = new ModifyItemAction();
					modifyItemAction.ItemId = dataRow.AItem1Id;
					modifyItemAction.Val = dataRow.AItem1Val;
					rtRow.AddAction(modifyItemAction);
				}
				if (dataRow.AItem2Id > 0)
				{
					ModifyItemAction modifyItemAction = new ModifyItemAction();
					modifyItemAction.ItemId = dataRow.AItem2Id;
					modifyItemAction.Val = dataRow.AItem2Val;
					rtRow.AddAction(modifyItemAction);
				}
				if (dataRow.AItem3Id > 0)
				{
					ModifyItemAction modifyItemAction = new ModifyItemAction();
					modifyItemAction.ItemId = dataRow.AItem3Id;
					modifyItemAction.Val = dataRow.AItem3Val;
					rtRow.AddAction(modifyItemAction);
				}
				if (dataRow.AItem4Id > 0)
				{
					ModifyItemAction modifyItemAction = new ModifyItemAction();
					modifyItemAction.ItemId = dataRow.AItem4Id;
					modifyItemAction.Val = dataRow.AItem4Val;
					rtRow.AddAction(modifyItemAction);
				}
				if (dataRow.AItem5Id > 0)
				{
					ModifyItemAction modifyItemAction = new ModifyItemAction();
					modifyItemAction.ItemId = dataRow.AItem5Id;
					modifyItemAction.Val = dataRow.AItem5Val;
					rtRow.AddAction(modifyItemAction);
				}
			}
		}
	}
}
