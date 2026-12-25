using Game.Res.Common;
using UnityEngine;

namespace Game.Res.Character
{
	public sealed class CharHardpointConf : HardpointConfBase
	{
		[SerializeField]
		private string _hpBoneRootName;

		[SerializeField]
		private string _hpCameraFocusName;

		[SerializeField]
		private string _hpTopName;

		public string HpBoneRootName => _hpBoneRootName;

		public string HpCameraFocusName => _hpCameraFocusName;

		public string HpTopName => _hpTopName;
	}
}
