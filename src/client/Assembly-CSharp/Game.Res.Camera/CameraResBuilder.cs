using Game.Core.Res;
using UnityEngine;

namespace Game.Res.Camera
{
	public class CameraResBuilder : SimpleModelResBuilder
	{
		public override Object Build()
		{
			CameraResSpec cameraResSpec = (CameraResSpec)base.Spec;
			GameObject gameObject = (GameObject)base.Build();
			gameObject.name = $"{(ResType)cameraResSpec.Type}({cameraResSpec.PrefabUri.FileName},{((cameraResSpec.AnimCtrlUri == null) ? string.Empty : cameraResSpec.AnimCtrlUri.FileName)})";
			return gameObject.AddComponent<CameraRes>();
		}
	}
}
