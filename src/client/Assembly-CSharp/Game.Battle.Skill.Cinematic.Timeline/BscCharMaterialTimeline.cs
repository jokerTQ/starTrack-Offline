using System;
using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Common;
using Game.Battle.Skill.Cinematic.Snapshot;
using Game.Battle.Skill.Cinematic.Util;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Res.Character;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscCharMaterialTimeline : BscTimeline
	{
		[Serializable]
		public sealed class PartMaterial : ICloneable
		{
			[NonEditableField]
			[SerializeField]
			private CharPartType _partType;

			[SerializeField]
			[NonEditableField]
			private string _materialName = string.Empty;

			[SerializeField]
			[NonEditableField]
			private bool _materialPropertiesOverridden;

			[SerializeField]
			[NonEditableField]
			private PartMaterialProperty[] _materialProperties = new PartMaterialProperty[0];

			public CharPartType PartType
			{
				get
				{
					return _partType;
				}
				set
				{
					_partType = value;
				}
			}

			public string MaterialName
			{
				get
				{
					return _materialName;
				}
				set
				{
					_materialName = value;
				}
			}

			public bool MaterialPropertiesOverridden
			{
				get
				{
					return _materialPropertiesOverridden;
				}
				set
				{
					_materialPropertiesOverridden = value;
				}
			}

			public PartMaterialProperty[] MaterialProperties
			{
				get
				{
					return _materialProperties;
				}
				set
				{
					_materialProperties = value;
				}
			}

			public object Clone()
			{
				return MemberwiseClone();
			}
		}

		[Serializable]
		public sealed class PartMaterialProperty : ICloneable
		{
			public enum PartMaterialPropertyType
			{
				Color,
				Float
			}

			[SerializeField]
			[NonEditableField]
			private string _propertyName = string.Empty;

			[SerializeField]
			[NonEditableField]
			private PartMaterialPropertyType _propertyType;

			[NonEditableField]
			[SerializeField]
			private BscTweenableColor[] _colorValues = new BscTweenableColor[0];

			[SerializeField]
			[NonEditableField]
			private float _floatValue;

			public string PropertyName
			{
				get
				{
					return _propertyName;
				}
				set
				{
					_propertyName = value;
				}
			}

			public PartMaterialPropertyType PropertyType
			{
				get
				{
					return _propertyType;
				}
				set
				{
					_propertyType = value;
				}
			}

			public BscTweenableColor[] ColorValues
			{
				get
				{
					return _colorValues;
				}
				set
				{
					_colorValues = value;
				}
			}

			public float FloatValue
			{
				get
				{
					return _floatValue;
				}
				set
				{
					_floatValue = value;
				}
			}

			public object Clone()
			{
				return MemberwiseClone();
			}
		}

		private CharRes _charRes;

		private Dictionary<PartMaterialProperty, BscColorTweener> _colorTweeners;

		public override bool AutoRollbackSupport => true;

		public override bool ConcurrencySupport => false;

		public PartMaterial[] PartMaterials { get; set; }

		public BscCharMaterialTimeline(BscCharMaterialTimelineData data = null)
			: base(BscTimelineType.CharMaterial, data)
		{
			_charRes = null;
			_colorTweeners = null;
			PartMaterials = ((!(data != null) || data.PartMaterials == null) ? new PartMaterial[0] : data.PartMaterials.ToCloneArray());
		}

		public new CharRes GetAffectedTarget()
		{
			CharRes charRes = BscUtil.TryGetComponent<CharRes>(base.GetAffectedTarget());
			if (charRes == null)
			{
				Log.Warn("No '{0}' component found at target '{1}'", typeof(CharRes).Name, base.ParentTrack.AffectedTargetUid);
			}
			return charRes;
		}

		public override IList<IBscSnapshoter> GetRollbackSnapshoters()
		{
			return new IBscSnapshoter[1]
			{
				new BscCharMaterialSnapshoter()
			};
		}

		protected override void OnTimelineReset()
		{
			_charRes = null;
			_colorTweeners = null;
		}

		protected override void OnTimelineEnter()
		{
			_charRes = GetAffectedTarget();
			if (!(_charRes == null))
			{
				_colorTweeners = new Dictionary<PartMaterialProperty, BscColorTweener>();
				MapPartMaterials(delegate(PartMaterial material, CharMaterialCtrl materialCtrl)
				{
					materialCtrl.AlterMainMaterial(material.MaterialName);
				});
			}
		}

		protected override void OnTimelineTick()
		{
			if (_charRes == null)
			{
				return;
			}
			MapPartMaterials(delegate(PartMaterial material, CharMaterialCtrl materialCtrl)
			{
				if (material.MaterialPropertiesOverridden)
				{
					for (int i = 0; i < material.MaterialProperties.Length; i++)
					{
						PartMaterialProperty partMaterialProperty = material.MaterialProperties[i];
						if (materialCtrl.renderer.material.HasProperty(partMaterialProperty.PropertyName))
						{
							switch (partMaterialProperty.PropertyType)
							{
							case PartMaterialProperty.PartMaterialPropertyType.Color:
								UpdateColorProperty(partMaterialProperty, materialCtrl);
								break;
							case PartMaterialProperty.PartMaterialPropertyType.Float:
								UpdateFloatProperty(partMaterialProperty, materialCtrl);
								break;
							}
						}
					}
				}
			});
		}

		protected override BscTimelineData OnSerialize()
		{
			BscCharMaterialTimelineData bscCharMaterialTimelineData = ScriptableObject.CreateInstance<BscCharMaterialTimelineData>();
			bscCharMaterialTimelineData.PartMaterials = PartMaterials.ToCloneArray();
			return bscCharMaterialTimelineData;
		}

		private void UpdateColorProperty(PartMaterialProperty p, CharMaterialCtrl materialCtrl)
		{
			if (!_colorTweeners.TryGetValue(p, out var value))
			{
				value = new BscColorTweener(p.ColorValues);
				_colorTweeners[p] = value;
			}
			Color color = value.Tween(base.NormalizedTime);
			materialCtrl.renderer.material.SetColor(p.PropertyName, color);
		}

		private void UpdateFloatProperty(PartMaterialProperty p, CharMaterialCtrl materialCtrl)
		{
			materialCtrl.renderer.material.SetFloat(p.PropertyName, p.FloatValue);
		}

		private void MapPartMaterials(Action<PartMaterial, CharMaterialCtrl> func)
		{
			for (int i = 0; i < PartMaterials.Length; i++)
			{
				PartMaterial partMaterial = PartMaterials[i];
				if (_charRes.Contains(partMaterial.PartType))
				{
					CharMaterialCtrl materialCtrl = _charRes.GetMaterialCtrl(partMaterial.PartType);
					if (materialCtrl.HasMaterialToAlter(partMaterial.MaterialName))
					{
						func(partMaterial, materialCtrl);
					}
				}
			}
		}
	}
}
