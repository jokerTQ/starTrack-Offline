using UnityEngine;

namespace Game.Gui.Component.Tips
{
	public class TipsArgs
	{
		public string Text { get; set; }

		public GameObject Anchor { get; set; }

		public Vector3 AnchorV3 => (!Anchor) ? Vector3.zero : Anchor.transform.position;
	}
}
