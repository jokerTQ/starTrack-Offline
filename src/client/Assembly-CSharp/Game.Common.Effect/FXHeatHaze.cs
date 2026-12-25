#define LOG_DEBUG
using Game.Common.Effect.ImageEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Common.Effect
{
	public class FXHeatHaze : MonoBehaviour
	{
		private GameObject _cameraObj;

		private int _number;

		private IFXCameraHeatHaze _sit;

		private void Start()
		{
			base.gameObject.layer = 14;
		}

		private void OnEnable()
		{
			AddInGroup();
			if (!SystemInfo.supportsImageEffects)
			{
				base.enabled = false;
			}
		}

		private void AddInGroup()
		{
			if (Camera.main == null)
			{
				return;
			}
			_cameraObj = Camera.main.gameObject;
			if (_cameraObj != null)
			{
				IFXCameraHeatHaze.HeatHazeObj heatHazeObj = new IFXCameraHeatHaze.HeatHazeObj();
				_sit = _cameraObj.GetComponent<IFXCameraHeatHaze>();
				if (_sit == null)
				{
					_sit = _cameraObj.AddComponent<IFXCameraHeatHaze>();
				}
				_sit.enabled = true;
				_number = _sit._manageCount;
				heatHazeObj.number = _number;
				heatHazeObj.gameObj = base.gameObject;
				_sit._manageCount++;
				_sit._heatHazeObj.Add(heatHazeObj);
			}
			else
			{
				Log.Debug("Heat Haze No Camera");
			}
		}

		private void OnDisable()
		{
			if (_sit != null)
			{
				_sit.DamageHeatHazeObject(_number);
			}
		}
	}
}
