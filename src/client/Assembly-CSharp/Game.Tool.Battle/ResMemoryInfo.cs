namespace Game.Tool.Battle
{
	public class ResMemoryInfo
	{
		public int Id { get; private set; }

		public float Profiler { get; private set; }

		public float ResSize { get; private set; }

		public float Rate => Profiler / ResSize;

		public ResMemoryInfo(int id, float profiler, float resSize)
		{
			Id = id;
			Profiler = profiler;
			ResSize = resSize;
		}
	}
}
