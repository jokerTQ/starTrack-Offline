using UnityEngine;

namespace Game.Core.Scene.Module
{
	public class SceneProgressRecorder
	{
		private bool _ready;

		protected float loadedProgress;

		private bool _isLoading;

		private float _mfLastPrgsSet;

		public bool IsLoading => loadedProgress < 1f;

		public bool IsPreloadDone { get; set; }

		public bool IsPreload { get; set; }

		public bool IsDone { get; set; }

		public bool IsUnloaded { get; set; }

		public virtual float Progress
		{
			get
			{
				return GetProgress();
			}
			set
			{
				if (_mfLastPrgsSet != value)
				{
					loadedProgress = Mathf.Clamp(value, 0f, 1f);
					_mfLastPrgsSet = value;
				}
			}
		}

		public void Done()
		{
			Progress = 1f;
			IsDone = true;
			IsPreloadDone = true;
			IsPreload = false;
		}

		public void Reset()
		{
			IsDone = false;
			IsPreloadDone = false;
			IsPreload = false;
			loadedProgress = 0f;
		}

		protected virtual float GetProgress()
		{
			return loadedProgress;
		}
	}
}
