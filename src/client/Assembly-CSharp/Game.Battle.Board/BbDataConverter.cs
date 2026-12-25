using System.Collections.Generic;
using Game.Battle.Board.Data;
using Game.Common;
using Game.Core.Common;
using Game.Player.Battle;
using TitanUtil;

namespace Game.Battle.Board
{
	public class BbDataConverter
	{
		private BbData BbData { get; set; }

		private int LayoutID => SingletonBase<PlayerBattle>.Instance.BattlePacket.BoardData.LayoutID;

		public List<DeploymentInfo> ObstacleInfos { get; private set; }

		public List<DeploymentInfo> VictoryInfos { get; private set; }

		public BbDataConverter(BbData bbData)
		{
			BbData = bbData;
			ObstacleInfos = GetDeploymentInfosByLayerKind(BbLayerKind.Obstacles);
			VictoryInfos = GetDeploymentInfosByLayerKind(BbLayerKind.Victory);
		}

		public DeploymentInfo GetRoleDeploymentInfo(int orderID)
		{
			Dictionary<int, DeploymentInfo> deploymentInfos = SingletonBase<PlayerBattle>.Instance.BattlePacket.DeploymentInfos;
			DeploymentInfo value = null;
			if (!deploymentInfos.TryGetValue(orderID, out value))
			{
				Log.Error("None OrderID in DeploymentInfos : {0}", orderID);
				return null;
			}
			return value;
		}

		private List<DeploymentInfo> GetDeploymentInfosByLayerKind(BbLayerKind kind)
		{
			BbLayoutData bbLayoutData = BbData.layouts[LayoutID];
			if (!bbLayoutData.layers.ContainsKey(kind))
			{
				return new List<DeploymentInfo>(0);
			}
			return CreateDeploymentInfos(kind, bbLayoutData.layers[kind][0]);
		}

		private List<DeploymentInfo> CreateDeploymentInfos(BbLayerKind kind, int layerID)
		{
			List<DeploymentInfo> list = new List<DeploymentInfo>();
			BbLayerData layer = BbData.GetLayer(LayoutID, kind, layerID);
			if (layer == null)
			{
				LogBbLayerData(kind, layerID);
				return list;
			}
			for (int i = 0; i < layer.rects.Count; i++)
			{
				list.Add(new DeploymentInfo(layer.rects[i]));
				if (list[i].Center == null)
				{
					LogDeploymentInfo(kind, layerID, i);
				}
			}
			return list;
		}

		private void LogBbLayerData(BbLayerKind kind, int layerID)
		{
			Log.Error("BbData LayoutID[{0}] {1} layerID[{2}] is Null", LayoutID, kind, layerID);
		}

		private void LogDeploymentInfo(BbLayerKind kind, int layerID, int index)
		{
			Log.Error("BbData LayoutID[{0}] {1} layerID[{2}] of index[{3}] Convert fail", LayoutID, kind, layerID, index);
		}
	}
}
