#define LOG_DEBUG
using System.Collections.Generic;
using System.Text;
using TitanUtil;
using UnityEngine;

namespace Game.Profile
{
	public class MemoryChecker : MonoBehaviour
	{
		private const float _MB = 1048576f;

		[SerializeField]
		private bool _showGUI;

		private List<MomorySnapShotInfo> _snapShots = new List<MomorySnapShotInfo>();

		private string _tagName = string.Empty;

		private bool _hide;

		private Rect _windowRect = new Rect(0f, 0f, 550f, 700f);

		private float _heapsize;

		private float _usedmonosize;

		private float _reserved;

		private float _unusedreserved;

		private float _totalAllocated;

		public void SelfTakeSnapShot(string tagName, bool showLog)
		{
			if (_snapShots.Count > 400)
			{
				Report();
				_snapShots.Clear();
			}
			MomorySnapShotInfo momorySnapShotInfo = new MomorySnapShotInfo();
			momorySnapShotInfo.tagName = tagName;
			momorySnapShotInfo.heapSize = _heapsize;
			momorySnapShotInfo.usedSize = _usedmonosize;
			momorySnapShotInfo.reserved = _reserved;
			momorySnapShotInfo.unusedReserved = _unusedreserved;
			momorySnapShotInfo.totalAllocated = _totalAllocated;
			if (showLog)
			{
				Log.Debug(GetFormatString(momorySnapShotInfo));
			}
			_snapShots.Add(momorySnapShotInfo);
		}

		private void Awake()
		{
			Report();
		}

		private void LateUpdate()
		{
		}

		private void OnGUI()
		{
		}

		private void OnWindowUpdate(int id)
		{
		}

		private void DisplaySnapShotInfo()
		{
			if (_snapShots != null && _snapShots.Count > 0)
			{
				for (int i = 0; i < _snapShots.Count; i++)
				{
					GUILayout.Label($"idx:{i}, {GetFormatString(_snapShots[i])}", GUILayout.ExpandWidth(expand: true));
				}
			}
		}

		private string GetFormatString(MomorySnapShotInfo info)
		{
			return $"\"Tag\":{info.tagName}, \"TotalAllocated\":{info.totalAllocated:0.00}, \"Heap\":{info.heapSize:0.00}, \"Used\":{info.usedSize:0.00}, \"Reserved\":{info.reserved:0.00}, \"Unused Reserved\":{info.unusedReserved:0.00}";
		}

		public void Report()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("***Memory Checker Reporter***");
			stringBuilder.AppendLine($"=====***System memory size: {SystemInfo.systemMemorySize}mb");
			stringBuilder.AppendLine("-=============================");
			stringBuilder.Append($"Idx".PadRight(15));
			stringBuilder.Append($"Tag".PadRight(60));
			stringBuilder.Append($"Total Alloc".PadRight(13));
			stringBuilder.Append($"Mono Used".PadRight(10));
			stringBuilder.Append($"Total Reserved".PadRight(15));
			stringBuilder.Append($"Mono Heap".PadRight(10));
			stringBuilder.Append($"Total Unused Reserved".PadRight(23));
			stringBuilder.AppendLine();
			for (int i = 0; i < _snapShots.Count; i++)
			{
				MomorySnapShotInfo momorySnapShotInfo = _snapShots[i];
				stringBuilder.AppendLine($"{i}\t{momorySnapShotInfo.tagName}\t{momorySnapShotInfo.totalAllocated}\t{momorySnapShotInfo.usedSize}\t{momorySnapShotInfo.reserved}\t{momorySnapShotInfo.heapSize}\t{momorySnapShotInfo.unusedReserved}\t");
			}
			Log.Info(stringBuilder.ToString());
		}
	}
}
