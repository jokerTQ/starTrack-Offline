using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using TitanUtil;

namespace Game.Player.Currency
{
	[JsonObject(MemberSerialization.OptIn)]
	public class Currency
	{
		[JsonProperty("type")]
		private CurrencyType _type;

		[JsonProperty("amount_r")]
		private long _amountR;

		[JsonProperty("amount_v")]
		private long _amountV;

		private BoxedType<long> _boxedAmountCash;

		private BoxedType<long> _boxedAmountFree;

		public CurrencyType Type => _type;

		public long Balance => AmountCash + AmountFree;

		public long AmountCash => _boxedAmountCash.Value;

		public long AmountFree => _boxedAmountFree.Value;

		[OnDeserialized]
		private void OnDeserializedMethod(StreamingContext context)
		{
			_boxedAmountCash = new BoxedType<long>(_amountR);
			_amountR = 0L;
			_boxedAmountFree = new BoxedType<long>(_amountV);
			_amountV = 0L;
		}

		[OnError]
		private void OnJsonError(StreamingContext context, ErrorContext errorContext)
		{
			Log.Error("{0}", errorContext.Error.ToString());
		}
	}
}
