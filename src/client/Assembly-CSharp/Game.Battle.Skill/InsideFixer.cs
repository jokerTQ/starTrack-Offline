using UnityEngine;

namespace Game.Battle.Skill
{
	public class InsideFixer : MonoBehaviour
	{
		[SerializeField]
		private GameObject _inside;

		[SerializeField]
		private float _width = 1f;

		[SerializeField]
		private float _space = 0.1f;

		private Vector3 V3 = Vector3.one;

		private void Update()
		{
			FixInside();
		}

		private void FixInside()
		{
			V3.x = GetFixScale(base.transform.localScale.x);
			V3.z = GetFixScale(base.transform.localScale.z);
			_inside.transform.localScale = V3;
		}

		private float GetFixScale(float size)
		{
			return (size * _width - _space * 2f) / ((_width - _space * 2f) * size);
		}
	}
}
