using System.Collections.Generic;

namespace Game.Role.Formula
{
	public class KizunaFormulaSelector
	{
		private delegate KizunaFormulaBase Switcher(int formulaType);

		private Dictionary<int, KizunaFormulaBase> _formulaCache;

		public KizunaFormulaSelector()
		{
			_formulaCache = new Dictionary<int, KizunaFormulaBase>();
		}

		public KizunaFormulaBase GetKizunaFormula(int crewFormulaType)
		{
			return GetFormula(crewFormulaType, SwitchFormula);
		}

		private KizunaFormulaBase SwitchFormula(int formulaType)
		{
			if (formulaType == 1)
			{
				return new KizunaFormula1();
			}
			return new KizunaFormula1();
		}

		private KizunaFormulaBase GetFormula(int formulaType, Switcher switcher)
		{
			if (!_formulaCache.ContainsKey(formulaType))
			{
				KizunaFormulaBase value = switcher(formulaType);
				_formulaCache.Add(formulaType, value);
			}
			return _formulaCache[formulaType];
		}
	}
}
