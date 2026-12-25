namespace Game.Core.Scene.Module
{
	public interface ISceneHandler
	{
		void Initial(SceneBase scene, params object[] args);

		void OnBaseAwake();

		void OnBaseStart();

		void OnBaseUpdate();

		void OnBaseSwitched();

		void OnBaseEnabled();

		void OnBaseDisabled();

		void OnBaseDestroy();

		void OnBasePreload();

		void OnBaseUnload();
	}
}
