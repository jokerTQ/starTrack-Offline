using System.Collections.Generic;
using System.Text;
using Game.Core.Asset;

namespace Game.Core.Res
{
	public abstract class SimpleModelResSpecBase : ResSpecBase
	{
		public AssetUri PrefabUri { get; protected set; }

		public AssetUri AnimCtrlUri { get; protected set; }

		public AssetUri DefaultPrefabUri { get; set; }

		public AssetUri DefaultAnimCtrlUri { get; set; }

		public SimpleModelResSpecBase()
		{
			PrefabUri = null;
			AnimCtrlUri = null;
		}

		public override string GetUid()
		{
			IList<AssetUri> uris = GetUris();
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < uris.Count; i++)
			{
				string format = ((i != 0) ? ",{0}" : "{0}");
				stringBuilder.AppendFormat(format, uris[i].ToString());
			}
			return stringBuilder.ToString();
		}

		public override IList<AssetUri> GetUris()
		{
			List<AssetUri> list = new List<AssetUri>();
			PrefabUri.Default = DefaultPrefabUri;
			list.Add(PrefabUri);
			if (AnimCtrlUri != null)
			{
				AnimCtrlUri.Default = DefaultAnimCtrlUri;
				list.Add(AnimCtrlUri);
			}
			return list;
		}

		public override ResBuilderBase GetBuilder()
		{
			return new SimpleModelResBuilder();
		}

		public override ResTrackerType GetTrackerType()
		{
			return ResTrackerType.TrackUntilGameObjectDestroyed;
		}

		public virtual void SetDefaultPrefabPath(AssetUri defaultUri)
		{
			DefaultPrefabUri = defaultUri;
		}

		public virtual void SetDefaultAnimCtrlPath(AssetUri defaultUri)
		{
			DefaultAnimCtrlUri = defaultUri;
		}
	}
}
