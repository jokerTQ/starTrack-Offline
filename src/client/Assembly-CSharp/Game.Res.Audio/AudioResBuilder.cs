using System.Collections.Generic;
using Game.Core.Asset;
using Game.Core.Extension;
using Game.Core.Res;
using UnityEngine;

namespace Game.Res.Audio
{
	public class AudioResBuilder : ResBuilderBase
	{
		public override Object Build()
		{
			AudioResSpec audioResSpec = (AudioResSpec)base.Spec;
			GameObject gameObject = new GameObject();
			gameObject.name = $"{(ResType)audioResSpec.Type}({audioResSpec.AudioType},{audioResSpec.DefaultClipName})";
			AudioRes orAddComponent = gameObject.GetOrAddComponent<AudioRes>();
			orAddComponent.AudioType = audioResSpec.AudioType;
			orAddComponent.PlayCtrl.AudioType = audioResSpec.AudioType;
			List<AudioClip> list = new List<AudioClip>();
			using (IEnumerator<AssetUri> enumerator = audioResSpec.IEnuClipUrisToLoad())
			{
				while (enumerator.MoveNext())
				{
					AssetUri current = enumerator.Current;
					AudioClip assetPrototype = GetAssetPrototype<AudioClip>(current);
					assetPrototype.name = current.FileName;
					if (assetPrototype.name == audioResSpec.DefaultClipName)
					{
						list.Insert(0, assetPrototype);
					}
					else
					{
						list.Add(assetPrototype);
					}
				}
			}
			orAddComponent.PlayCtrl.Clips = list.ToArray();
			return orAddComponent;
		}
	}
}
