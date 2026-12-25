using System;
using System.Reflection;

namespace Game.Core.Util
{
	public struct FieldAttributeInfo
	{
		public FieldInfo Field;

		public Attribute Attr;

		public FieldAttributeInfo(FieldInfo field, Attribute attr)
		{
			Field = field;
			Attr = attr;
		}
	}
}
