using UnityEngine;

namespace Game.Gui.Component.Common.FloatingText
{
	public class FTData
	{
		public int id;

		public string text = string.Empty;

		public Color color = Color.white;

		public int spacingTimeRatio;

		public float delay;

		public Camera camera;

		public Transform target;
	}
}
