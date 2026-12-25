using System;
using System.Collections.Generic;
using Game.Common.Button;
using Game.Gui.Component.Production.Summery.Components;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Production
{
	public class UIProductionResult : UIProductionBase
	{
		[SerializeField]
		private ConfirmBtn buttonAccept;

		[SerializeField]
		private ProductResultItem[] resultItem;

		[SerializeField]
		private GameObject bigSuccessObj;

		[SerializeField]
		private GameObject commonSuccessObj;

		[SerializeField]
		private GameObject othersSuccessObj;

		private int curDataNum;

		public void Init()
		{
			buttonAccept.Init();
			buttonAccept.AddOnClickBtnCB(CbOnCliclConfirmBtn);
		}

		public override void Show()
		{
			base.Show();
			for (int i = 0; i < curDataNum; i++)
			{
				resultItem[i].Show();
			}
		}

		public void SetContent(Dictionary<int, int> resultItemDataDic, List<bool> isBigSuccessList, int productType)
		{
			if (isBigSuccessList.Count == 0)
			{
				Log.Warn("isBigSuccessList.Count == 0");
				return;
			}
			bool flag = true;
			bool flag2 = true;
			for (int i = 0; i < isBigSuccessList.Count; i++)
			{
				if (isBigSuccessList[i])
				{
					flag2 = false;
				}
				else
				{
					flag = false;
				}
			}
			bigSuccessObj.SetGoActive(flag);
			commonSuccessObj.SetGoActive(flag2);
			othersSuccessObj.SetGoActive(!flag && !flag2);
			curDataNum = resultItemDataDic.Count;
			int num = 0;
			using (Dictionary<int, int>.Enumerator enumerator = resultItemDataDic.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (num < resultItem.Length)
					{
						resultItem[num].SetValue(enumerator.Current.Key, enumerator.Current.Value, productType);
						num++;
					}
					else
					{
						Log.Warn("itemIndex < resultItem.Length. count : " + resultItemDataDic.Count);
					}
				}
			}
		}

		public void AddOnClickConfirmBtnCB(Action callback)
		{
			buttonAccept.AddOnClickBtnCB(callback);
		}

		private void CbOnCliclConfirmBtn()
		{
			Hide();
			for (int i = 0; i < resultItem.Length; i++)
			{
				resultItem[i].Hide();
			}
		}
	}
}
