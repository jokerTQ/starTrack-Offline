using UnityEngine;

namespace Game.Gui.Component.Tutorial
{
	public class UITutorialExitBtnDepthCtrl : MonoBehaviour
	{
		private void OnEnable()
		{
			ExitBtnToTop();
		}

		private void ExitBtnToTop()
		{
			BR.GPanelMgr.TutorForceNowReturnBtnDepth(this);
		}
	}
}
