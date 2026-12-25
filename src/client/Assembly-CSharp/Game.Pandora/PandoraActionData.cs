using System;
using Newtonsoft.Json;

namespace Game.Pandora
{
	[Serializable]
	public sealed class PandoraActionData : IComparable<PandoraActionData>
	{
		[JsonProperty("id")]
		public int id;

		[JsonProperty("action_id")]
		public int ActionId;

		[JsonProperty("sort")]
		public int sort;

		[JsonProperty("title")]
		public string title = string.Empty;

		[JsonProperty("title_type")]
		public int titleType;

		[JsonProperty("pic")]
		public string pic = string.Empty;

		[JsonProperty("pic_version")]
		public int picVersion;

		[JsonProperty("link")]
		public int link;

		[JsonProperty("link_text")]
		public string linkText = string.Empty;

		public int CompareTo(PandoraActionData comparePandoraActionData)
		{
			if (comparePandoraActionData == null)
			{
				return 1;
			}
			return sort.CompareTo(comparePandoraActionData.sort);
		}
	}
}
