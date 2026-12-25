using System.Collections.Generic;
using UnityEngine;

namespace Agens.Stickers
{
	public class StickerPack : ScriptableObject
	{
		[SerializeField]
		[Tooltip("The Display Name of the Sticker Pack")]
		private string title;

		[Tooltip("Bundle identifier postfix. This will come after the parents app bundle identifier.")]
		[SerializeField]
		private string bundleId;

		public SigningSettings Signing;

		[SerializeField]
		private string buildNumber;

		public StickerPackIcon Icons;

		[SerializeField]
		private StickerSize size = StickerSize.Medium;

		public List<Sticker> Stickers;

		public string Title
		{
			get
			{
				if (string.IsNullOrEmpty(title))
				{
					Debug.LogWarning("Title is missing from Sticker Pack", this);
					return base.name;
				}
				return title;
			}
			set
			{
				title = value;
			}
		}

		public string BundleId
		{
			get
			{
				if (string.IsNullOrEmpty(bundleId))
				{
					Debug.LogWarning("Bundle Id is missing from Sticker Pack", this);
					return "stickers";
				}
				return bundleId;
			}
			set
			{
				bundleId = value;
			}
		}

		public string BuildNumber
		{
			get
			{
				if (string.IsNullOrEmpty(buildNumber))
				{
					Debug.LogWarning("Build Number is missing from Sticker Pack", this);
					return "1.0";
				}
				return buildNumber;
			}
			set
			{
				buildNumber = value;
			}
		}

		public StickerSize Size
		{
			get
			{
				return size;
			}
			set
			{
				size = value;
			}
		}
	}
}
