using Game.Common.Cursor;
using UnityEngine;

namespace Game.Battle.Mouse.Cursor
{
	public class BatCursorCtrl : CursorBase<EnCursor, BatCursorCtrlHash>
	{
		public void MoveState(bool value)
		{
			if (value)
			{
				OnCursorState(EnCursor.MoveAble);
			}
			else
			{
				OnCursorState(EnCursor.MoveUnAble);
			}
		}

		public void AtkState(bool value)
		{
			if (value)
			{
				OnCursorState(EnCursor.AtkAble);
			}
			else
			{
				OnCursorState(EnCursor.AtkUnAble);
			}
		}

		protected override void OnAwake()
		{
		}

		protected override void OnStart()
		{
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnCursorState(EnCursor cursor)
		{
			if (_currState == cursor)
			{
				return;
			}
			CursorConf value = null;
			if (!_nary.TryGetValue(cursor, out value) || cursor == EnCursor.None)
			{
				if (_currState != 0)
				{
					_nary[_currState].gameObject.SetGoActive(bActive: false);
				}
				_currState = EnCursor.None;
				return;
			}
			if (_currState != 0)
			{
				_nary[_currState].gameObject.SetGoActive(bActive: false);
			}
			value.gameObject.SetGoActive(bActive: true);
			_currState = cursor;
		}

		protected override void OnFollowTarget(Transform target)
		{
			CursorConf value = null;
			if (_nary.TryGetValue(_currState, out value))
			{
				value.transform.position = target.position;
			}
		}
	}
}
