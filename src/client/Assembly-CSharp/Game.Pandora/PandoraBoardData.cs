using System;
using Newtonsoft.Json;

namespace Game.Pandora
{
	[Serializable]
	public sealed class PandoraBoardData : IComparable<PandoraBoardData>
	{
		[JsonProperty("id")]
		public int id;

		[JsonProperty("board_id")]
		public int boardId;

		[JsonProperty("sort")]
		public int sort;

		[JsonProperty("title")]
		public string title = string.Empty;

		[JsonProperty("title_type")]
		public int titleType;

		[JsonProperty("content")]
		public string content = string.Empty;

		public int CompareTo(PandoraBoardData comparePandoraBoardData)
		{
			if (comparePandoraBoardData == null)
			{
				return 1;
			}
			return sort.CompareTo(comparePandoraBoardData.sort);
		}
	}
}
