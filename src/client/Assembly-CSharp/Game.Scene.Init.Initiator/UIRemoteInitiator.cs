using System.Collections.Generic;
using Game.Gui.Component.Common.Remote;
using UnityEngine;

namespace Game.Scene.Init.Initiator
{
	public sealed class UIRemoteInitiator : InitiatorBase
	{
		[SerializeField]
		private UIRemoteGroupManager _uiRemoteGroupManager;

		public override E_InitErrLv ErrorLevel => E_InitErrLv.PASS;

		protected override IEnumerator<float> OnExecute()
		{
			yield break;
		}
	}
}
