using Game.Conf;
using Game.Core.Async;
using Game.Core.Common;
using Game.Utility;

namespace Game.Core.Asset
{
	public class AssetOp : AsyncOpBase
	{
		private string _bundleUri;

		private int _bundleVersion;

		private object _assetObj;

		private ExceptionBase _assetException;

		private AssetManager.CbLoad _cb;

		private object[] _cbArgs;

		public AssetUri AssetUri { get; private set; }

		public string BundleHost { get; set; }

		public AssetBundleHolder BundleHolder { get; set; }

		public bool IsFromWWW { get; set; }

		public string BundleUri
		{
			get
			{
				if (AssetUri != null && _bundleUri == null)
				{
					_bundleUri = AssetManager.toFullBundleUri(AssetUri.Uri, BundleHolder);
				}
				return _bundleUri;
			}
		}

		public int BundleVersion
		{
			get
			{
				if (AssetUri != null && _bundleVersion < 0)
				{
					int bundleVersion = 0;
					if (BundleHolder != null)
					{
						string mappingPath = BundleHolder.GetMappingPath(AssetUri.Uri);
						if (!string.IsNullOrEmpty(mappingPath))
						{
							bundleVersion = BundleHolder.GetAssetBundleInfo(mappingPath).Version;
						}
					}
					_bundleVersion = bundleVersion;
				}
				return _bundleVersion;
			}
		}

		public override ExceptionBase Error => (_assetException == null) ? base.InternalError : _assetException;

		public AssetOp(ulong id, float timeout)
			: base(id, timeout)
		{
			AssetUri = null;
			BundleHost = null;
			BundleHolder = null;
			_bundleUri = null;
			_bundleVersion = -1;
			_assetObj = null;
			_assetException = null;
			_cb = null;
			_cbArgs = null;
		}

		public void Done(object assetObj, ExceptionBase assetException)
		{
			_assetObj = assetObj;
			_assetException = assetException;
			Done();
		}

		protected override void OnInit(params object[] args)
		{
			AssetUri assetUri = (AssetUri)args[0];
			AssetManager.CbLoad cb = args[1] as AssetManager.CbLoad;
			object[] cbArgs = args[2] as object[];
			AssetUri = assetUri;
			_cb = cb;
			_cbArgs = cbArgs;
		}

		protected override void OnDone()
		{
			if (_cb != null)
			{
				AssetData assetData = ((_assetObj == null) ? default(AssetData) : new AssetData(_assetObj, AssetUri.Uri, IsFromWWW));
				_cb(assetData, Error, _cbArgs);
			}
		}

		public override string ToString()
		{
			return GlobalFunc.CombineStr("[", GetType().ToString(), ",", AssetUri.Uri, "]");
		}

		private bool DownloadAllPatch()
		{
			ConfigPatch config = BR.GCfgMgr.GetConfig<ConfigPatch>();
			return config.DownloadAllPatch;
		}
	}
}
