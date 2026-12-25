using System;
using System.Collections.Generic;
using System.Reflection;
using Game.Core.Util;

namespace Game.Player.Dungeon.Handler
{
	public class RpcHandleFactory
	{
		private Dictionary<int, IRpcHandler> _caches = new Dictionary<int, IRpcHandler>();

		public void Init()
		{
			BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy;
			List<FieldAttributeInfo> fieldAttributes = ReflectionUtil.GetFieldAttributes<DungeonRpcHandleAttribute>(typeof(DungeonRpcReplyCmd), flags);
			for (int i = 0; i < fieldAttributes.Count; i++)
			{
				FieldAttributeInfo fieldAttributeInfo = fieldAttributes[i];
				DungeonRpcHandleAttribute dungeonRpcHandleAttribute = (DungeonRpcHandleAttribute)fieldAttributeInfo.Attr;
				if (dungeonRpcHandleAttribute != null)
				{
					Type handlerType = dungeonRpcHandleAttribute.HandlerType;
					IRpcHandler value = (IRpcHandler)Activator.CreateInstance(handlerType);
					int key = (int)fieldAttributeInfo.Field.GetValue(null);
					if (!_caches.ContainsKey(key))
					{
						_caches.Add(key, value);
					}
				}
			}
			fieldAttributes.Clear();
		}

		public IRpcHandler GetHandler(int handlerId)
		{
			if (!_caches.ContainsKey(handlerId))
			{
				return DefaultHandler.Handler;
			}
			return _caches[handlerId];
		}
	}
}
