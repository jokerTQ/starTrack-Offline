namespace BiliSdk
{
	public abstract class SdkParamInterFace
	{
		public virtual string MERCHANT_ID { get; private set; }

		public virtual string APP_ID { get; private set; }

		public virtual string SERVER_ID { get; private set; }

		public virtual string APP_KEY { get; private set; }

		public virtual string SANDBOX_KEY { get; private set; }

		public virtual string SERVER_NAME { get; private set; }

		public virtual string TALKING_DATA_APP_KEY { get; private set; }
	}
}
