namespace Game.Core.Scene
{
	public sealed class SwitchSubSceneEvent : SceneEvent
	{
		public string SourceSubScene { get; private set; }

		public SwitchSubSceneEvent(string sourceSubScene)
		{
			SourceSubScene = sourceSubScene;
		}
	}
}
