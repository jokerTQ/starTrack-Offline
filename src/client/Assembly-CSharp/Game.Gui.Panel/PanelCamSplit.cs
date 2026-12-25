using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Player.Battle;
using Game.Player.Dungeon;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelCamSplit : PanelLoadingBase
	{
		private const string _CLIP_NAME = "split";

		[SerializeField]
		private AudioClip _flyOutAudioClip;

		[SerializeField]
		private List<GameObject> _camSplit = new List<GameObject>();

		private bool _isLoadBattle;

		private GameObject _curCamSplit;

		private bool _isComplete;

		private RenderTexture _renderTexture;

		private Material _mat;

		private Texture2D _texture2D;

		private bool _isPrePhoto;

		public List<GameObject> CamSplit
		{
			get
			{
				return _camSplit;
			}
			set
			{
				_camSplit = value;
			}
		}

		protected override void OnPanelAwake()
		{
			_curCamSplit = _camSplit[0];
			_curCamSplit.SetGoActive(bActive: false);
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
			Release();
		}

		protected override void OnPanelDestroy()
		{
			if ((bool)_renderTexture)
			{
				RenderTexture.ReleaseTemporary(_renderTexture);
			}
		}

		private void SetBattleFlag(object eventArgs)
		{
			_isLoadBattle = true;
		}

		public override void UpdateProgressBar(float progress)
		{
		}

		public override void DoFlyIn()
		{
			isWaitingFly = true;
			isFlyedIn = false;
			Timing.RunCoroutine(WaitFlyIn());
		}

		private IEnumerator<float> WaitFlyIn()
		{
			if (!base.IsActive)
			{
				SetActive(active: true);
			}
			RenderTex2();
			_curCamSplit.SetGoActive(bActive: true);
			yield return Timing.WaitForOneFrame;
			isFlyedIn = true;
			isWaitingFly = true;
			_isComplete = true;
		}

		public override void DoFlyOut()
		{
			isWaitingFly = true;
			isFlyedOut = false;
			Animator component = _curCamSplit.GetComponent<Animator>();
			component.SetTrigger("split");
			PlaySound(_flyOutAudioClip);
			if ((bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.SwitchUIMask(!SingletonBase<PlayerBattle>.Instance.IsLoadBattle && !SingletonBase<PlayerDungeon>.Instance.IsInGame);
			}
			if (SingletonBase<PlayerBattle>.Instance.IsLoadBattle)
			{
				SingletonBase<PlayerBattle>.Instance.SetIsLoadBattle(isLoadBattle: false);
			}
			Timing.RunCoroutine(WaitFlyOut(component));
		}

		private IEnumerator<float> WaitFlyOut(Animator animator)
		{
			while (!animator.IsStateFinished("split"))
			{
				yield return Timing.WaitForOneFrame;
			}
			isFlyedOut = true;
			isWaitingFly = true;
			Release();
			SetActive(active: false);
		}

		public override bool RunDone()
		{
			return _isComplete;
		}

		public override void OnPreOpen()
		{
		}

		private void RenderTex2()
		{
			if (_isPrePhoto)
			{
				return;
			}
			_isPrePhoto = true;
			Material material = new Material(Shader.Find("Unlit/Transparent Colored UJ"));
			material.name = "split_camera";
			if (_renderTexture != null)
			{
				RenderTexture.ReleaseTemporary(_renderTexture);
				_renderTexture = null;
			}
			List<Camera> list = new List<Camera>();
			if (Camera.main != null)
			{
				list.Add(Camera.main);
			}
			if (GetPanelCam() != null)
			{
				list.Add(GetPanelCam());
			}
			if (list == null || list.Count <= 0)
			{
				return;
			}
			List<CameraClearFlags> list2 = new List<CameraClearFlags>();
			_renderTexture = RenderTexture.GetTemporary(Screen.width, Screen.height, 16, RenderTextureFormat.ARGB32);
			_renderTexture.name = "PanelCamSplit_RenderTex2";
			_renderTexture.useMipMap = false;
			Texture2D texture2D = new Texture2D(Screen.width, Screen.height, TextureFormat.ARGB32, mipmap: false);
			for (int i = 0; i < list.Count; i++)
			{
				Camera camera = list[i];
				list2.Add(camera.clearFlags);
				if (list[i] == Camera.main)
				{
					camera.clearFlags = CameraClearFlags.Skybox;
				}
				else
				{
					camera.clearFlags = CameraClearFlags.Depth;
				}
				camera.renderingPath = RenderingPath.Forward;
				camera.targetTexture = _renderTexture;
				camera.Render();
				RenderTexture.active = _renderTexture;
				texture2D.ReadPixels(new Rect(0f, 0f, Screen.width, Screen.height), 0, 0, recalculateMipMaps: false);
				texture2D.Apply();
			}
			material.mainTexture = texture2D;
			Vector3 one = Vector3.one;
			float num = (float)Screen.width / (float)Screen.height;
			if (num > 1.7778f)
			{
				one.x = num / 1.7778f;
				one.y = 1f;
				one.z = 1f;
			}
			else if (num < 1.7778f)
			{
				one.x = 1f;
				one.y = 1.7778f / num;
				one.z = 1f;
			}
			_camSplit[0].transform.localScale = one * 13.5f;
			for (int j = 0; j < _curCamSplit.transform.childCount; j++)
			{
				Transform child = _curCamSplit.transform.GetChild(j);
				child.gameObject.GetComponent<MeshRenderer>().material = material;
			}
			RenderTexture.active = null;
			for (int k = 0; k < list.Count; k++)
			{
				Camera camera = list[k];
				camera.targetTexture = null;
				camera.clearFlags = list2[k];
			}
			_mat = material;
			_texture2D = texture2D;
		}

		private Camera GetPanelCam()
		{
			return BR.GCorePanelMgr.GetMainCamera();
		}

		private void Release()
		{
			Material material = null;
			if (_curCamSplit != null && _curCamSplit.transform != null && _curCamSplit.transform.childCount > 0)
			{
				for (int i = 0; i < _curCamSplit.transform.childCount; i++)
				{
					Transform child = _curCamSplit.transform.GetChild(i);
					material = child.gameObject.GetComponent<MeshRenderer>().material;
					if (!(material == null))
					{
						if (material.mainTexture != null)
						{
							Object.DestroyImmediate(material.mainTexture);
						}
						material.SetTexture("_MainText", null);
						Object.DestroyImmediate(material);
						child.gameObject.GetComponent<MeshRenderer>().material = null;
					}
				}
			}
			if (_renderTexture != null)
			{
				_renderTexture.Release();
				RenderTexture.ReleaseTemporary(_renderTexture);
				_renderTexture = null;
			}
			if (_mat != null)
			{
				_mat.mainTexture = null;
				Object.DestroyImmediate(_mat);
				_mat = null;
			}
			if (_texture2D != null)
			{
				Object.DestroyImmediate(_texture2D);
				_texture2D = null;
			}
			_isPrePhoto = false;
			_curCamSplit.SetGoActive(bActive: false);
		}
	}
}
