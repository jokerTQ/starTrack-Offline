using UnityEngine;

namespace Game.Tool.Battle
{
	public class EditorGetMemoryEvent : EditorEvent
	{
		public override int Type => 1;

		public Object[] Objs { get; private set; }

		public int Id { get; private set; }

		public float Profiler { get; private set; }

		public EditorGetMemoryEvent(int id, float profiler, params Object[] objs)
		{
			Id = id;
			Profiler = profiler;
			Objs = objs;
		}
	}
}
