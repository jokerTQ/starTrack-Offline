using System.Collections.Generic;
using System.IO;
using System.Text;
using Game.Common;
using Game.Share;
using MovementEffects;
using UnityEngine;
using cn.sharesdk.unity3d;

namespace Game.Gui.Panel.Charbook
{
	public class CharBookExport : MonoBehaviour
	{
		[SerializeField]
		private Camera _camera;

		[SerializeField]
		private UIRoot _uiRoot;

		[SerializeField]
		private UIGrid _pageGrid;

		[SerializeField]
		private GameObject _scrollView;

		private ShareManager _shareManager;

		private List<GameObject> _pageList;

		private int CURRENT_API_LEVEL;

		private void Awake()
		{
			CURRENT_API_LEVEL = GetSDKInt();
		}

		public void CapturePage(PlatformType platformType)
		{
			_pageList = new List<GameObject>();
			GameObject gameObject = Object.Instantiate(_scrollView) as GameObject;
			UIPanel component = gameObject.GetComponent<UIPanel>();
			component.SetRect(0f, 0f, 1280f, 720f);
			component.clipping = UIDrawCall.Clipping.None;
			gameObject.transform.parent = _pageGrid.transform;
			gameObject.transform.localPosition = new Vector3(0f - component.clipOffset.x, 0f, 0f);
			gameObject.transform.localScale = Vector3.one;
			_pageList.Add(gameObject);
			Timing.RunCoroutine(ExportPicture(platformType));
		}

		private IEnumerator<float> ExportPicture(PlatformType platformType)
		{
			int scaleRate = 1;
			Rect rect = new Rect(0f, 0f, _uiRoot.manualWidth / scaleRate, _uiRoot.manualHeight / scaleRate);
			yield return Timing.WaitForOneFrame;
			RenderTexture renderTexture = new RenderTexture((int)rect.width, (int)rect.height, 0)
			{
				name = "UJ_CharBookExport_RndTex"
			};
			_camera.targetTexture = renderTexture;
			_camera.enabled = true;
			_camera.Render();
			RenderTexture.active = renderTexture;
			Texture2D texture = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGB24, mipmap: false);
			texture.ReadPixels(rect, 0, 0);
			texture.Apply();
			_camera.targetTexture = null;
			RenderTexture.active = null;
			Object.Destroy(renderTexture);
			_camera.enabled = false;
			byte[] bytes = texture.EncodeToPNG();
			string pathString = PicturePath();
			File.WriteAllBytes(pathString, bytes);
			for (int i = 0; i < _pageList.Count; i++)
			{
				Object.Destroy(_pageList[i]);
			}
			_pageList = null;
			AddToAlbum(pathString);
			Debug.Log("Share pathString : " + pathString);
			if (!CommonUtil.MarsSDKEnabled())
			{
				if (_shareManager == null)
				{
					_shareManager = base.gameObject.GetComponent<ShareManager>();
				}
				_shareManager.ShareImage(pathString, platformType);
			}
		}

		private void AddToAlbum(string filePath)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.content.Intent");
			string empty = string.Empty;
			empty = ((CURRENT_API_LEVEL < 19) ? androidJavaClass.GetStatic<string>("ACTION_MEDIA_MOUNTED") : androidJavaClass.GetStatic<string>("ACTION_MEDIA_SCANNER_SCAN_FILE"));
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.content.Intent", empty);
			AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("android.net.Uri");
			AndroidJavaObject androidJavaObject2 = androidJavaClass2.CallStatic<AndroidJavaObject>("parse", new object[1] { "file:" + filePath });
			androidJavaObject.Call<AndroidJavaObject>("setData", new object[1] { androidJavaObject2 });
			AndroidJavaClass androidJavaClass3 = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject @static = androidJavaClass3.GetStatic<AndroidJavaObject>("currentActivity");
			@static.Call("sendBroadcast", androidJavaObject);
		}

		private string PicturePath()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(Application.persistentDataPath);
			stringBuilder.Append("/CharBook/");
			if (!Directory.Exists(stringBuilder.ToString()))
			{
				Directory.CreateDirectory(stringBuilder.ToString());
			}
			stringBuilder.Append("share.png");
			return stringBuilder.ToString();
		}

		private int GetSDKInt()
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Build$VERSION"))
			{
				return androidJavaClass.GetStatic<int>("SDK_INT");
			}
		}

		public void DeleteImage()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(Application.persistentDataPath);
			stringBuilder.Append("/CharBook/share.png");
			string path = stringBuilder.ToString();
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
	}
}
