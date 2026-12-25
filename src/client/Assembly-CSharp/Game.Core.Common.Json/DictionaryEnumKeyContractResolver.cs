using System;
using Newtonsoft.Json.Serialization;

namespace Game.Core.Common.Json
{
	public sealed class DictionaryEnumKeyContractResolver : DefaultContractResolver
	{
		protected override JsonDictionaryContract CreateDictionaryContract(System.Type objectType)
		{
			JsonDictionaryContract jsonDictionaryContract = base.CreateDictionaryContract(objectType);
			System.Type keyType = jsonDictionaryContract.DictionaryKeyType;
			if (keyType.BaseType == typeof(Enum))
			{
				jsonDictionaryContract.PropertyNameResolver = (string propertyName) => ((int)Enum.Parse(keyType, propertyName)).ToString();
			}
			return jsonDictionaryContract;
		}
	}
}
