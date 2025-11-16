using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

internal class Class14
{
	private static Hashtable hashtable_0;

	private static Hashtable hashtable_1;

	private static bool bool_0;

	private static bool bool_1;

	private static Assembly smethod_0(object object_0, ResolveEventArgs resolveEventArgs_0)
	{
		lock (hashtable_0)
		{
			string text = resolveEventArgs_0.Name.Trim();
			object obj = hashtable_0[text];
			if (obj == null)
			{
				try
				{
					string text2 = smethod_1(text);
					Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
					foreach (Assembly assembly in assemblies)
					{
						if (assembly.GetName().Name.ToUpper() == text2.ToUpper())
						{
							if (!bool_0)
							{
								return assembly;
							}
							if (text.Contains(assembly.GetName().Version.ToString()))
							{
								return assembly;
							}
						}
					}
				}
				catch
				{
				}
			}
			if (obj == null)
			{
				try
				{
					RSACryptoServiceProvider.UseMachineKeyStore = true;
					string text3 = smethod_1(text);
					byte[] bytes = Encoding.Unicode.GetBytes(text3);
					string text4 = "b0494a1f-4bd3-" + Convert.ToBase64String(Class8.smethod_9(bytes));
					Stream manifestResourceStream = typeof(Class14).Assembly.GetManifestResourceStream(text4);
					if (manifestResourceStream != null)
					{
						try
						{
							Class8.Class11 @class = new Class8.Class11(manifestResourceStream);
							@class.method_0().Position = 0L;
							byte[] array = new byte[manifestResourceStream.Length];
							@class.method_2(array, 0, array.Length);
							@class.method_4();
							bool flag = false;
							Assembly assembly2 = null;
							try
							{
								assembly2 = Assembly.Load(array);
							}
							catch (FileLoadException)
							{
								flag = true;
							}
							catch (BadImageFormatException)
							{
								flag = true;
							}
							if (flag)
							{
								string text5 = Path.Combine(Path.Combine(Path.GetTempPath(), text4), text3 + ".dll");
								if (!File.Exists(text5) || !hashtable_1.ContainsKey(text5))
								{
									try
									{
										hashtable_1[text5] = null;
										if (!Directory.Exists(Path.GetDirectoryName(text5)))
										{
											Directory.CreateDirectory(Path.GetDirectoryName(text5));
										}
										FileStream fileStream = new FileStream(text5, FileMode.Create, FileAccess.Write);
										fileStream.Write(array, 0, array.Length);
										fileStream.Close();
									}
									catch (Exception)
									{
									}
								}
								assembly2 = Assembly.LoadFile(text5);
								hashtable_0.Add(text, assembly2);
							}
							else
							{
								hashtable_0.Add(text, assembly2);
							}
							return assembly2;
						}
						catch (Exception)
						{
						}
					}
				}
				catch (Exception)
				{
				}
				return null;
			}
			return (Assembly)obj;
		}
	}

	private static string smethod_1(string string_0)
	{
		string text = string_0.Trim();
		int num = text.IndexOf(',');
		if (num >= 0)
		{
			text = text.Substring(0, num);
		}
		return text;
	}

	static Class14()
	{
		hashtable_0 = new Hashtable();
		hashtable_1 = new Hashtable();
		bool_0 = false;
		bool_1 = false;
	}
}
