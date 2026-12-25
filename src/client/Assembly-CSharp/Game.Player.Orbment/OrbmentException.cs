using Game.Core.Common;

namespace Game.Player.Orbment
{
	public sealed class OrbmentException : ExceptionBase
	{
		public OrbmentException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
			case 1:
				return $"Role '{args[0]}' not found";
			case 2:
				return $"Role '{args[0]}' is non-regular role";
			case 16:
				return $"Orbment '{args[0]}' not found";
			case 17:
				return $"Invalid slot {args[0]} detected";
			case 18:
				return $"Slot {args[0]} not locked";
			case 19:
				return $"Slot {args[0]} not unlocked";
			case 20:
				return $"Previous slot {args[0]} not unlocked";
			case 21:
				return $"Slot {args[0]} is empty";
			case 22:
				return $"Slot {args[0]} already reached max rank";
			case 32:
				return "Mismatched quartz type";
			case 33:
				return "Mismatched quartz element type";
			case 34:
				return "Mismatched rank";
			case 35:
				return $"Quartz group {args[0]} already existed";
			case 36:
				return $"Quartz {args[0]} not upgradable";
			case 37:
				return "Insufficient quartz XP";
			case 48:
				return "Absent cost";
			case 49:
				return "Insufficient currencies";
			case 50:
				return "Insufficient items";
			case 38:
				return "Quartz item not found";
			case 64:
				return "RPC cooldown is not over";
			case 65:
				return $"RPC unknown error: (0x{(int)args[0]:X4})";
			default:
				return string.Empty;
			}
		}
	}
}
