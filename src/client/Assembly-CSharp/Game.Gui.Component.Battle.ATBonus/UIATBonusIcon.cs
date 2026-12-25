using Game.Player.Battle;
using UnityEngine;

namespace Game.Gui.Component.Battle.ATBonus
{
	public class UIATBonusIcon : MonoBehaviour
	{
		[SerializeField]
		private UISprite _icon;

		[SerializeField]
		private UILabel _num;

		[SerializeField]
		private float _speed = 0.7f;

		private Vector3 _target;

		private bool _isMove;

		public ATBonusData Data { get; private set; }

		public void Init(ATBonusData data)
		{
			Data = data;
			SetSprite(data.Icon);
			SetNum(data.Num);
		}

		public void SetPosTo(Transform target)
		{
			_target = target.transform.position;
			base.transform.position = _target;
		}

		public void MovePosTo(Transform target)
		{
			_target = target.transform.position;
			_isMove = true;
		}

		public void Activate()
		{
			if (Data != null)
			{
				SetSprite(Data.Icon);
				SetNum(Data.Num);
			}
		}

		private void Update()
		{
			OnUpdateMove();
		}

		private void OnUpdateMove()
		{
			if (_isMove)
			{
				base.transform.position = MoveTo(base.transform.position, _target, _speed);
				_isMove = !(base.transform.position == _target);
			}
		}

		private void SetNum(int value)
		{
			if ((bool)_num)
			{
				_num.text = ((value <= 0) ? string.Empty : value.ToString());
			}
		}

		private void SetSprite(string str)
		{
			if ((bool)_icon)
			{
				_icon.spriteName = ((!(str != string.Empty)) ? "NoneSprite" : str);
			}
		}

		private Vector3 MoveTo(Vector3 current, Vector3 target, float speed)
		{
			Vector3 vector = target - current;
			float num = speed * Time.deltaTime;
			float num2 = Vector3.Distance(target, current);
			if (num2 <= num || num2 == 0f)
			{
				return target;
			}
			return current + vector.normalized * num;
		}
	}
}
