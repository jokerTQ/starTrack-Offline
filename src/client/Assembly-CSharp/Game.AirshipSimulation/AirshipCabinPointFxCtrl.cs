using Game.Res.Audio;
using TitanUtil;
using UnityEngine;

namespace Game.AirshipSimulation
{
	public class AirshipCabinPointFxCtrl : MonoBehaviour
	{
		public enum Info
		{
			Unlock,
			Review,
			Build
		}

		private const string FX_BUILD = "build";

		private const string FX_REVIEW = "review";

		private const string FX_UNLOCK = "unlock";

		private const string FX_DISABLE = "disable";

		[SerializeField]
		private Info _fxShow;

		[SerializeField]
		private Transform _fxObjParent;

		private Transform lastParent;

		private AudioPlayCtrl selectCabinAudio;

		private bool isShowing;

		public Info FxShow
		{
			get
			{
				return _fxShow;
			}
			set
			{
				_fxShow = value;
				SetValue();
			}
		}

		private void OnDestroy()
		{
			if (selectCabinAudio != null)
			{
				Object.Destroy(selectCabinAudio.gameObject);
				selectCabinAudio = null;
			}
		}

		private void Awake()
		{
			AudioUtil.LoadSfx(106, autoPlay: false, CbLoadedSelectCabinAudio);
			SetFxObjActive("disable", active: true);
		}

		public void Show(Transform parentTransf, float offsetX)
		{
			if (parentTransf != null && lastParent != parentTransf)
			{
				Transform transform = base.transform;
				if (!transform.gameObject.activeInHierarchy)
				{
					return;
				}
				transform.SetParent(parentTransf);
				transform.localPosition = Vector3.right * offsetX;
				transform.localRotation = Quaternion.identity;
				transform.localScale = Vector3.one;
				lastParent = parentTransf;
				if (selectCabinAudio != null)
				{
					selectCabinAudio.Play();
				}
			}
			else if (!isShowing)
			{
				Transform transform2 = base.transform;
				transform2.localPosition = Vector3.right * offsetX;
				transform2.localRotation = Quaternion.identity;
				transform2.localScale = Vector3.one;
				if (selectCabinAudio != null)
				{
					selectCabinAudio.Play();
				}
			}
			isShowing = true;
		}

		public void Hide()
		{
			if (isShowing)
			{
				base.transform.position = Vector3.up * 5000f;
				isShowing = false;
			}
		}

		private void SetValue()
		{
			SetFxObjActive("build", active: false);
			SetFxObjActive("review", active: false);
			SetFxObjActive("unlock", active: false);
			switch (_fxShow)
			{
			case Info.Unlock:
				SetFxObjActive("unlock", active: true);
				break;
			case Info.Review:
				SetFxObjActive("review", active: true);
				break;
			case Info.Build:
				SetFxObjActive("build", active: true);
				break;
			}
		}

		private void CbLoadedSelectCabinAudio(AudioPlayCtrl playCtrl)
		{
			if (selectCabinAudio == null)
			{
				GameObject gameObject = Object.Instantiate(playCtrl.gameObject) as GameObject;
				gameObject.transform.parent = base.transform;
				selectCabinAudio = gameObject.GetComponent<AudioPlayCtrl>();
			}
			else
			{
				Log.Warn("selectCabinAudio != null");
			}
		}

		private void SetFxObjActive(string objBaseName, bool active)
		{
			string text = $"{objBaseName}_{BR.Lang.ToString()}";
			Transform transform = _fxObjParent.FindChild(text);
			if (transform != null)
			{
				transform.gameObject.SetGoActive(active);
			}
		}
	}
}
