using Game.Player.Status;

namespace Game.Player.Role
{
	public class ResistStatusData : CloneableBase
	{
		public int Id => Icon.Id;

		public StatusIcon Icon { get; private set; }

		public string Name { get; private set; }

		public int Probability { get; private set; }

		public ResistStatusData(string name, StatusIcon icon, int probability)
		{
			Name = name;
			Icon = icon;
			Probability = probability;
		}
	}
}
