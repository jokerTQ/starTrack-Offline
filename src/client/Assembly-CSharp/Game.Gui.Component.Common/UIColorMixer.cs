using System.Collections.Generic;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	[RequireComponent(typeof(UISprite))]
	public class UIColorMixer : MonoBehaviour
	{
		[SerializeField]
		private MixType _type = MixType.Mix;

		[SerializeField]
		private List<UISprite> _sprites = new List<UISprite>();

		private UISprite _target;

		private Color _originalColor;

		private Color _color;

		private void Awake()
		{
			_target = GetComponent<UISprite>();
			_originalColor = _target.color;
		}

		private void Update()
		{
			UpdateColor();
		}

		private void UpdateColor()
		{
			_color = _originalColor;
			if (_type != 0)
			{
				if (_type == MixType.Mix)
				{
					MixColor();
				}
				else if (_type == MixType.Additive)
				{
					AddColor();
				}
				else if (_type == MixType.Minus)
				{
					MinusColor();
				}
				else if (_type == MixType.Multiply)
				{
					MultiplyColor();
				}
			}
			_target.color = _color;
		}

		private void MixColor()
		{
			for (int i = 0; i < _sprites.Count; i++)
			{
				if (_sprites[i] != null)
				{
					_color.r = (_sprites[i].color.r + _color.r) * 0.5f;
					_color.g = (_sprites[i].color.g + _color.g) * 0.5f;
					_color.b = (_sprites[i].color.b + _color.b) * 0.5f;
					_color.a = _sprites[i].color.a * _color.a;
				}
			}
		}

		private void AddColor()
		{
			for (int i = 0; i < _sprites.Count; i++)
			{
				if (_sprites[i] != null)
				{
					_color.r = _sprites[i].color.r + _color.r;
					_color.g = _sprites[i].color.g + _color.g;
					_color.b = _sprites[i].color.b + _color.b;
					_color.a = _sprites[i].color.a * _color.a;
				}
			}
		}

		private void MinusColor()
		{
			for (int i = 0; i < _sprites.Count; i++)
			{
				if (_sprites[i] != null)
				{
					_color.r = _sprites[i].color.r - _color.r;
					_color.g = _sprites[i].color.g - _color.g;
					_color.b = _sprites[i].color.b - _color.b;
					_color.a = _sprites[i].color.a * _color.a;
				}
			}
		}

		private void MultiplyColor()
		{
			for (int i = 0; i < _sprites.Count; i++)
			{
				if (_sprites[i] != null)
				{
					_color.r = _sprites[i].color.r * _color.r;
					_color.g = _sprites[i].color.g * _color.g;
					_color.b = _sprites[i].color.b * _color.b;
					_color.a = _sprites[i].color.a * _color.a;
				}
			}
		}
	}
}
