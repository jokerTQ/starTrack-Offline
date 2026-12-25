using Game.Core.Res;

namespace Game.Res.Scene
{
	public class SceneResCmd : ResAgentCmd<SceneRes>
	{
		public SceneResCmd(string path)
			: base(2, acceptFailure: false)
		{
			base.Spec = GetSpec(path);
			base.Options = ResAcquireOptions.None;
		}

		public SceneResCmd(string path, int tryMaxLimit, bool acceptFailure)
			: base(tryMaxLimit, acceptFailure)
		{
			base.Spec = GetSpec(path);
			base.Options = ResAcquireOptions.None;
		}

		public SceneResSpec GetSpec(string path)
		{
			SceneResSpec sceneResSpec = new SceneResSpec();
			sceneResSpec.SetPrefabToLoad(path);
			return sceneResSpec;
		}

		protected override void OnSuccess()
		{
		}
	}
}
