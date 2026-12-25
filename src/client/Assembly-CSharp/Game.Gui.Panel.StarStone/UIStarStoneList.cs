using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Gui.Panel.StarPlate;
using Game.Gui.UIBasse;
using Game.Player.StarPlate;
using Game.Player.StarStone;
using UnityEngine;

namespace Game.Gui.Panel.StarStone
{
	public class UIStarStoneList : UICustomListBase
	{
		public int nowSelectSocketNum;

		[SerializeField]
		private GameObject _takeOutStoneBtn;

		[SerializeField]
		private GameObject _strengthenStoneBtn;

		[SerializeField]
		private GameObject _insertStoneBtn;

		[SerializeField]
		protected GameObject _closeBtn;

		private int SHOW_STONE_COUNT_MAX = 10;

		private StarStoneData _nowSelectStarStone;

		private void Awake()
		{
			UIEventListener.Get(_takeOutStoneBtn).onClick = OnTakeOutStoneClick;
			UIEventListener.Get(_strengthenStoneBtn).onClick = OnStrengthenClick;
			UIEventListener.Get(_insertStoneBtn).onClick = InsertStarStone;
			UIEventListener.Get(_takeOutStoneBtn).onHover = OnTakeOutButtonHover;
			UIEventListener.Get(_closeBtn).onClick = Close;
		}

		protected override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			UIStarStoneSlot component = scrollViewItem.transform.GetComponent<UIStarStoneSlot>();
			component.ShowData(idx, this);
		}

		public void ClosePanel()
		{
			base.gameObject.SetGoActive(bActive: false);
			PanelStarPlate.GetPanel().ShowStoneChangeRoleAttrPreview(string.Empty, -1, hoverState: false);
		}

		public void OpenPanel(int selectSocketNum)
		{
			base.gameObject.SetActive(value: true);
			nowSelectSocketNum = selectSocketNum;
			string socketStoneUID = PanelStarPlate.GetPanel().GetNowStarPlateData().GetSocketStoneUID(nowSelectSocketNum);
			ChangeButtonEffect(_takeOutStoneBtn, !string.IsNullOrEmpty(socketStoneUID));
			ChangeButtonEffect(_strengthenStoneBtn, !string.IsNullOrEmpty(socketStoneUID));
			ChangeButtonEffect(_insertStoneBtn, active: false);
			ShowData(SingletonBase<PlayerStarStone>.Instance.GetFreeStarStoneCount(), SHOW_STONE_COUNT_MAX);
		}

		public void SetNowSelectStarStone(StarStoneData nowSelectStarStone, bool canInsert)
		{
			_nowSelectStarStone = nowSelectStarStone;
			ChangeButtonEffect(_takeOutStoneBtn, active: false);
			ChangeButtonEffect(_strengthenStoneBtn, active: false);
			ChangeButtonEffect(_insertStoneBtn, canInsert);
		}

		private void OnTakeOutStoneClick(GameObject go)
		{
			SingletonBase<PlayerStarStone>.Instance.TakeOutStarStone(nowSelectSocketNum, PanelStarPlate.GetPanel().GetNowStarPlateData().GetSocketStoneUID(nowSelectSocketNum));
		}

		private void OnStrengthenClick(GameObject go)
		{
			PanelStarPlate.GetPanel().OpenStarStoneStrengthenPanel(PanelStarPlate.GetPanel().GetNowStarPlateData().GetSocketStoneUID(nowSelectSocketNum));
		}

		public virtual void Close(GameObject go)
		{
			base.gameObject.SetGoActive(bActive: false);
		}

		private void InsertStarStone(GameObject go)
		{
			if (_nowSelectStarStone != null)
			{
				StarPlateData nowStarPlateData = PanelStarPlate.GetPanel().GetNowStarPlateData();
				string socketStoneUID = nowStarPlateData.GetSocketStoneUID(nowSelectSocketNum);
				if (!string.IsNullOrEmpty(socketStoneUID))
				{
					SingletonBase<PlayerStarStone>.Instance.TakeOutStarStone(nowSelectSocketNum, socketStoneUID);
				}
				SingletonBase<PlayerStarStone>.Instance.InsertStarStone(nowStarPlateData.roleGroupID, nowStarPlateData.roleUID, nowSelectSocketNum, _nowSelectStarStone.starStoneUid);
			}
		}

		private void OnTakeOutButtonHover(GameObject go, bool state)
		{
			PanelStarPlate.GetPanel().ShowStoneChangeRoleAttrPreview(string.Empty, nowSelectSocketNum, state);
		}

		private void ChangeButtonEffect(GameObject btn, bool active)
		{
			btn.GetComponent<UIButtonActiveEffect>().SetGoActiveEffect(active);
		}
	}
}
