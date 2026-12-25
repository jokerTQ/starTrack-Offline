using System;
using Newtonsoft.Json;

namespace Game.Pandora
{
	[Serializable]
	public sealed class PandoraIncentiveData : IComparable<PandoraIncentiveData>
	{
		[JsonProperty("id")]
		public int id;

		[JsonProperty("group")]
		public int group;

		[JsonProperty("title")]
		public string title = string.Empty;

		[JsonProperty("type")]
		public int type;

		[JsonProperty("purchase")]
		public int purchase;

		[JsonProperty("startTime")]
		public string startTime = string.Empty;

		[JsonProperty("endTime")]
		public string endTime = string.Empty;

		[JsonProperty("mailID")]
		public int mailID;

		[JsonProperty("pic")]
		public string pic = string.Empty;

		[JsonProperty("pic_version")]
		public int picVersion;

		public int CompareTo(PandoraIncentiveData comparePandoraIncentiveData)
		{
			if (comparePandoraIncentiveData == null)
			{
				return 1;
			}
			return id.CompareTo(comparePandoraIncentiveData.id);
		}
	}
}
