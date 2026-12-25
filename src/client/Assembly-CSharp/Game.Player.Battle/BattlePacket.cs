using System.Collections.Generic;
using Game.Common;
using Game.Design;

namespace Game.Player.Battle
{
	public class BattlePacket
	{
		private int _mobGroupId;

		private string _cameraClip = CameraInClipDefine.GetDefine(0);

		public Dictionary<int, DeploymentInfo> DeploymentInfos { get; set; }

		public BoardDataSet BoardData { get; set; }

		public int MobGroupID
		{
			get
			{
				return _mobGroupId;
			}
			set
			{
				_mobGroupId = value;
				if (RTDesignUtil.MobGroupForm.HasRow(_mobGroupId))
				{
					R_DesignMobGroupRow row = RTDesignUtil.MobGroupForm.GetRow(_mobGroupId);
					CloseAiMode = row.CloseAiMode;
					NotShowVictory = row.NotShowVictory;
					NotShowLoading = row.NotShowLoading;
					_cameraClip = CameraInClipDefine.GetDefine(row.CameraIn);
				}
				else
				{
					_cameraClip = CameraInClipDefine.GetDefine(0);
					NotShowVictory = false;
					NotShowLoading = false;
				}
			}
		}

		public bool IsContinue { get; set; }

		public bool CloseAiMode { get; set; }

		public bool NotShowVictory { get; set; }

		public bool NotShowLoading { get; set; }

		public EnCombatState CombteState { get; set; }

		public string CameraClip => _cameraClip;

		public List<int> RolesID { get; set; }

		public BattlePacket()
		{
			RolesID = new List<int>();
		}
	}
}
