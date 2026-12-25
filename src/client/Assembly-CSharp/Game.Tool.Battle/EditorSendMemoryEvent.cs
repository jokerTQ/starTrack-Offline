namespace Game.Tool.Battle
{
	public class EditorSendMemoryEvent : EditorEvent
	{
		public override int Type => 2;

		public ResMemoryInfo Info { get; private set; }

		public EditorSendMemoryEvent(int id, float profiler, float resSize)
		{
			Info = new ResMemoryInfo(id, profiler, resSize);
		}
	}
}
