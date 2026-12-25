using UnityEngine;

namespace Game.Battle.Role.Doll
{
	public class DollSizeCtrl : MonoBehaviour
	{
		[SerializeField]
		private float _fixSize = 1f;

		private Vector3 _originalScale;

		private float _currentFix;

		private void Awake()
		{
			_originalScale = base.transform.localScale;
		}

		private void Update()
		{
			FixSize();
		}

		private void FixSize()
		{
			if (_currentFix != _fixSize)
			{
				base.transform.localScale = _originalScale * _fixSize;
				_currentFix = _fixSize;
			}
		}
	}
}
