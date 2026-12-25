using Game.Core.Extension;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Res.Anchor
{
	public sealed class BscAnchorRes : MonoBehaviour
	{
		private BscAnchorHardpointCtrl _hardpointCtrl;

		public BscAnchorHardpointCtrl HardpointCtrl
		{
			get
			{
				if (_hardpointCtrl == null)
				{
					_hardpointCtrl = base.gameObject.GetOrAddComponent<BscAnchorHardpointCtrl>();
				}
				return _hardpointCtrl;
			}
		}
	}
}
