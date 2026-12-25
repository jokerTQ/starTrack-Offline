using System.Collections.Generic;
using Game.Res.Character;

namespace Game.Battle.Skill.Cinematic.Snapshot
{
	public sealed class BscCharMaterialSnapshoter : BscSnapshoter<CharRes>
	{
		private Dictionary<CharPartType, string> _partMaterials;

		protected override void OnSnapshot(CharRes target)
		{
			_partMaterials = new Dictionary<CharPartType, string>(CharPartTypeComparer.CommInst);
			using (IEnumerator<KeyValuePair<CharPartType, CharMaterialCtrl>> enumerator = target.IterateMaterialCtrls().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					_partMaterials[enumerator.Current.Key] = enumerator.Current.Value.GetMainMaterialName();
				}
			}
		}

		protected override void OnApply(CharRes target)
		{
			using (Dictionary<CharPartType, string>.Enumerator enumerator = _partMaterials.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (target.Contains(enumerator.Current.Key))
					{
						CharMaterialCtrl materialCtrl = target.GetMaterialCtrl(enumerator.Current.Key);
						if (materialCtrl.HasMaterialToAlter(enumerator.Current.Value))
						{
							materialCtrl.AlterMainMaterial(enumerator.Current.Value);
						}
					}
				}
			}
		}
	}
}
