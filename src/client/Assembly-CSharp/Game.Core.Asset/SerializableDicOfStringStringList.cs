using System;
using Game.Core.Common.Serialization;

namespace Game.Core.Asset
{
	[Serializable]
	public class SerializableDicOfStringStringList : SerializableDictionaryBase<string, SerializableDoubleListOfString>
	{
	}
}
