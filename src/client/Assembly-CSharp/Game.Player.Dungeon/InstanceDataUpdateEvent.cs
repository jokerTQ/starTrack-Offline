namespace Game.Player.Dungeon
{
	public class InstanceDataUpdateEvent
	{
		public int InstanceId { get; private set; }

		public InstanceListData Data { get; private set; }

		public InstanceDataUpdateEvent(int instance_id, InstanceListData data)
		{
			InstanceId = instance_id;
			Data = data;
		}
	}
}
