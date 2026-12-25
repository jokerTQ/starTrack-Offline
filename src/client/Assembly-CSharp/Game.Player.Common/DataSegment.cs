using System;
using System.Text;
using Game.Core.Common.Json;

namespace Game.Player.Common
{
	public sealed class DataSegment<T>
	{
		private Func<string, T> _dataDeserializer;

		private StringBuilder _SB;

		private int _miAppendCount;

		private int _dataSegmentCount;

		public bool IsRecovered { get; private set; }

		public T Data { get; set; }

		private bool IsHeaderRecovered { get; set; }

		public DataSegment()
			: this((Func<string, T>)null)
		{
		}

		public DataSegment(Func<string, T> deserializer)
		{
			_dataDeserializer = ((deserializer == null) ? new Func<string, T>(DefaultDataDeserializer) : deserializer);
			_SB = new StringBuilder();
			_dataSegmentCount = 0;
			IsHeaderRecovered = false;
			IsRecovered = false;
			Data = default(T);
		}

		~DataSegment()
		{
			_dataDeserializer = null;
			_SB = null;
		}

		public void Recover(string segment)
		{
			if (!IsHeaderRecovered)
			{
				RecoverHeader(segment);
				return;
			}
			if (!IsRecovered)
			{
				RecoverData(segment);
				return;
			}
			throw new Exception($"'{typeof(T).FullName}' is already fully recovered");
		}

		private void RecoverHeader(string segHeader)
		{
			int obj = 0;
			if (!JsonSerializationUtil.DeserializeObject(segHeader, ref obj))
			{
				throw new Exception("DataSegment<" + typeof(T).Name + ">RecoverHeader DeserializeObject ERROR");
			}
			_dataSegmentCount = obj;
			IsHeaderRecovered = true;
		}

		private void RecoverData(string segData)
		{
			_SB.Append(segData);
			if (++_miAppendCount == _dataSegmentCount)
			{
				if (_SB.ToString() != "[]")
				{
					Data = _dataDeserializer(_SB.ToString());
				}
				IsRecovered = true;
				_SB = null;
				_miAppendCount = 0;
			}
		}

		private T DefaultDataDeserializer(string serializedData)
		{
			T obj = default(T);
			JsonSerializationUtil.DeserializeObject(serializedData, ref obj);
			return obj;
		}
	}
}
