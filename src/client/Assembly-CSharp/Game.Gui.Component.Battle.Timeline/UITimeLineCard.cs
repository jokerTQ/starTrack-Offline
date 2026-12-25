using Game.Battle.Role.Doll;
using Game.Battle.TimeLine;
using Game.Gui.Component.Battle.Common;
using UnityEngine;

namespace Game.Gui.Component.Battle.Timeline
{
	public class UITimeLineCard : UICardBase
	{
		[Range(1f, 0.1f)]
		[SerializeField]
		private float _speed = 0.7f;

		[SerializeField]
		private UISprite _tLBack;

		[SerializeField]
		private UISprite _tLIcon;

		[SerializeField]
		private UISprite _tLArt;

		[SerializeField]
		private UILabel _label;

		[SerializeField]
		private UIHelperTag _helperTag;

		[SerializeField]
		private Color _attackColor = Color.red;

		[SerializeField]
		private Color _supportColor = Color.blue;

		private UIWidget _widget;

		private Vector3 _target;

		private bool _isMove;

		private float _nextUpdate;

		public void SetData(TimeLineData data)
		{
			_data = data;
			_tLBack.spriteName = string.Format("{0}{1}", "TL_", data.Unit.UITeam);
			_tLIcon.atlas = data.Unit.Atlas;
			_tLIcon.spriteName = "icon";
			if ((data.Unit.Property.Data.isSupporter || data.Unit.Property.Data.IsHelper) && (bool)_helperTag)
			{
				_helperTag.Show();
			}
			else
			{
				_helperTag.Hide();
			}
			OnSelect();
		}

		public bool Same(TimeLineData data)
		{
			if (_data == data)
			{
				return true;
			}
			return false;
		}

		public void SetPosTo(TLHotPoint target)
		{
			if (_isMove)
			{
				_target = target.transform.position;
				_isMove = false;
			}
			base.transform.position = target.transform.position;
			base.HP = target;
			UpDataDepth();
		}

		public void SmoothMoveTo(TLHotPoint target)
		{
			_target = target.transform.position;
			_isMove = true;
			base.HP = target;
			UpDataDepth();
		}

		private void Awake()
		{
			_widget = GetComponent<UIWidget>();
			_label.alpha = (TimeLineManager.IsLog ? 1 : 0);
		}

		private void Update()
		{
			if (Time.time >= _nextUpdate)
			{
				_nextUpdate = Time.time + 0.2f;
				OnSelect();
				UpdateArt();
			}
			OnSmoothMove();
		}

		private void UpdateArt()
		{
			if (_data != null)
			{
				_tLArt.alpha = (_data.Unit.IsSpell ? 1 : 0);
			}
		}

		private void OnSelect()
		{
			if (_data != null)
			{
				_tLArt.alpha = (_data.Unit.IsSpell ? 1 : 0);
				if (_data.Unit.IsAreaSelect)
				{
					_tLIcon.color = ((_data.Unit.AreaMask != EnMask.BeAttack) ? _supportColor : _attackColor);
				}
				else
				{
					_tLIcon.color = Color.white;
				}
			}
		}

		private void OnSmoothMove()
		{
			if (_isMove)
			{
				Vector3 vector = _target - base.transform.position;
				if (Vector3.Distance(_target, base.transform.position) < _speed * Time.deltaTime)
				{
					base.transform.position = _target;
					_isMove = false;
				}
				else
				{
					base.transform.position += vector.normalized * _speed * Time.deltaTime;
				}
			}
		}

		private void UpDataDepth()
		{
			_widget.alpha = base.HP.Alpha;
			_widget.depth = base.HP.Depth;
			_tLIcon.depth = base.HP.GetDepth(6);
			_tLBack.depth = base.HP.GetDepth(7);
			_tLArt.depth = base.HP.GetDepth(5);
		}
	}
}
