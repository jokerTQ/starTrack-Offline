using Game.Design;
using Game.Item;
using Game.Player.Trigger.Action;

namespace Game.Gui.Component.AP
{
	public class ApItem
	{
		private int _miItemId;

		private string _mstrItemName;

		private string _mstrItemNote1;

		private int _miItemAmount;

		public int Id => _miItemId;

		public string ItemName => _mstrItemName;

		public string Note1 => _mstrItemNote1;

		public int Amount => _miItemAmount;

		public int Energy { get; private set; }

		public ApItem(ItemStruct item)
		{
			_miItemId = item.Id;
			_mstrItemName = item.ItemName;
			_mstrItemNote1 = item.Note1;
			_miItemAmount = item.Amount;
			ITriggerAction[] actions = RTDesignUtil.TriggerForm.GetActions(item.Param1, 8193);
			if (actions != null && actions.Length > 0)
			{
				for (int i = 0; i < actions.Length; i++)
				{
					ModifyEnergyAction modifyEnergyAction = (ModifyEnergyAction)actions[i];
					Energy = modifyEnergyAction.Val;
				}
			}
		}
	}
}
