using System;
using System.Collections.Generic;
using Game.Core.Asset;
using MovementEffects;
using UnityEngine;

namespace Game.Scene.Init.Initiator
{
	public class IntFontInitiator : InitiatorBase
	{
		private const string _FONT_FMT = "static_font_{0}";

		[SerializeField]
		private GameObject[] _staticFonts;

		private bool _mbLoadSucc;

		private string FTarFontName => $"static_font_{BR.Lang}";

		public override E_InitErrLv ErrorLevel
		{
			get
			{
				if (base.Error != null)
				{
					return E_InitErrLv.RETRY;
				}
				return E_InitErrLv.PASS;
			}
		}

		private void LoadFont()
		{
			for (int i = 0; i < _staticFonts.Length; i++)
			{
				if (string.Equals(_staticFonts[i].name, FTarFontName, StringComparison.OrdinalIgnoreCase))
				{
					UIFont component = _staticFonts[i].GetComponent<UIFont>();
					if (component == null)
					{
						Debug.LogError($"[IntFontInitiator::LoadFont] {FTarFontName}: not found UIAtlas");
						return;
					}
					_mbLoadSucc = true;
					BR.GDefaultFont = component;
					break;
				}
			}
			if (_mbLoadSucc)
			{
				_staticFonts = null;
			}
		}

		protected override IEnumerator<float> OnExecute()
		{
			_mbLoadSucc = false;
			BR.GDefaultFont = null;
			LoadFont();
			if (_mbLoadSucc)
			{
				Resources.UnloadUnusedAssets();
				yield return Timing.WaitForOneFrame;
				yield break;
			}
			throw new AssetException(6, FTarFontName);
		}
	}
}
