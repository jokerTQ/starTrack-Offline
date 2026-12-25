using System.Collections.Generic;
using UnityEngine;

namespace Game.Common.Effect.ImageEffects
{
	[ExecuteInEditMode]
	public class RenderImageQueueCtrl : MonoBehaviour
	{
		public List<ImageEffectsComponents> listData;

		private void OnEnable()
		{
			InitList();
			SortListQueue();
		}

		private void OnDisable()
		{
			for (int i = 0; i < listData.Count; i++)
			{
				listData[i].fxComponent.SetUseRenderImageQueue(Bool: false);
			}
		}

		private void LateUpdate()
		{
			for (int i = 0; i < listData.Count; i++)
			{
				listData[i].fxComponent.SetUseRenderImageQueue(Bool: true);
				if (listData[i].ChangeRenderImageQueue())
				{
					SortListQueue();
				}
			}
		}

		private void OnRenderImage(RenderTexture source, RenderTexture destination)
		{
			if (listData.Count != 0)
			{
				RenderTexture temporary = RenderTexture.GetTemporary(Screen.width, Screen.height, 0);
				for (int i = 0; i < listData.Count; i++)
				{
					listData[i].fxComponent.OnImageFXRenderImage(source, temporary);
					Graphics.Blit(temporary, source);
				}
				Graphics.Blit(temporary, destination);
				RenderTexture.ReleaseTemporary(temporary);
			}
			else
			{
				Graphics.Blit(source, destination);
			}
		}

		public void InitList()
		{
			if (listData != null)
			{
				listData.Clear();
			}
			listData = new List<ImageEffectsComponents>();
			Component[] components = base.gameObject.GetComponents<Component>();
			for (int i = 0; i < components.Length; i++)
			{
				if (components[i] is IFXBase)
				{
					IFXBase iFXBase = (IFXBase)components[i];
					if (iFXBase.enabled && iFXBase.GetStart())
					{
						listData.Add(new ImageEffectsComponents(iFXBase));
					}
				}
			}
		}

		private void SortListQueue()
		{
			listData.Sort(ImgQueueComparer);
		}

		private static int ImgQueueComparer(ImageEffectsComponents x, ImageEffectsComponents y)
		{
			return x.renderImageQueue.CompareTo(y.renderImageQueue);
		}

		public IFXBase GetImageEffectsBase(int layer)
		{
			if (listData != null)
			{
				if (layer >= listData.Count)
				{
					layer = listData.Count - 1;
				}
				if (layer < 0)
				{
					layer = 0;
				}
				return listData[layer].fxComponent;
			}
			return null;
		}

		public IFXBase GetImageEffectsBase(string name)
		{
			if (listData != null)
			{
				for (int i = 0; i < listData.Count; i++)
				{
					if (listData[i].name == name)
					{
						return listData[i].fxComponent;
					}
				}
			}
			return null;
		}

		public string GetImageEffectsName(int ListLayer)
		{
			if (listData != null)
			{
				if (ListLayer >= listData.Count)
				{
					ListLayer = listData.Count - 1;
				}
				if (ListLayer < 0)
				{
					ListLayer = 0;
				}
				return listData[ListLayer].name;
			}
			return string.Empty;
		}

		public int GetImageEffectsRenderImageQueue(int ListLayer)
		{
			if (listData != null)
			{
				if (ListLayer >= listData.Count)
				{
					ListLayer = listData.Count - 1;
				}
				if (ListLayer < 0)
				{
					ListLayer = 0;
				}
				return listData[ListLayer].renderImageQueue;
			}
			return -1;
		}

		public int GetImageEffectsRenderImageQueue(string ImageEffectsName)
		{
			if (listData != null)
			{
				for (int i = 0; i < listData.Count; i++)
				{
					if (listData[i].name == ImageEffectsName)
					{
						return listData[i].renderImageQueue;
					}
				}
			}
			return -1;
		}

		public void SetImageEffectsRenderImageQeueu(int nowListLauer, int nextLauer)
		{
			listData[nowListLauer].renderImageQueue = nextLauer;
			SortListQueue();
		}

		public void SetImageEffectsRenderImageQeueu(string ImageEffectsName, int nextLauer)
		{
			for (int i = 0; i < listData.Count; i++)
			{
				if (listData[i].name == ImageEffectsName)
				{
					listData[i].renderImageQueue = nextLauer;
					SortListQueue();
					break;
				}
			}
		}
	}
}
