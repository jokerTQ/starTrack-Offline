using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Console.Battle
{
	public class UISelectMobMenu : MonoBehaviour
	{
		[SerializeField]
		private UIMobMenu _mobMenu;

		[SerializeField]
		private UIMobJoin _joinMenu;

		[SerializeField]
		private UIButton _okBtn;

		[SerializeField]
		private UISprite _fullSprite;

		public BattleConsoleData BCData { get; set; }

		public Action<Mode> OnModeSelect { get; set; }

		public void OnOkCb()
		{
			if (BCData.JoinIds.Count >= 0)
			{
				OnModeSelect.SafeInvoke(Mode.Ok);
			}
		}

		public void OnCancelCb()
		{
			OnModeSelect.SafeInvoke(Mode.Cancel);
		}

		private void OnEnable()
		{
			_mobMenu.BCData = BCData;
			_mobMenu.UpdateMenu();
			_mobMenu.OnAddMob = OnAddMob;
			_joinMenu.BCData = BCData;
			_joinMenu.UpdateMenu();
		}

		private void Update()
		{
			_okBtn.isEnabled = BCData.JoinIds.Count >= 1;
			_fullSprite.enabled = BCData.JoinIds.Count >= 8;
		}

		private void OnAddMob()
		{
			_joinMenu.UpdateMenu();
		}
	}
}
