using System;
using TitanUtil;

namespace Game.Core.Common
{
	public abstract class ExceptionBase : Exception
	{
		private int _no;

		private string _message;

		public int No => _no;

		public override string Message => $"(0x{_no:X4}) {_message}";

		public ExceptionBase(int no, params object[] args)
		{
			string text = string.Empty;
			try
			{
				text = ToMessage(no, args);
			}
			catch (Exception ex)
			{
				Log.Error("{0}", ex.ToString());
			}
			finally
			{
				_no = no;
				_message = text;
			}
		}

		protected abstract string ToMessage(int no, params object[] args);
	}
}
