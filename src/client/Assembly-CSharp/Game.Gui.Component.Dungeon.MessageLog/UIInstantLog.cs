using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Dungeon;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.MessageLog
{
	public class UIInstantLog : MonoBehaviour
	{
		[SerializeField]
		private UIButton _nextBtn;

		[SerializeField]
		private UIMessageLogItem _logItem;

		[SerializeField]
		private UITable _uiTable;

		[SerializeField]
		private TweenPosition _tweenPos;

		[SerializeField]
		private float _logInterval = 1.2f;

		private List<UIMessageLogItem> _logItemList;

		private List<DungeonMessageLog> _logList;

		private Dictionary<int, UIPlayTween> _tweens;

		private Vector3 _oriTablePos;

		private bool _isPlaying;

		private bool _isOpen;

		private int _itemHeight = 38;

		private void Awake()
		{
			_oriTablePos = _uiTable.transform.localPosition;
			_tweens = new Dictionary<int, UIPlayTween>();
			UIPlayTween[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIPlayTween>(includeInactive: true);
			foreach (UIPlayTween uIPlayTween in componentsInChildren)
			{
				if (_tweens.ContainsKey(uIPlayTween.tweenGroup))
				{
					Log.Warn("Multiple 'UIPlayTween' components have the same tween group {0}", uIPlayTween.tweenGroup);
					continue;
				}
				uIPlayTween.resetOnPlay = false;
				_tweens[uIPlayTween.tweenGroup] = uIPlayTween;
				EventDelegate eventDelegate = new EventDelegate(this, "OnPlayTweenGroupFinished");
				eventDelegate.parameters[0] = new EventDelegate.Parameter(uIPlayTween.tweenGroup);
				EventDelegate.Add(uIPlayTween.onFinished, eventDelegate);
			}
		}

		private void Start()
		{
			_isPlaying = false;
			_isOpen = false;
			_logList = new List<DungeonMessageLog>();
			_logItemList = new List<UIMessageLogItem>();
			EventDelegate.Add(_nextBtn.onClick, NextOnClick);
		}

		private void OnEnable()
		{
			PlayLog();
		}

		public void ClearQueue()
		{
			if (_logList != null)
			{
				_logList.Clear();
			}
			if (_isOpen)
			{
				_isOpen = false;
				base.gameObject.SetActive(value: false);
			}
			ResetTable();
		}

		public void AddLog(DungeonMessageLog msg)
		{
			_logList.Add(msg);
			PlayLog();
		}

		private void PlayLog()
		{
			if (_logList != null && _logList.Count != 0 && !_isPlaying)
			{
				_isPlaying = true;
				DungeonMessageLog item = _logList[0];
				UIMessageLogItem uIMessageLogItem = Object.Instantiate(_logItem) as UIMessageLogItem;
				uIMessageLogItem.gameObject.SetActive(value: true);
				uIMessageLogItem.transform.parent = _uiTable.transform;
				uIMessageLogItem.transform.localScale = Vector3.one;
				uIMessageLogItem.SetMessage(item.message);
				uIMessageLogItem.SetItemIcon(item.iconId);
				bool flag = false;
				if (uIMessageLogItem.LabelHeight > _itemHeight || (_logItemList.Count == 1 && _logItemList[0].LabelHeight > _itemHeight) || !_isOpen)
				{
					flag = true;
					ResetTable();
				}
				_logItemList.Add(uIMessageLogItem);
				if (flag)
				{
					PlayTweenGroup(PanelInstantLogTweenGroup.Entering, forward: true);
				}
				_uiTable.Reposition();
				if (_logItemList.Count > 2)
				{
					Vector3 localPosition = _uiTable.transform.localPosition;
					Vector3 to = new Vector3(localPosition.x, localPosition.y + (float)_itemHeight, localPosition.z);
					_tweenPos.from = localPosition;
					_tweenPos.to = to;
					_tweenPos.ResetToBeginning();
					_tweenPos.PlayForward();
				}
				_logList.Remove(item);
				CancelInvoke("AutoClose");
				InvokeRepeating("AutoClose", 5f, 0f);
				InvokeRepeating("PlayNextLog", _logInterval, 0f);
			}
		}

		private void PlayTweenGroup(PanelInstantLogTweenGroup group, bool forward)
		{
			if (_tweens.ContainsKey((int)group))
			{
				switch (group)
				{
				case PanelInstantLogTweenGroup.Entering:
					base.gameObject.SetActive(value: true);
					_isOpen = true;
					SingletonBase<PlayerDungeon>.Instance.IsMobMove = false;
					break;
				case PanelInstantLogTweenGroup.Leaving:
					_isOpen = false;
					ResetTable();
					break;
				}
				_tweens[(int)group].Play(forward);
			}
			else
			{
				Log.Warn("No 'UIPlayTween' component to play tween group {0}", (int)group);
			}
		}

		private void OnPlayTweenGroupFinished(int group)
		{
			if (group == 200)
			{
				_isPlaying = false;
				if (_logList.Count > 0)
				{
					PlayLog();
				}
				base.gameObject.SetActive(value: false);
			}
		}

		private void ResetTable()
		{
			_uiTable.transform.localPosition = _oriTablePos;
			if (_logItemList != null)
			{
				for (int i = 0; i < _logItemList.Count; i++)
				{
					_logItemList[i].gameObject.SetActive(value: false);
					Object.Destroy(_logItemList[i].gameObject);
				}
				_logItemList.Clear();
			}
		}

		private void PlayNextLog()
		{
			CancelInvoke("PlayNextLog");
			_isPlaying = false;
			if (_logList.Count > 0)
			{
				PlayLog();
			}
		}

		private void NextOnClick()
		{
			_isPlaying = false;
			if (_logList.Count > 0)
			{
				PlayLog();
			}
			else
			{
				PlayTweenGroup(PanelInstantLogTweenGroup.Leaving, forward: true);
			}
		}

		private void AutoClose()
		{
			CancelInvoke("AutoClose");
			PlayTweenGroup(PanelInstantLogTweenGroup.Leaving, forward: true);
		}
	}
}
