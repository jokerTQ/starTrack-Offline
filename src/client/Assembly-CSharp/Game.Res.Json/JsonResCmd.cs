using System;
using Game.Core.Res;
using UnityEngine;

namespace Game.Res.Json
{
	public class JsonResCmd : ResAgentCmd<TextAsset>
	{
		public string FileName { get; private set; }

		public Action<JsonResCmd> CBSuccess { get; set; }

		private object[] CBArgs { get; set; }

		public JsonResCmd(string folder, string name)
			: base(2, acceptFailure: false)
		{
			Init(folder, name);
		}

		public JsonResCmd(string folder, string name, int tryMaxLimit, bool acceptFailure)
			: base(tryMaxLimit, acceptFailure)
		{
			Init(folder, name);
		}

		public JsonResCmd(string path)
			: base(2, acceptFailure: false)
		{
			base.Spec = GetSpec(path);
			base.Options = ResAcquireOptions.None;
		}

		public JsonResCmd(string path, int tryMaxLimit, bool acceptFailure)
			: base(tryMaxLimit, acceptFailure)
		{
			base.Spec = GetSpec(path);
			base.Options = ResAcquireOptions.None;
		}

		public JsonResSpec GetSpec(string path)
		{
			JsonResSpec jsonResSpec = new JsonResSpec();
			jsonResSpec.SetPrefabToLoad(path);
			return jsonResSpec;
		}

		public JsonResSpec GetSpec(string folder, string name)
		{
			JsonResSpec jsonResSpec = new JsonResSpec();
			jsonResSpec.SetPrefabToLoad(folder, name);
			return jsonResSpec;
		}

		public void AddArgs(params object[] args)
		{
			CBArgs = args;
		}

		public T GetArgs<T>(int index)
		{
			return (T)CBArgs[index];
		}

		private void Init(string folder, string name)
		{
			base.Spec = GetSpec(folder, name);
			FileName = name;
			base.Options = ResAcquireOptions.None;
		}

		protected override void OnSuccess()
		{
			if (CBSuccess != null)
			{
				CBSuccess(this);
			}
		}
	}
}
