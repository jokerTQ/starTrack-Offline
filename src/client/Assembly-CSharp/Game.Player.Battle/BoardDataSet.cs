using System.Collections.Generic;
using Game.Battle;
using Game.Core.Common;
using Game.Design;

namespace Game.Player.Battle
{
	public class BoardDataSet
	{
		public int BattleKind { get; private set; }

		public string AudioPath { get; private set; }

		public int LayoutID { get; private set; }

		public BoardDataSet(int battleKind)
		{
			BattleKind = battleKind;
			Dictionary<int, SceneSet> sceneSetTable = RTDesignUtil.BattleSceneForm.GetSceneSetTable(SingletonBase<PlayerBattle>.Instance.BattleSceneID);
			AudioPath = sceneSetTable[battleKind].AudioPath;
			LayoutID = sceneSetTable[battleKind].Layout;
		}
	}
}
