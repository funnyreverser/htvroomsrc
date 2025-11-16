using System;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;

namespace HTSharedResources;

public static class HTFormsUtils
{
	private static readonly string string_0;

	public static DialogResult ShowMsgBox(string string_1, MessageBoxIcon messageBoxIcon_0 = MessageBoxIcon.Hand, MessageBoxButtons messageBoxButtons_0 = MessageBoxButtons.OK)
	{
		return MessageBox.Show(string_1, Application.ProductName, messageBoxButtons_0, messageBoxIcon_0);
	}

	public static void ConfigureValidationCallback()
	{
		ServicePointManager.Expect100Continue = true;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
		ServicePointManager.CheckCertificateRevocationList = true;
		ServicePointManager.ServerCertificateValidationCallback = delegate(object sender, X509Certificate cert, X509Chain chain, SslPolicyErrors error)
		{
			try
			{
				if (error != SslPolicyErrors.None)
				{
					return false;
				}
				X509ChainElementEnumerator enumerator = chain.ChainElements.GetEnumerator();
				do
				{
					if (!enumerator.MoveNext())
					{
						return false;
					}
				}
				while (!enumerator.Current.Certificate.Issuer.Equals(string_0));
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		};
	}

	static HTFormsUtils()
	{
		string_0 = "CN=R3, O=Let's Encrypt, C=US";
	}
}
