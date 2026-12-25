using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using TitanUtil;

namespace Game.Player.Currency
{
	[JsonObject(MemberSerialization.OptIn)]
	public class TableIncentive
	{
		[JsonProperty("uid")]
		private string _uid;

		[JsonProperty("group")]
		private string _group;

		[JsonProperty("type")]
		private int _type;

		[JsonProperty("purchase")]
		private long _purchase;

		[JsonProperty("period")]
		private long[] _period;

		[JsonProperty("mailID")]
		private int _mailID;

		public string ID => _group;

		public int Type => _type;

		public long Purchase => _purchase;

		public long[] Period => _period;

		public int MailID => _mailID;

		public override string ToString()
		{
			string text = string.Join(",", Array.ConvertAll(_period, (long x) => x.ToString()));
			string format = "\nuid= {0}, \ngroup = {1}, \ntype = {2}, \npurchase = {3}, \nperiod = [{4}], \nmailID = {5}";
			return string.Format(format, _uid, _group, _type, _purchase, text, _mailID);
		}

		[OnError]
		private void OnJsonError(StreamingContext context, ErrorContext errorContext)
		{
			Log.Error("{0}", errorContext.Error.ToString());
		}
	}
}
