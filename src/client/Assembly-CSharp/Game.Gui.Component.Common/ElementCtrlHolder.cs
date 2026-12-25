using System;
using System.Collections;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Extension;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class ElementCtrlHolder : MonoBehaviour
	{
		private QueryData _curQueryData;

		private Dictionary<int, ElementCtrl> _elements = new Dictionary<int, ElementCtrl>();

		private TweenCtrl _mainTweenCtrl;

		private Action _act;

		public TweenCtrl MainTweenCtrl => _mainTweenCtrl;

		public Action DelayCb { get; set; }

		public void Init(TweenCtrl mainTweenCtrl)
		{
			_mainTweenCtrl = mainTweenCtrl;
			_elements = new Dictionary<int, ElementCtrl>();
			AccessElements();
			ResetElements();
		}

		public void Launch(QueryData queryData)
		{
			_curQueryData = queryData;
			LaunchElement(queryData);
			if (_mainTweenCtrl != null)
			{
				_mainTweenCtrl.SetTweenGroup(queryData.TweenGroup);
				_mainTweenCtrl.PlayTween(forward: true);
				if (queryData != null && queryData.DelayTime != 0f)
				{
					Invoke("DelayToDoAction", queryData.DelayTime);
				}
			}
		}

		public void End(bool forward, Action act)
		{
			if (_mainTweenCtrl == null)
			{
				act();
				CloseElement(_curQueryData);
			}
			else
			{
				_act = (Action)Delegate.Combine(_act, act);
				_mainTweenCtrl.PlayTween(forward: false, OnTweenFinished);
			}
		}

		public void Reset()
		{
			ResetElements();
			CancelInvoke("DelayToDoAction");
		}

		public void LaunchElement(QueryData queryData)
		{
			MapElement(queryData, OnLaunchEleMapDo);
		}

		private void OnLaunchEleMapDo(ElementCtrl ctrl, UnitSetting setting)
		{
			ctrl.Launch(setting);
			ctrl.Show();
		}

		public void CloseElement(QueryData queryData)
		{
			MapElement(queryData, OnCloseEleMapDo);
		}

		private void OnCloseEleMapDo(ElementCtrl ctrl, UnitSetting setting)
		{
			ctrl.Close(setting);
			ctrl.Hide();
		}

		private void OnTweenFinished()
		{
			if (_act != null)
			{
				_act();
			}
			_act = null;
			CloseElement(_curQueryData);
		}

		private void MapElement(QueryData queryData, Action<ElementCtrl, UnitSetting> cb)
		{
			IEnumerator enumerator = queryData.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UnitSetting unitSetting = (UnitSetting)enumerator.Current;
				if (!_elements.ContainsKey(unitSetting.unitUid))
				{
					Log.Error("unit uid doesn't conatin in the dictionary: {0}", unitSetting.unitUid);
					break;
				}
				ElementCtrl arg = _elements[unitSetting.unitUid];
				cb(arg, unitSetting);
			}
		}

		private void AccessElements()
		{
			ElementCtrl[] componentsInChildren = base.gameObject.GetComponentsInChildren<ElementCtrl>(includeInactive: true);
			componentsInChildren.Map(OnAccessEleMappingDo);
		}

		private void OnAccessEleMappingDo(ElementCtrl ctrl)
		{
			ctrl.Init(this);
			try
			{
				_elements.Add(ctrl.UnitUid, ctrl);
			}
			catch (Exception ex)
			{
				Log.Warn("there has the same key in element ctrl: name:{0}, uid:{1} msg:{2}", base.name, ctrl.UnitUid, ex.Message);
			}
		}

		private void ResetElements()
		{
			_elements.Values.Map(OnResetEleMappingDo);
		}

		private void OnResetEleMappingDo(ElementCtrl ctrl)
		{
			ctrl.Hide();
		}

		private void DelayToDoAction()
		{
			DelayCb();
		}
	}
}
