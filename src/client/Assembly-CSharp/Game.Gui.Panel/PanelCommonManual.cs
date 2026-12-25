using System.Collections.Generic;
using Game.Core.Gui.Panel;
using Game.Design;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelCommonManual : PanelBase
	{
		public struct RManualTextIds
		{
			public int TitleId;

			public int DescId;
		}

		private struct RManualContain
		{
			private UILabel _labDesc;

			private UILabel _labTitle;

			internal GameObject GameObj
			{
				get
				{
					if ((bool)_labDesc)
					{
						return _labDesc.gameObject;
					}
					return null;
				}
			}

			internal int LabelTotalHeight
			{
				get
				{
					if (!_labDesc)
					{
						return 0;
					}
					return _labDesc.height;
				}
			}

			internal RManualContain(GameObject objContain)
			{
				_labDesc = objContain.GetComponent<UILabel>();
				Transform child = objContain.transform.GetChild(0);
				_labTitle = child.GetComponent<UILabel>();
			}

			internal void SetText(string strTitle, string strDesc)
			{
				if ((bool)_labTitle)
				{
					_labTitle.text = strTitle;
				}
				if ((bool)_labDesc)
				{
					_labDesc.text = strDesc;
				}
			}
		}

		private const int c_grid_pic_eight = 28;

		private static readonly Vector3 _FarPos = new Vector3(0f, -200000f, 0f);

		[SerializeField]
		private GameObject mainContain;

		[SerializeField]
		private GameObject textSample;

		private RManualContain _rMain;

		private List<RManualContain> _rContainLst;

		private bool IsReady
		{
			set
			{
				if (value)
				{
					mainContain.transform.localPosition = Vector3.zero;
				}
				else
				{
					mainContain.transform.localPosition = _FarPos;
				}
			}
		}

		protected override void OnPanelAwake()
		{
			if (!textSample)
			{
				throw new UnityException("PREFAB 的 textSample 主要物件索引遺失 !");
			}
			if ((bool)mainContain)
			{
				IsReady = false;
			}
			_rContainLst = new List<RManualContain>(1);
			_rContainLst.Add(new RManualContain(textSample));
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			if ((bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.PushReturnEvent(LeaveCommReturn, this);
			}
		}

		protected override void OnPanelDisable()
		{
			if (_rContainLst.Count <= 1)
			{
				return;
			}
			for (int num = _rContainLst.Count - 1; num >= 1; num--)
			{
				GameObject gameObj = _rContainLst[num].GameObj;
				if ((bool)gameObj)
				{
					Object.DestroyImmediate(gameObj);
				}
				_rContainLst.RemoveAt(num);
			}
		}

		protected override void OnPanelDestroy()
		{
		}

		private void LeaveCommReturn()
		{
			if ((bool)BR.GCorePanelMgr)
			{
				BR.GCorePanelMgr.RemovePanel("panel_common_manual");
			}
		}

		private void subSetOneContain(int iShowIdx, int iTitleId, int iDescId)
		{
			RManualContain item;
			if (iShowIdx > _rContainLst.Count - 1)
			{
				RManualContain rManualContain = _rContainLst[_rContainLst.Count - 1];
				Transform transform = rManualContain.GameObj.transform;
				Vector3 localPosition = transform.localPosition;
				localPosition.y -= _rContainLst[iShowIdx - 1].LabelTotalHeight + 28;
				GameObject gameObject = Object.Instantiate(rManualContain.GameObj) as GameObject;
				gameObject.transform.parent = rManualContain.GameObj.transform.parent;
				gameObject.transform.localPosition = localPosition;
				gameObject.transform.localScale = Vector3.one;
				item = new RManualContain(gameObject);
				_rContainLst.Add(item);
				gameObject.name = textSample.name + _rContainLst.Count;
			}
			else
			{
				item = _rContainLst[iShowIdx];
			}
			string text = RTDesignUtil.TextForm.GetText(iTitleId);
			string text2 = RTDesignUtil.TextForm.GetText(iDescId);
			item.SetText(text, text2);
		}

		public void SetManualTexts(int iTitleDesignId, int iDescDesignId, params int[] aryIds)
		{
			if (!BR.GRTDesignMgr || RTDesignUtil.TextForm == null)
			{
				return;
			}
			int num = 0;
			subSetOneContain(num, iTitleDesignId, iDescDesignId);
			if (aryIds != null && aryIds.Length > 1)
			{
				for (int i = 0; i < aryIds.Length && i + 1 <= aryIds.Length - 1; i += 2)
				{
					num++;
					subSetOneContain(num, aryIds[i], aryIds[i + 1]);
				}
			}
			IsReady = true;
		}
	}
}
