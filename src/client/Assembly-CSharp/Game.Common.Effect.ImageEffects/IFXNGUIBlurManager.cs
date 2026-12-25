using System.Collections.Generic;
using Game.Common.Material;
using Game.Core.Common;
using Game.Player.Gm;
using Game.Utility;
using TitanUtil;
using UnityEngine;

namespace Game.Common.Effect.ImageEffects
{
	public class IFXNGUIBlurManager : IFXBase
	{
		private const int _BLUR_COUNT_MAX = 15;

		private const string _GM_PRINT_BLURRINGS = "blurrings";

		[Range(0f, 15f)]
		public int blurCount = 8;

		private BlurHelper _blurMH;

		private List<string> whosUsingName = new List<string>();

		private List<MonoBehaviour> whosUsing = new List<MonoBehaviour>();

		private bool _systemNotSupported;

		private GameObject _myGO;

		private GameObject _foreCamGO;

		private GameObject _topCamGO;

		private Camera _myCam;

		private Camera _foreCam;

		private Camera _topCam;

		public static IFXNGUIBlurManager Instance { get; private set; }

		public override int DefaultRenderImageQueue => 2000;

		public override string DefaultRenderImageName => "Gradual Blur";

		public int BlurCount
		{
			get
			{
				return blurCount;
			}
			set
			{
				blurCount = Mathf.Clamp(value, 0, 15);
			}
		}

		public GameObject TopNGUICamObj => _topCamGO;

		private void OnDestroy()
		{
			if (_blurMH != null)
			{
				_blurMH.Dispose();
			}
			_blurMH = null;
		}

		protected override void OnImageFXAwake()
		{
			Instance = this;
			base.enabled = false;
			_systemNotSupported = !SystemInfo.supportsImageEffects;
			if (_systemNotSupported)
			{
				Log.Warn("SystemInfo.supportsImageEffects = false");
				return;
			}
			UnityEngine.Material mat = new UnityEngine.Material(Shader.Find("Image FX/Blur/Blur"));
			_blurMH = new BlurHelper(mat);
			_myGO = base.gameObject;
			_myCam = _myGO.camera;
			_foreCam = NGUITools.FindCameraForLayer(5);
			if (_foreCam != null)
			{
				_foreCamGO = _foreCam.gameObject;
			}
			else
			{
				Log.Error("Can not find ForeNGUICamera with layer == {0}", LayerMask.LayerToName(5));
			}
			_topCam = NGUITools.FindCameraForLayer(9);
			if (_topCam != null)
			{
				_topCamGO = _topCam.gameObject;
				AssetIntUtil.ResetUIReferences(_topCamGO);
			}
			else
			{
				Log.Error("Can not find TopNGUICamera with layer == {0}", LayerMask.LayerToName(9));
			}
		}

		public void RegisterBlur(MonoBehaviour mono)
		{
			if (_systemNotSupported)
			{
				Log.Warn("SystemInfo.supportsImageEffects = false");
			}
			else
			{
				if (whosUsing == null || whosUsing.Contains(mono))
				{
					return;
				}
				whosUsing.Add(mono);
				whosUsingName.Add(mono.name);
				if (mono.gameObject.layer != 5)
				{
					Transform[] componentsInChildren = mono.gameObject.GetComponentsInChildren<Transform>(includeInactive: true);
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						componentsInChildren[i].gameObject.layer = 5;
					}
				}
				if (whosUsing.Count > 0)
				{
					base.enabled = true;
				}
			}
		}

		public void UnRegisterBlur(MonoBehaviour mono)
		{
			if (whosUsing.Contains(mono))
			{
				whosUsingName.RemoveAt(whosUsing.IndexOf(mono));
				whosUsing.Remove(mono);
			}
			if (whosUsing.Count == 0)
			{
				base.enabled = false;
			}
		}

