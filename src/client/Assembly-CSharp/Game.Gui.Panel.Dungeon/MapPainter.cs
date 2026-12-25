using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Gui.Panel.Dungeon.Layer;
using Game.Gui.Panel.Dungeon.Request;
using UnityEngine;

namespace Game.Gui.Panel.Dungeon
{
	public class MapPainter : MonoBehaviour
	{
		private const float _UPDATE_TICK = 0.5f;

		[SerializeField]
		private Texture _maskTexture;

		[SerializeField]
		private UITexture _uiTexture;

		[SerializeField]
		private int _mapSize = 21;

		[SerializeField]
		private int _scaleSize = 10;

		[SerializeField]
		private float _alpha = 0.5f;

		[SerializeField]
		private bool _useMapScroller;

		[SerializeField]
		private List<DungeonMapSetting> _mapSettings;

		private Material _mapMaterial;

		private MapInfoCollector _mapInfoCollector;

		private List<BaseDrawer> _handlers = new List<BaseDrawer>();

		private IMapScroller _mapScroller;

		private bool _inited;

		private float _updateTime = -5f;

		public void SetData()
		{
			if (!_inited)
			{
				_inited = true;
				Init();
			}
			_mapInfoCollector.SetData();
			_mapScroller.SetMapInfo(_mapInfoCollector);
			GenerateSettingHandler();
			InitHandlers();
			AddListener();
		}

		public void Clear()
		{
			RemoveListener();
		}

		private void Awake()
		{
		}

		private void Start()
		{
			UpdatePaint();
		}

		private void Update()
		{
			UpdatePaint();
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				_mapScroller = null;
				RemoveDrawer();
				ClearMapInfo();
				RemoveMaterial();
			}
		}

		private void Init()
		{
			_mapInfoCollector = new MapInfoCollector(_mapSize);
			ResetScaleSize();
			BuildMaterial();
			CreateMapScroller();
			_updateTime = -5f;
		}

		private void CreateMapScroller()
		{
			if (_useMapScroller)
			{
				_mapScroller = new MapScroller(base.gameObject, _scaleSize);
			}
			else
			{
				_mapScroller = new NoneScroller();
			}
		}

		private void AddListener()
		{
		}

		private void RemoveListener()
		{
			if (_mapInfoCollector == null)
			{
			}
		}

		public void UpdatePaint()
		{
			if (!(_updateTime > Time.time) && _mapInfoCollector != null)
			{
				_updateTime = Time.time + 0.5f;
				if (_mapInfoCollector.HasDataSetting())
				{
					OnUpdateMap();
					_mapScroller.Update();
				}
			}
		}

		private void MapHandlers(Action<BaseDrawer> act)
		{
			_handlers.Map(act);
		}

		private void GenerateSettingHandler()
		{
			LayerHandlerFactory layerHandlerFactory = new LayerHandlerFactory(_mapInfoCollector, _mapSize);
			for (int i = 0; i < _mapSettings.Count; i++)
			{
				DungeonMapSetting setting = _mapSettings[i];
				BaseDrawer handler = layerHandlerFactory.GetHandler(setting.drawType);
				handler.AddSetting(setting);
			}
			_handlers = layerHandlerFactory.GetHandlers();
		}

		private void InitHandlers()
		{
			MapHandlers(delegate(BaseDrawer handler)
			{
				handler.Init(_mapMaterial);
			});
		}

		private void ResetScaleSize()
		{
			int num = _mapSize * _scaleSize;
			_uiTexture.width = num;
			_uiTexture.height = num;
		}

		private void BuildMaterial()
		{
			_mapMaterial = new Material(Shader.Find("Unlit/Mini Large Map"));
			_mapMaterial.SetTexture("_clip", _maskTexture);
			_mapMaterial.SetColor("_Color", new Color(1f, 1f, 1f, _alpha));
			_uiTexture.material = _mapMaterial;
		}

		protected void OnUpdateMap()
		{
			MapHandlers(delegate(BaseDrawer handler)
			{
				handler.Update();
			});
		}

		private void RemoveDrawer()
		{
			MapHandlers(delegate(BaseDrawer drawer)
			{
				drawer.Destroy();
			});
			_handlers.Clear();
			_handlers = null;
		}

		private void ClearMapInfo()
		{
			if (_mapInfoCollector != null)
			{
				_mapInfoCollector.Clear();
			}
			_mapInfoCollector = null;
		}

		private void RemoveMaterial()
		{
			if (_mapMaterial != null)
			{
				UnityEngine.Object.DestroyImmediate(_mapMaterial);
			}
			_mapMaterial = null;
		}
	}
}
