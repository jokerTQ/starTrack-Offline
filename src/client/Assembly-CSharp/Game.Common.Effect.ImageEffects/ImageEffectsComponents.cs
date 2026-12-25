namespace Game.Common.Effect.ImageEffects
{
	public sealed class ImageEffectsComponents
	{
		public IFXBase fxComponent;

		public string name;

		private int _prevRenderImageQueue;

		public int renderImageQueue;

		public ImageEffectsComponents(IFXBase fxComponent)
		{
			this.fxComponent = fxComponent;
			name = fxComponent.DefaultRenderImageName;
			renderImageQueue = fxComponent.renderImageQueue;
			_prevRenderImageQueue = 0;
		}

		public bool ChangeRenderImageQueue()
		{
			if (renderImageQueue != _prevRenderImageQueue)
			{
				if (renderImageQueue < 0)
				{
					renderImageQueue = 0;
				}
				_prevRenderImageQueue = renderImageQueue;
				fxComponent.renderImageQueue = renderImageQueue;
				return true;
			}
			return false;
		}
	}
}
