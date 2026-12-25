using Game.Common;
using UnityEngine;

namespace Game.Gui.Component.Redeem
{
	public class UISystem : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btnChangeServer;

		private void Awake()
		{
			EventDelegate.Add(_btnChangeServer.onClick, InputConfirm);
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void InputConfirm()
		{
			BR.GSceneMgr.ShowConfirmCacelMsg(200004624, ResetConfirm, null);
		}

		private void ResetConfirm(UnitSettingOption[] settingOption)
		{
			CommonUtil.RestartGame();
		}
	}
}
