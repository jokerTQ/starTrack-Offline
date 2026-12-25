using System;
using Game.Core.Extension;
using Game.Core.Res;
using UnityEngine;

namespace Dungeon2
{
	public class TextResCmd : ResAgentCmd<TextAsset>
	{
		public string FileName { get; private set; }

		public Action<string> OnFinish { get; private set; }

		public TextResCmd(string folder, string name, Action<string> onFinish = null)
			: base(3, acceptFailure: false)
		{
			FileName = name;
			base.Options = ResAcquireOptions.None;
			base.Spec = GetSpec(folder);
			OnFinish = onFinish;
		}

		public TextResSpec GetSpec(string path)
		{
			TextResSpec textResSpec = new TextResSpec();
			textResSpec.SetPrefabToLoad(path, FileName);
			return textResSpec;
		}

		protected override void OnSuccess()
		{
			OnFinish.SafeInvoke(base.Res.text);
		}
	}
}
