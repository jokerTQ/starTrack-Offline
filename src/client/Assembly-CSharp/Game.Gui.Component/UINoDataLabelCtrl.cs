using UnityEngine;

namespace Game.Gui.Component
{
	public class UINoDataLabelCtrl : MonoBehaviour
	{
		[SerializeField]
		private UILabel _noDatalabel;

		[SerializeField]
		private GameObject _targetParent;

		private UILabel[] _targetArry;

		private void Awake()
		{
			_targetArry = _targetParent.GetComponentsInChildren<UILabel>();
		}

		private void OnEnable()
		{
		}

		private void Update()
		{
			if (Time.frameCount % 5 == 0)
			{
				CheckShow();
			}
		}

		private void CheckShow()
		{
			bool flag = true;
			_targetArry = _targetParent.GetComponentsInChildren<UILabel>();
			for (int i = 0; i < _targetArry.Length; i++)
			{
				if (_targetArry[i].isVisible)
				{
					flag = false;
					break;
				}
			}
			_noDatalabel.gameObject.SetGoActive(flag);
			if (flag)
			{
				_noDatalabel.MakePixelPerfect();
			}
		}
	}
}
