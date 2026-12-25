using UnityEngine;

namespace Game.Gui.Component.Battle.Sbreak
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(UIWidget))]
	public class UISbreakSprite : MonoBehaviour
	{
		private const string c_target_mat_color_name = "_TintColor";

		[SerializeField]
		private Color _colorTint = new Color(0.5f, 0.5f, 0.5f, 0.5f);

		private UIWidget _widget;

		private GameObject _texture;

		private Color _finalColor;

		public GameObject Texture
		{
			get
			{
				return _texture;
			}
			set
			{
				if ((bool)value)
				{
					_texture = value;
					_texture.transform.SetParent(base.transform, worldPositionStays: false);
				}
			}
		}

		public Color Color => _colorTint;

		public void SetTintColor(Color value)
		{
			if (_colorTint != value)
			{
				_colorTint = value;
				_finalColor = CalcFinalColor();
				DoOnceUpdateMaterialColor();
			}
		}

		private void OnDestroy()
		{
			_widget = null;
		}

		private Color CalcFinalColor()
		{
			if (!_widget)
			{
				_widget = GetComponent<UIWidget>();
			}
			Color result = default(Color);
			result.r = _colorTint.r * _widget.finalAlpha;
			result.g = _colorTint.g * _widget.finalAlpha;
			result.b = _colorTint.b * _widget.finalAlpha;
			result.a = _colorTint.a * _widget.finalAlpha;
			return result;
		}

		private void DoOnceUpdateMaterialColor()
		{
			Renderer componentInChildren = base.gameObject.GetComponentInChildren<MeshRenderer>();
			if (!componentInChildren || !componentInChildren.sharedMaterial)
			{
				Invoke("DoOnceUpdateMaterialColor", 0.3f);
				return;
			}
			Color color = componentInChildren.sharedMaterial.GetColor("_TintColor");
			if (!(color == _finalColor))
			{
				componentInChildren.sharedMaterial.SetColor("_TintColor", _finalColor);
			}
		}
	}
}
