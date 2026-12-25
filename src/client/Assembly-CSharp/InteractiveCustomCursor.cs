using UnityEngine;

public class InteractiveCustomCursor : UIWidgetContainer
{
	[SerializeField]
	private Texture2D _hover;

	[SerializeField]
	private Texture2D _press;

	protected virtual void OnHover(bool isOver)
	{
		if (isOver && _hover != null)
		{
			Cursor.SetCursor(_hover, Vector2.zero, CursorMode.Auto);
		}
		else
		{
			Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
		}
	}

	protected virtual void OnPress(bool isPressed)
	{
		if (UICamera.currentTouch == null)
		{
			return;
		}
		if (isPressed && _press != null)
		{
			Cursor.SetCursor(_press, Vector2.zero, CursorMode.Auto);
		}
		else if (UICamera.currentTouch.current == base.gameObject)
		{
			if (UICamera.currentScheme == UICamera.ControlScheme.Controller && _hover != null)
			{
				Cursor.SetCursor(_hover, Vector2.zero, CursorMode.Auto);
			}
			else if (UICamera.currentScheme == UICamera.ControlScheme.Mouse && UICamera.hoveredObject == base.gameObject && _hover != null)
			{
				Cursor.SetCursor(_hover, Vector2.zero, CursorMode.Auto);
			}
			else
			{
				Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
			}
		}
		else
		{
			Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
		}
	}
}
