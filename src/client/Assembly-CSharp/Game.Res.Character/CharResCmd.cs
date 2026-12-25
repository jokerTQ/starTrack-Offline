using Game.Core.Res;

namespace Game.Res.Character
{
	public class CharResCmd : ResAgentCmd<CharRes>
	{
		public CharResCmd(string modelPath, string controllerPath, string weaponPath = "")
			: base(2, acceptFailure: false)
		{
			base.Spec = GetSpec(modelPath, controllerPath, weaponPath);
			base.Options = ResAcquireOptions.None;
		}

		public CharResCmd(string modelPath, string controllerPath, int tryMaxLimit, bool acceptFailure)
			: base(tryMaxLimit, acceptFailure)
		{
			base.Spec = GetSpec(modelPath, controllerPath, null);
			base.Options = ResAcquireOptions.None;
		}

		public CharResSpec GetSpec(string modelPath, string controllerPath, string weaponPath)
		{
			CharResSpec charResSpec = new CharResSpec();
			charResSpec.SetPrefabToLoad(modelPath);
			charResSpec.SetAnimCtrlToLoad(controllerPath);
			if (weaponPath != null && weaponPath != string.Empty)
			{
				charResSpec.SetWeaponToLoad(weaponPath);
			}
			charResSpec.DefaultPrefabUri = DefaultUris.CharPrefab;
			if (controllerPath.Contains("_bat"))
			{
				charResSpec.DefaultAnimCtrlUri = DefaultUris.BatCharAnimator;
			}
			else if (controllerPath.Contains("_adv"))
			{
				charResSpec.DefaultAnimCtrlUri = DefaultUris.DunCharAnimator;
			}
			return charResSpec;
		}

		protected override void OnSuccess()
		{
		}
	}
}
