using Game.Gui.Component.Common;
using UnityEngine;

namespace Dungeon2
{
	public class PlaneInputer : UIClickBase
	{
		public delegate void ClickedFunction(Vector3 pos);

		private int _size;

		public ClickedFunction LeftClick { get; set; }

		public ClickedFunction RightClick { get; set; }

		public ClickedFunction MiddleClick { get; set; }

		public ClickedFunction LeftPress { get; set; }

		public Camera InputCamera { get; set; }

		public int Size
		{
			get
			{
				return _size;
			}
			set
			{
				_size = value;
				base.transform.localScale = new Vector3(value * 2 + 1, value * 2 + 1, 0f);
			}
		}

		protected override void OnLeftClick(bool isHeavy)
		{
			if (LeftClick != null)
			{
				LeftClick(GetMouseOnBoardPosition());
			}
		}

		protected override void OnRightClick(bool isHeavy)
		{
			if (RightClick != null)
			{
				RightClick(GetMouseOnBoardPosition());
			}
		}

		protected override void OnMiddleClick(bool isHeavy)
		{
			if (MiddleClick != null)
			{
				MiddleClick(GetMouseOnBoardPosition());
			}
		}

		protected new void OnPress(bool status)
		{
			if (Input.GetMouseButton(0) && status)
			{
				if (!IsInvoking("OnLeftPress"))
				{
					InvokeRepeating("OnLeftPress", 0.1f, 0.4f);
				}
			}
			else
			{
				CancelInvoke("OnLeftPress");
			}
		}

		private void OnLeftPress()
		{
			LeftPress(GetMouseOnBoardPosition());
		}

		protected void OnDisable()
		{
			CancelInvoke("OnLeftPress");
		}

		public void SetActive(bool value)
		{
			base.gameObject.SetActive(value);
		}

		private Vector3 GetMouseOnBoardPosition()
		{
			Ray ray = InputCamera.ScreenPointToRay(Input.mousePosition);
			Vector3 result = Vector3.zero;
			if (Physics.Raycast(ray, out var hitInfo, 100f, 1 << base.gameObject.layer))
			{
				Vector3 point = hitInfo.point;
				result = point - base.transform.position;
				if ((bool)hitInfo.collider && hitInfo.collider.gameObject.layer != base.gameObject.layer)
				{
					Debug.Log($"GetMouseOnBoardPosition layer is not expected name{hitInfo.collider.gameObject.name} layer{hitInfo.collider.gameObject.layer}");
				}
			}
			return result;
		}
	}
}