		public override void OnImageFXRenderImage(RenderTexture source, RenderTexture destination)
		{
			SingletonBase<PlayerGm>.Instance.Event.AddNotExistListener(255, OnClientGmCmdEvent);
			if (blurCount > 0)
			{
				int width = source.width;
				int height = source.height;
				_blurMH.MainTextureOffset = new Vector2(1f / (float)width, 1f / (float)height);
				float num = 0.875f;
				width = (int)((float)width * num);
				height = (int)((float)height * num);
				RenderTexture renderTexture = RenderTexture.GetTemporary(width, height, 0);
				Graphics.Blit(source, renderTexture, _blurMH.Material);
				width = (int)((float)width * num);
				height = (int)((float)height * num);
				for (int i = 1; i < blurCount; i++)
				{
					RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0);
					Graphics.Blit(renderTexture, temporary, _blurMH.Material);
					RenderTexture.ReleaseTemporary(renderTexture);
					renderTexture = temporary;
				}
				Graphics.Blit(renderTexture, destination);
				RenderTexture.ReleaseTemporary(renderTexture);
			}
			else
			{
				Graphics.Blit(source, destination);
			}
		}

		private void OnClientGmCmdEvent(GmEvent e)
		{
			SingletonBase<PlayerGm>.Instance.Event.RemoveExistListener(255, OnClientGmCmdEvent);
			ClientGmCmdExecEventArgs clientGmCmdExecEventArgs = (ClientGmCmdExecEventArgs)e.EventArgs;
			if (!clientGmCmdExecEventArgs.Cmd.Equals("blurrings"))
			{
				return;
			}
			Log.Info("-- UI blur info --");
			UIPanel[] collection = null;
			if (_myGO != null)
			{
				Log.Info("  blur cam layer={0}", LayerMask.LayerToName(_myGO.layer));
				collection = _myGO.GetComponentsInChildren<UIPanel>(includeInactive: false);
			}
			else
			{
				Log.Info("  blur cam GameObject not found");
			}
			if (_myCam != null)
			{
				Log.Info("  blur cam culling={0}", LayerMaskToName(_myCam.cullingMask));
			}
			else
			{
				Log.Info("  blur cam not found");
			}
			UIPanel[] collection2 = null;
			if (_foreCamGO != null)
			{
				Log.Info("  fore cam layer={0}", LayerMask.LayerToName(_foreCamGO.layer));
				collection2 = _foreCamGO.GetComponentsInChildren<UIPanel>(includeInactive: false);
			}
			else
			{
				Log.Info("  fore cam GameObject not found");
			}
			if (_foreCam != null)
			{
				Log.Info("  fore cam culling={0}", LayerMaskToName(_foreCam.cullingMask));
			}
			else
			{
				Log.Info("  fore cam not found");
			}
			UIPanel[] collection3 = null;
			if (_topCamGO != null)
			{
				Log.Info("  top cam layer={0}", LayerMask.LayerToName(_topCamGO.layer));
				collection3 = _topCamGO.GetComponentsInChildren<UIPanel>(includeInactive: false);
			}
			else
			{
				Log.Info("  top cam GameObject not found");
			}
			if (_topCam != null)
			{
				Log.Info("  top cam culling={0}", LayerMaskToName(_topCam.cullingMask));
			}
			else
			{
				Log.Info("  top cam not found");
			}
			if (whosUsing.Count == 0)
			{
				Log.Info("  Currently no blur using ");
			}
			else
			{
				for (int i = 0; i < whosUsing.Count; i++)
				{
					if (whosUsing[i] == null)
					{
						Log.Info("  blur user : {0}, but was destroyed.", whosUsingName[i]);
					}
					else
					{
						Log.Info("  blur user : {0}, layer={1}", whosUsing[i].name, LayerMask.LayerToName(whosUsing[i].gameObject.layer));
					}
				}
			}
			List<UIPanel> list = new List<UIPanel>();
			list.AddRange(collection);
			list.AddRange(collection2);
			list.AddRange(collection3);
			for (int j = 0; j < list.Count; j++)
			{
				int layer = list[j].gameObject.layer;
				string text = " unkown ";
				switch (layer)
				{
				case 5:
					text = " FORE ";
					break;
				case 8:
					text = " BACK ";
					break;
				case 9:
					text = " TOP ";
					break;
				}
				Log.Info("  Panel {0} layer = {1}, {2}", list[j].name, LayerMask.LayerToName(list[j].gameObject.layer), text);
			}
		}

		private string LayerMaskToName(int mask)
		{
			int num = (int)Mathf.Log(mask, 2f);
			if (num >= 0 && num <= 31)
			{
				return LayerMask.LayerToName(num);
			}
			return "invalid mask(" + mask + ")";
		}
	}
}
