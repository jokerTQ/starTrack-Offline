using System.Collections.Generic;
using Game.Player.Backpack;
using Game.Player.Energy;

namespace Game.Common.Checker
{
	public class CheckerArgs
	{
		public bool ShowMsg { get; private set; }

		public CheckType CheckType { get; private set; }

		public int EnergyPoint { get; private set; }

		public EnergyType EnergyType { get; private set; }

		public List<ItemArgs> ItemArgs { get; private set; }

		public List<BackpackArgs> BackpackArgs { get; private set; }

		public CheckerArgs(bool showMsg = true)
		{
			ShowMsg = showMsg;
		}

		public void AddCheckEnergyEnough(EnergyType type, int value)
		{
			CheckType |= CheckType.Energy;
			EnergyType = type;
			EnergyPoint = value;
		}

		public void AddCheckItemEnough(int itemId, int amount, int contentID = 0)
		{
			CheckType |= CheckType.Item;
			if (ItemArgs == null)
			{
				ItemArgs = new List<ItemArgs>();
			}
			ItemArgs.Add(new ItemArgs(itemId, amount, contentID));
		}

		public void AddCheckRoleFull()
		{
			CheckType |= CheckType.Role;
		}

		public void AddCheckBackpackFull(BackpackType type, int contentID, bool overflow = false)
		{
			CheckType |= CheckType.Backpack;
			if (BackpackArgs == null)
			{
				BackpackArgs = new List<BackpackArgs>();
			}
			BackpackArgs.Add(new BackpackArgs(type, overflow, contentID));
		}

		public void AddCheckAnyBackpackFull(bool overflow = false)
		{
			AddCheckBackpackFull(BackpackType.Dungeon, 7611, overflow);
			AddCheckBackpackFull(BackpackType.Storage, 7604, overflow);
			AddCheckBackpackFull(BackpackType.Remains, 7605, overflow);
		}

		public void AddCheckMailFull()
		{
			CheckType |= CheckType.Mail;
		}
	}
}
