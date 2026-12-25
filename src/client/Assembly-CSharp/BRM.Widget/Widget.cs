using UnityEngine;

namespace BRM.Widget
{
	public class Widget : ScriptableObject
	{
		[Tooltip("The Display Name of the Today Extension")]
		[SerializeField]
		private string title;

		[SerializeField]
		[Tooltip("Bundle identifier postfix. This will come after the parents app bundle identifier.")]
		private string bundleId;

		public SigningSettings Signing;

		[SerializeField]
		private string buildNumber;

		[SerializeField]
		private string appGroup;

		[SerializeField]
		private string urlSchemeName;

		public string Title
		{
			get
			{
				if (string.IsNullOrEmpty(title))
				{
					Debug.LogWarning("Title is missing from Today Extension", this);
					return base.name;
				}
				return title;
			}
			set
			{
				title = value;
			}
		}

		public string BundleId
		{
			get
			{
				if (string.IsNullOrEmpty(bundleId))
				{
					Debug.LogWarning("Bundle Id is missing from Today Extension", this);
					return "widget";
				}
				return bundleId;
			}
			set
			{
				bundleId = value;
			}
		}

		public string BuildNumber
		{
			get
			{
				if (string.IsNullOrEmpty(buildNumber))
				{
					Debug.LogWarning("Build Number is missing from Today Extension", this);
					return "1.0";
				}
				return buildNumber;
			}
			set
			{
				buildNumber = value;
			}
		}

		public string AppGroup
		{
			get
			{
				if (string.IsNullOrEmpty(appGroup))
				{
					Debug.LogWarning("App Group is missing from Today Extension", this);
					return "group.default.com";
				}
				return appGroup;
			}
			set
			{
				appGroup = value;
			}
		}

		public string URLSchemeName
		{
			get
			{
				if (string.IsNullOrEmpty(urlSchemeName))
				{
					Debug.LogWarning("URL Scheme Name is missing from Today Extension", this);
					return string.Empty;
				}
				return urlSchemeName;
			}
			set
			{
				urlSchemeName = value;
			}
		}
	}
}
