using System.Collections.Generic;
using Game.Res.Common;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Common.StatusFx
{
	public class StatusFxCtrl : MonoBehaviour
	{
		private Dictionary<int, StatusFxData> _status = new Dictionary<int, StatusFxData>();

		private Dictionary<StatusFxData, GameObject> _useFxs = new Dictionary<StatusFxData, GameObject>();

		private Animator _animator;

		protected HardpointConfBase _hpConf;

		private IgnoreInvisible _ignoreInvisible;

		protected virtual Transform DefaultHP => base.transform;

		private bool IsShow { get; set; }

		private bool IgnoreInvisible
		{
			get
			{
				if (!_ignoreInvisible)
				{
					_ignoreInvisible = GetComponent<IgnoreInvisible>();
				}
				return _ignoreInvisible;
			}
		}

		private bool IsInvisible { get; set; }

		public virtual BodyType BodyType => BodyType.Small;

		public void ForceInit()
		{
			_animator = GetComponent<Animator>();
			_hpConf = GetComponent<HardpointConfBase>();
			IsShow = true;
		}

		public List<int> GetFxIds()
		{
			List<int> list = new List<int>();
			foreach (int key in _status.Keys)
			{
				list.Add(key);
			}
			return list;
		}

		public void AddStatus(StatusFxData status)
		{
			if (!_status.ContainsKey(status.ID))
			{
				_status.Add(status.ID, status);
				AddFx(status);
				if (status.IsOneShot)
				{
					Timing.RunCoroutine(WaitLifeTime(status));
				}
			}
		}

		public void RemoveStatus(StatusFxData status)
		{
			if (_status.ContainsKey(status.ID))
			{
				RemoveFx(status);
				_status.Remove(status.ID);
			}
		}

		public void RemoveAll()
		{
			foreach (KeyValuePair<int, StatusFxData> item in _status)
			{
				StatusFxData value = item.Value;
				RemoveFx(value);
			}
			_status.Clear();
		}

		public void Show()
		{
			if (IsShow)
			{
				return;
			}
			IsShow = true;
			foreach (KeyValuePair<int, StatusFxData> item in _status)
			{
				AddFx(item.Value);
			}
		}

		public void Hide()
		{
			if (!IsShow)
			{
				return;
			}
			IsShow = false;
			foreach (KeyValuePair<int, StatusFxData> item in _status)
			{
				HideFx(item.Value);
			}
		}

		protected virtual void Awake()
		{
			ForceInit();
		}

		private void AddFx(StatusFxData status)
		{
			if (IsShow)
			{
				if (!_useFxs.ContainsKey(status))
				{
					GameObject cloneStatusFx = status.GetCloneStatusFx(BodyType);
					cloneStatusFx.transform.SetParent(GetHardPoint(status.StatusFxHp), worldPositionStays: false);
					cloneStatusFx.transform.rotation = Quaternion.identity;
					_useFxs.Add(status, cloneStatusFx);
				}
				else
				{
					_useFxs[status].SetGoActive(bActive: true);
				}
				if (status.IsFreeze)
				{
					_animator.speed = 0f;
				}
				if (status.IsScale)
				{
					base.gameObject.transform.localScale = base.gameObject.transform.localScale * status.Scale;
				}
				if (status.IsInvisible && !IgnoreInvisible)
				{
					IsInvisible = true;
				}
				if (IsInvisible)
				{
					base.gameObject.layer = 13;
					base.gameObject.transform.SetChildLayer(13);
				}
			}
		}

		private void RemoveFx(StatusFxData status)
		{
			if (!_useFxs.ContainsKey(status))
			{
				return;
			}
			GameObject obj = _useFxs[status];
			Object.Destroy(obj);
			_useFxs.Remove(status);
			if (IsShow)
			{
				if (status.IsFreeze)
				{
					_animator.speed = 1f;
				}
				if (status.IsScale)
				{
					base.gameObject.transform.localScale = base.gameObject.transform.localScale / status.Scale;
				}
				if (status.IsInvisible && !IgnoreInvisible)
				{
					IsInvisible = false;
					base.gameObject.layer = 0;
					base.gameObject.transform.SetChildLayer(0);
				}
			}
		}

		private void HideFx(StatusFxData status)
		{
			if (_useFxs.ContainsKey(status))
			{
				_useFxs[status].SetGoActive(bActive: false);
				if (status.IsFreeze)
				{
					_animator.speed = 1f;
				}
				if (status.IsScale)
				{
					base.gameObject.transform.localScale = base.gameObject.transform.localScale / status.Scale;
				}
				if (status.IsInvisible && !IgnoreInvisible)
				{
					base.gameObject.layer = 0;
					base.gameObject.transform.SetChildLayer(0);
				}
			}
		}

		private Transform GetHardPoint(string hpName)
		{
			if (!_hpConf)
			{
				Log.Error("{0}'s status config is Not Exist ! Hard Point {1} can't get, please check out!", base.name, hpName);
				return DefaultHP;
			}
			if (!_hpConf.HasHp(hpName))
			{
				Log.Error("Status config is set up wrong HP({0}), please check out!", hpName);
				return DefaultHP;
			}
			return _hpConf.GetHp(hpName).Hp;
		}

		private IEnumerator<float> WaitLifeTime(StatusFxData status)
		{
			yield return Timing.WaitForSeconds(status.LifeTime);
			RemoveStatus(status);
		}
	}
}
