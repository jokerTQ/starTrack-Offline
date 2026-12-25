using UnityEngine;

namespace Game.Gui.Component.BracerJournal.Common
{
	public class UIObjectTables : MonoBehaviour
	{
		[SerializeField]
		private UIPanel _uiPanel;

		public Vector2 padding = Vector2.zero;

		public UIWidget[] uiWidgets;

		public void Reposition()
		{
			Vector2 vector = new Vector2((0f - _uiPanel.width) / 2f, base.gameObject.transform.position.y);
			vector.x += padding.x;
			for (int i = 0; i < uiWidgets.Length; i++)
			{
				vector.y -= padding.y;
				UIWidget uIWidget = uiWidgets[i];
				Vector2 vector2 = CheckPivotGetPos(uIWidget);
				if (uIWidget != null)
				{
					uIWidget.transform.localPosition = new Vector3(vector.x + vector2.x, vector.y - vector2.y, uIWidget.transform.localPosition.z);
					UIWidget[] componentsInChildren = uIWidget.GetComponentsInChildren<UIWidget>();
					float num = 0f;
					for (int j = 0; j < componentsInChildren.Length; j++)
					{
						float num2 = Vector2.Distance(new Vector2(0f, uIWidget.transform.localPosition.y), new Vector2(0f, componentsInChildren[j].transform.localPosition.y));
						num = GetBiggest(num, (float)componentsInChildren[j].height + num2 - (float)uIWidget.height);
					}
					vector.y -= (float)uIWidget.height + num;
				}
			}
		}

		private void Awake()
		{
			Reposition();
		}

		private Vector2 CheckPivotGetPos(UIWidget uiWidget)
		{
			switch (uiWidget.pivot)
			{
			case UIWidget.Pivot.Bottom:
				return new Vector2(uiWidget.width / 2, uiWidget.height);
			case UIWidget.Pivot.BottomLeft:
				return new Vector2(0f, uiWidget.height);
			case UIWidget.Pivot.BottomRight:
				return new Vector2(uiWidget.width, uiWidget.height);
			case UIWidget.Pivot.Center:
				return new Vector2(uiWidget.width / 2, uiWidget.height / 2);
			case UIWidget.Pivot.Left:
				return new Vector2(0f, uiWidget.height / 2);
			case UIWidget.Pivot.Right:
				return new Vector2(uiWidget.width, uiWidget.height / 2);
			case UIWidget.Pivot.Top:
				return new Vector2(uiWidget.width / 2, 0f);
			case UIWidget.Pivot.TopLeft:
				return Vector2.zero;
			case UIWidget.Pivot.TopRight:
				return new Vector2(uiWidget.width, 0f);
			default:
				return Vector2.zero;
			}
		}

		private float GetBiggest(float Value1, float Value2)
		{
			if (Value1 > Value2)
			{
				return Value1;
			}
			return Value2;
		}
	}
}
