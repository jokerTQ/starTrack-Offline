using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using TitanUtil;
using UnityEngine;

namespace Game.Res.Common
{
	[Serializable]
	public class AnimatorData
	{
		[SerializeField]
		private string _controller;

		[SerializeField]
		private List<string> _statesName = new List<string>();

		[SerializeField]
		private List<AnimatePerform> _performs = new List<AnimatePerform>();

		private Dictionary<string, AnimatePerform> _performMap;

		public string Controller
		{
			get
			{
				return _controller;
			}
			private set
			{
				_controller = value;
			}
		}

		public ReadOnlyCollection<string> StatesName => _statesName.AsReadOnly();

		public ReadOnlyCollection<AnimatePerform> Performs => _performs.AsReadOnly();

		public AnimatorData(string controllerName)
		{
			Controller = controllerName;
		}

		public AnimatePerform GetPerform(string stateName)
		{
			if (!_performMap.ContainsKey(stateName))
			{
				return null;
			}
			return _performMap[stateName];
		}

		public void Awake()
		{
			if (_performMap != null)
			{
				return;
			}
			_performMap = new Dictionary<string, AnimatePerform>();
			for (int i = 0; i < _performs.Count; i++)
			{
				AnimatePerform animatePerform = _performs[i];
				if (!_performMap.ContainsKey(animatePerform.StartState))
				{
					_performMap.Add(animatePerform.StartState, animatePerform);
				}
				else
				{
					Log.Warn("Element[{0}] of startState {1} is duplicate", i, animatePerform.StartState);
				}
				if (!_performMap.ContainsKey(animatePerform.EndState))
				{
					_performMap.Add(animatePerform.EndState, animatePerform);
				}
				else if (animatePerform.StartState != animatePerform.EndState)
				{
					Log.Warn("Element[{0}] of endState {1} is duplicate", i, animatePerform.EndState);
				}
			}
		}
	}
}
