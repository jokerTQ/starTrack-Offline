using System.Collections.Generic;
using Game.Utility;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public static class UIEventDelegationExtension
	{
		public static EventDelegate AddOnClickEvent(this UIButton cBtn, EventDelegate.Callback act)
		{
			if (!cBtn)
			{
				if (BR.GDeveLog)
				{
					Debug.LogWarning($"{GlobalFunc.GetTraceMethodName(5)} 呼叫要注入EventDeletate的主要目標UIButton不存在");
				}
				return null;
			}
			return EventDelegate.Add(cBtn.onClick, act);
		}

		public static EventDelegate AddEvent(this UIInput cInput, E_DelegateType eType, EventDelegate.Callback act)
		{
			if (!cInput)
			{
				if (BR.GDeveLog)
				{
					Debug.LogWarning($"{GlobalFunc.GetTraceMethodName(5)} 呼叫要注入EventDeletate的主要目標UIInput不存在");
				}
				return null;
			}
			List<EventDelegate> list = null;
			switch (eType)
			{
			case E_DelegateType.OnSubmit:
				list = cInput.onSubmit;
				break;
			case E_DelegateType.OnChange:
				list = cInput.onChange;
				break;
			}
			return EventDelegate.Add(list, act);
		}
	}
}
