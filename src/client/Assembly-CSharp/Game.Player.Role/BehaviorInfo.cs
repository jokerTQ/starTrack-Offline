using Newtonsoft.Json;

namespace Game.Player.Role
{
	[JsonObject(MemberSerialization.OptIn)]
	public class BehaviorInfo : CloneableBase
	{
		[JsonProperty("id")]
		public RoleBehavior Id { get; set; }

		[JsonProperty("is_real")]
		public bool IsReal { get; set; }

		public BehaviorInfo()
		{
			Id = RoleBehavior.None;
			IsReal = false;
		}

		public void SetBehavior(RoleBehavior behaviorId, bool isReal)
		{
			Id = behaviorId;
			IsReal = isReal;
		}

		public bool IsNone(bool isReal = false)
		{
			return Id == RoleBehavior.None || (isReal && !IsReal);
		}

		public bool IsInCabin(bool isReal = false)
		{
			if (Id >= RoleBehavior.IdleCabin && Id <= (RoleBehavior)20)
			{
				return !isReal || IsReal;
			}
			return false;
		}

		public bool IsInTeam(bool isReal = false)
		{
			if (Id >= RoleBehavior.TeamStarter && Id <= (RoleBehavior)10)
			{
				return !isReal || IsReal;
			}
			return false;
		}

		public bool IsTeamStarter(bool isReal = false)
		{
			if (Id >= RoleBehavior.TeamStarter && Id <= RoleBehavior.TeamStarter)
			{
				return !isReal || IsReal;
			}
			return false;
		}

		public bool IsTeamSubstitute(bool isReal = false)
		{
			if (Id >= RoleBehavior.TeamSubstitute && Id <= RoleBehavior.TeamSubstitute)
			{
				return !isReal || IsReal;
			}
			return false;
		}

		public bool IsIdleCabin(bool isReal = false)
		{
			if (Id >= RoleBehavior.IdleCabin && Id <= RoleBehavior.IdleCabin)
			{
				return !isReal || IsReal;
			}
			return false;
		}

		public bool IsOnProduction(bool isReal = false)
		{
			if (Id >= RoleBehavior.Production && Id <= (RoleBehavior)14)
			{
				return !isReal || IsReal;
			}
			return false;
		}

		public bool IsOnExpedition(bool isReal = false)
		{
			if (Id >= RoleBehavior.Expedition && Id <= (RoleBehavior)17)
			{
				return !isReal || IsReal;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			return obj is BehaviorInfo && this == (BehaviorInfo)obj;
		}

		public override int GetHashCode()
		{
			return (int)Id * 2 + (IsReal ? 1 : 0);
		}

		public static bool operator ==(BehaviorInfo x, BehaviorInfo y)
		{
			return x.Id == y.Id && x.IsReal == y.IsReal;
		}

		public static bool operator !=(BehaviorInfo x, BehaviorInfo y)
		{
			return !(x == y);
		}
	}
}
