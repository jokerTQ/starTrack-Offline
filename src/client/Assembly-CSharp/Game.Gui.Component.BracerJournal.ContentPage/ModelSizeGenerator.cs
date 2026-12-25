using Game.Core.Common;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.ContentPage
{
	[ExecuteInEditMode]
	public class ModelSizeGenerator : MonoBehaviour
	{
		[SerializeField]
		[NonEditableField]
		private Bounds _bounds;

		private bool _hasInit;

		public float Size
		{
			get
			{
				CreateBounds();
				return _bounds.extents.y;
			}
		}

		private void Start()
		{
			CreateBounds();
		}

		private void CreateBounds()
		{
			if (!_hasInit)
			{
				_bounds = new Bounds(Vector3.zero, Vector3.zero);
				Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					_bounds.size = GetVector3Max(_bounds.size, GetMeshSize(componentsInChildren[i]));
				}
				Vector3 size = _bounds.size;
				if (base.transform.localScale.y > 1f)
				{
					size.y += base.transform.localScale.y - 1f;
				}
				_bounds.center = new Vector3(0f, _bounds.size.y / 2f, 0f);
				_bounds.extents = size;
				_hasInit = true;
			}
		}

		private Vector3 GetVector3Max(Vector3 a, Vector3 b)
		{
			return (!(Mathf.Abs(a.x * a.y * a.z) > Mathf.Abs(b.x * b.y * b.z))) ? b : a;
		}

		private Vector3 GetMeshSize(Renderer renderer)
		{
			if (!renderer)
			{
				return Vector3.zero;
			}
			return renderer.bounds.size;
		}
	}
}
