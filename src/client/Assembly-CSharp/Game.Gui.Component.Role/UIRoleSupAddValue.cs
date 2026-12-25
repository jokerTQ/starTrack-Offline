using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleSupAddValue : MonoBehaviour
	{
		private const float _close_time = 3f;

		[SerializeField]
		private UILabel _labelAddValue;

		[SerializeField]
		private TweenPosition _tweenPos;

		[SerializeField]
		private TweenAlpha _tweenAlpha;

		private SupAddValue _valueType;

		private string _strValueType = "HP ";

		private int _addValue;

		private Vector3 _originPos;

		private Color _color;

		public float tweenDelayTime;

		public SupAddValue ValueType
		{
			get
			{
				return _valueType;
			}
			set
			{
				_valueType = value;
			}
		}

		public string StrValueType
		{
			get
			{
				return _strValueType;
			}
			set
			{
				_strValueType = value;
			}
		}

		public int AddValue
		{
			get
			{
				return _addValue;
			}
			set
			{
				_addValue = value;
			}
		}

		public void Init()
		{
			_originPos = base.gameObject.transform.localPosition;
			_color = _labelAddValue.color;
			_color.a = 0f;
			_labelAddValue.color = _color;
		}

		public void Show(int newValue)
		{
			if (AddValue != newValue)
			{
				Color white = Color.white;
				string empty = string.Empty;
				white = CheckLabelColor(AddValue, newValue);
				empty = CheckLabelText(AddValue, newValue);
				AddValue = newValue;
				_labelAddValue.color = white;
				_labelAddValue.text = empty;
				Reset();
				base.gameObject.SetGoActive(bActive: true);
				CancelInvoke();
				Invoke("TweenPlay", tweenDelayTime);
			}
		}

		public void Reset()
		{
			base.gameObject.transform.localPosition = _originPos;
			if (_tweenPos != null)
			{
				_tweenPos.Stop();
			}
			if (_tweenAlpha != null)
			{
				_tweenAlpha.Stop();
			}
			_color = _labelAddValue.color;
			_color.a = 0f;
			_labelAddValue.color = _color;
		}

		private Color CheckLabelColor(int nowValue, int newValue)
		{
			Color result = ((newValue > nowValue) ? Color.green : ((newValue >= nowValue) ? Color.white : Color.red));
			result.a = 0f;
			return result;
		}

		private string CheckLabelText(int nowValue, int newValue)
		{
			if (newValue > nowValue)
			{
				return StrValueType + "+" + Mathf.Abs(newValue - AddValue);
			}
			return StrValueType + "-" + Mathf.Abs(newValue - AddValue);
		}

		private void TweenPlay()
		{
			if (_tweenPos != null)
			{
				_tweenPos.ResetToBeginning();
				_tweenPos.PlayForward();
			}
			if (_tweenAlpha != null)
			{
				_tweenAlpha.ResetToBeginning();
				_tweenAlpha.PlayForward();
			}
		}
	}
}
