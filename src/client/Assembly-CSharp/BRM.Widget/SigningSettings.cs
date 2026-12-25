using System;
using UnityEngine;

namespace BRM.Widget
{
	[Serializable]
	public class SigningSettings
	{
		public bool AutomaticSigning;

		[Tooltip("The UUID of the provisioning profile")]
		public string ProvisioningProfile;

		[Tooltip("The name of the provisioning profile")]
		public string ProvisioningProfileSpecifier;
	}
}
