using Game.Core.Extension;
using UnityEngine;

namespace Game.Console.Battle
{
	public class UIChooseBoxMask : MonoBehaviour
	{
		public ChooseData MaskData { get; set; }

		public void ResetPosition()
		{
			base.transform.position = Vector3.zero;
		}

		private void OnClick()
		{
			if (MaskData != null)
			{
				MaskData.OnChoose.SafeInvoke();
			}
		}
	}
}
