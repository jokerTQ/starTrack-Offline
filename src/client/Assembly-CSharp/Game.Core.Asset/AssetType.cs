using System;
using UnityEngine;

namespace Game.Core.Asset
{
	public static class AssetType
	{
		public static readonly Type ANIMATION_CLIP = typeof(AnimationClip);

		public static readonly Type ANIMATOR_CONTROLLER = typeof(RuntimeAnimatorController);

		public static readonly Type AUDIO_CLIP = typeof(AudioClip);

		public static readonly Type MATERIAL = typeof(Material);

		public static readonly Type PREFAB = typeof(GameObject);

		public static readonly Type SCRIPTABLE_OBJECT = typeof(ScriptableObject);

		public static readonly Type TEXT = typeof(string);

		public static readonly Type TEXT_ASSET = typeof(TextAsset);

		public static readonly Type TEXTURE = typeof(Texture);

		public static readonly Type TEXTURE_2D = typeof(Texture2D);
	}
}
