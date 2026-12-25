using System;
using UnityEngine;

namespace Game.Battle
{
	[Serializable]
	public class SceneSet : IDisposable
	{
		[SerializeField]
		private int _battleKind;

		[SerializeField]
		private int _layout;

		[SerializeField]
		private string _audioPath;

		public int BattleKind
		{
			get
			{
				return _battleKind;
			}
			set
			{
				_battleKind = value;
			}
		}

		public int Layout
		{
			get
			{
				return _layout;
			}
			set
			{
				_layout = value;
			}
		}

		public string AudioPath
		{
			get
			{
				return _audioPath;
			}
			set
			{
				_audioPath = value;
			}
		}

		public void Dispose()
		{
			_audioPath = null;
		}
	}
}
