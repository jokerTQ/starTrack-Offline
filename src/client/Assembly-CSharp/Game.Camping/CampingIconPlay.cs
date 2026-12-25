using Game.Gui.Component.Common;
using TitanUtil;
using UnityEngine;

namespace Game.Camping
{
	public class CampingIconPlay : MonoBehaviour
	{
		[SerializeField]
		private UIElasticity _startElasticity;

		[SerializeField]
		private UIElasticity _loopElasticity;

		[SerializeField]
		private UIElasticity _endElasticity;

		private bool _lackElastComp;

		private bool _startDone;

		private bool _endDone;

		public bool IconHided { get; private set; }

		private void Awake()
		{
			_lackElastComp = _startElasticity == null || _loopElasticity == null || _endElasticity == null;
			if (_lackElastComp)
			{
				Log.Error("{0} lack of UIElasticity component, please check.", base.gameObject.name);
				base.enabled = false;
			}
			else
			{
				IconHided = true;
				_startElasticity.enabled = false;
				_loopElasticity.enabled = false;
				_endElasticity.enabled = false;
			}
		}

		private void Start()
		{
			if (!_lackElastComp)
			{
				_startElasticity.OnEndPlay = StartElasticityDone;
				_endElasticity.OnEndPlay = EndElasticityDone;
			}
		}

		private void StartElasticityDone()
		{
			if (!_lackElastComp)
			{
				_loopElasticity.enabled = true;
				_startElasticity.enabled = false;
			}
		}

		private void EndElasticityDone()
		{
			if (!_lackElastComp)
			{
				_endElasticity.enabled = false;
				IconHided = true;
			}
		}

		public void ShowIcon(bool b)
		{
			if (_lackElastComp)
			{
				return;
			}
			if (b)
			{
				if (!_startDone)
				{
					_startDone = true;
					_endDone = false;
					IconHided = false;
					_startElasticity.enabled = true;
					_loopElasticity.enabled = false;
					_endElasticity.enabled = false;
					_startElasticity.Play();
				}
			}
			else if (!_endDone)
			{
				_startDone = false;
				_endDone = true;
				_startElasticity.enabled = false;
				_loopElasticity.enabled = false;
				_endElasticity.enabled = true;
				_endElasticity.Play();
			}
		}
	}
}
