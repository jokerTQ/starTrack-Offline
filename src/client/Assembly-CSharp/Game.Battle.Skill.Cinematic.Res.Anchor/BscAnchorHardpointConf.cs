using Game.Res.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Res.Anchor
{
	public sealed class BscAnchorHardpointConf : HardpointConfBase
	{
		[SerializeField]
		private string _hpRootName;

		[SerializeField]
		private string _hpAimpointName;

		[SerializeField]
		private string _hpChainCurrentName;

		[SerializeField]
		private string _hpChainOriginName;

		public string HpRootName => _hpRootName;

		public string HpAimpointName => _hpAimpointName;

		public string HpChainCurrentName => _hpChainCurrentName;

		public string HpChainOriginName => _hpChainOriginName;
	}
}
