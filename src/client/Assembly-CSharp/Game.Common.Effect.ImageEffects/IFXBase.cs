using UnityEngine;

namespace Game.Common.Effect.ImageEffects
{
	public abstract class IFXBase : MonoBehaviour
	{
		[HideInInspector]
		public int renderImageQueue;

		private bool _useRenderImage;

		private bool _Start = true;

		public abstract int DefaultRenderImageQueue { get; }

		public abstract string DefaultRenderImageName { get; }

		protected virtual void OnImageFXAwake()
		{
		}

		protected virtual void OnImageFXEnable()
		{
		}

		protected virtual void OnImageFXDisable()
		{
		}

		public abstract void OnImageFXRenderImage(RenderTexture source, RenderTexture destination);

		private void Awake()
		{
			Init();
			OnImageFXAwake();
		}

		private void OnEnable()
		{
			_Start = true;
			OnImageFXEnable();
			InitQueue();
		}

		private void OnDisable()
		{
			_Start = false;
			InitQueue();
			OnImageFXDisable();
		}

		private void OnRenderImage(RenderTexture source, RenderTexture destination)
		{
			if (_useRenderImage)
			{
				Graphics.Blit(source, destination);
			}
			else
			{
				OnImageFXRenderImage(source, destination);
			}
		}

		private void Init()
		{
			if (renderImageQueue == 0)
			{
				renderImageQueue = DefaultRenderImageQueue;
			}
		}

		private void InitQueue()
		{
			RenderImageQueueCtrl component = GetComponent<RenderImageQueueCtrl>();
			if (component != null)
			{
				component.InitList();
			}
		}

		public void SetUseRenderImageQueue(bool Bool)
		{
			_useRenderImage = Bool;
		}

		public bool GetStart()
		{
			return _Start;
		}
	}
}
