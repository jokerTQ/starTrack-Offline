using Game.Core.Res;

namespace Game.Res.Camera
{
	public class CameraResCmd : ResAgentCmd<CameraRes>
	{
		public CameraResCmd(string modelPath, string controllerPath)
			: base(2, acceptFailure: false)
		{
			base.Spec = GetSpec(modelPath, controllerPath);
			base.Options = ResAcquireOptions.None;
		}

		public CameraResCmd(string modelPath, string controllerPath, int tryMaxLimit, bool acceptFailure)
			: base(tryMaxLimit, acceptFailure)
		{
			base.Spec = GetSpec(modelPath, controllerPath);
			base.Options = ResAcquireOptions.None;
		}

		public CameraResSpec GetSpec(string modelPath, string controllerPath)
		{
			CameraResSpec cameraResSpec = new CameraResSpec();
			cameraResSpec.SetPrefabToLoad(modelPath);
			cameraResSpec.SetAnimCtrlToLoad(controllerPath);
			cameraResSpec.DefaultAnimCtrlUri = cameraResSpec.AnimCtrlUri;
			cameraResSpec.DefaultPrefabUri = cameraResSpec.PrefabUri;
			return cameraResSpec;
		}

		protected override void OnSuccess()
		{
		}
	}
}
