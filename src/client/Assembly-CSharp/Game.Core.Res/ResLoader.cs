using System.Collections.Generic;
using Game.Core.Asset;
using Game.Core.Common;

namespace Game.Core.Res
{
	public sealed class ResLoader
	{
		private sealed class LoadHandle
		{
			private AssetData[] _dataLoaded;

			private int _dataCounter;

			private CbLoad _cb;

			private object[] _cbArgs;

			public bool IsLoaded => !IsCanceled && _dataCounter == _dataLoaded.Length;

			public bool IsCanceled { get; private set; }

			public LoadHandle(int size, CbLoad cb, object[] cbArgs)
			{
				_dataLoaded = new AssetData[size];
				_dataCounter = 0;
				_cb = cb;
				_cbArgs = cbArgs;
				IsCanceled = false;
			}

			public void Callback(ExceptionBase assetException = null)
			{
				if (_cb != null)
				{
					if (assetException != null)
					{
						_cb(null, assetException, _cbArgs);
					}
					else
					{
						_cb(_dataLoaded, null, _cbArgs);
					}
				}
			}

			public void Cancel()
			{
				IsCanceled = true;
			}

			public void SetLoadedData(int i, AssetData data)
			{
				if (!_dataLoaded[i].IsAvailable)
				{
					_dataLoaded[i] = data;
					_dataCounter++;
				}
			}
		}

		public delegate void CbLoad(AssetData[] assetData, ExceptionBase assetException, object[] args);

		public void Load(IList<AssetUri> uris, CbLoad cb, params object[] args)
		{
			LoadHandle loadHandle = new LoadHandle(uris.Count, cb, args);
			if (uris.Count == 0)
			{
				loadHandle.Callback();
				return;
			}
			for (int i = 0; i < uris.Count; i++)
			{
				BR.GAssetMgr.Load(uris[i], LoadDone, loadHandle, i);
			}
		}

		private void LoadDone(AssetData assetData, ExceptionBase assetException, object[] args)
		{
			LoadHandle loadHandle = (LoadHandle)args[0];
			if (loadHandle.IsCanceled)
			{
				return;
			}
			if (assetException != null)
			{
				if (!loadHandle.IsCanceled)
				{
					loadHandle.Cancel();
					loadHandle.Callback(assetException);
				}
				return;
			}
			int i = (int)args[1];
			loadHandle.SetLoadedData(i, assetData);
			if (loadHandle.IsLoaded)
			{
				loadHandle.Callback();
			}
		}
	}
}
