using System.Collections.Generic;
using UnityEngine;

namespace Game.Asset.Build
{
	public class FxSharedResUseState : MonoBehaviour
	{
		public Texture defaultTexture;

		public List<Object> textureList = new List<Object>();

		public List<int> textureUseCountList = new List<int>();

		public List<Object> matList = new List<Object>();

		public List<int> matUseCountList = new List<int>();
	}
}
