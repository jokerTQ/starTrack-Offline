using Game.Core.Common;
using Game.Core.Scene;
using Game.Player.Dungeon;

namespace Game.Scene
{
	public class SceneDungeonBetween : MainSceneBase
	{
		protected override void OnSceneAwake()
		{
		}

		protected override void OnSceneStart()
		{
			SingletonBase<PlayerDungeon>.Instance.ChangeStageInfo();
			SingletonBase<SceneManager>.Instance.SwitchScene("dungeon2", showLoading: true, 1f);
		}

		protected override void OnSceneUpdate()
		{
		}

		protected override void OnSceneEnabled()
		{
		}

		protected override void OnSceneDisabled()
		{
		}

		protected override void OnSceneDestroy()
		{
		}

		protected override void OnSceneSwitched()
		{
		}
	}
}
