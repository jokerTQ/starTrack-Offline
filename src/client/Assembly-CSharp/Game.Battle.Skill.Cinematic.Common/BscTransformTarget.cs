using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Common
{
	public sealed class BscTransformTarget : IBscDataSerializable<BscTransformTargetData>
	{
		public string TargetUid { get; set; }

		public bool TargetHp { get; set; }

		public string TargetHpName { get; set; }

		public Vector3 TargetOffset { get; set; }

		public bool GlobalOffset { get; set; }

		public bool SphericalOffset { get; set; }

		public BscTransformTarget(BscTransformTargetData data = null)
		{
			TargetUid = ((data == null) ? string.Empty : data.TargetUid);
			TargetHp = data?.TargetHp ?? false;
			TargetHpName = ((data == null) ? string.Empty : data.TargetHpName);
			TargetOffset = data?.TargetOffset ?? Vector3.zero;
			GlobalOffset = data?.GlobalOffset ?? false;
			SphericalOffset = data?.SphericalOffset ?? false;
		}

		public BscTransformTargetData Serialize()
		{
			BscTransformTargetData bscTransformTargetData = new BscTransformTargetData();
			bscTransformTargetData.TargetUid = TargetUid;
			bscTransformTargetData.TargetHp = TargetHp;
			bscTransformTargetData.TargetHpName = TargetHpName;
			bscTransformTargetData.TargetOffset = TargetOffset;
			bscTransformTargetData.GlobalOffset = GlobalOffset;
			bscTransformTargetData.SphericalOffset = SphericalOffset;
			return bscTransformTargetData;
		}
	}
}
