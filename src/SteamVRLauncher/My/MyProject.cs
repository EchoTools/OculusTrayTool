using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;

namespace SteamVR.My;

[StandardModule]
[HideModuleName]
internal sealed class MyProject
{
	[MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
	internal sealed class MyWebServices
	{
		public override bool Equals(object o)
		{
			return base.Equals(RuntimeHelpers.GetObjectValue(o));
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		internal new Type GetType()
		{
			return typeof(MyWebServices);
		}

		public override string ToString()
		{
			return base.ToString();
		}

		private static T Create__Instance__<T>(T instance) where T : new()
		{
			if (instance == null)
			{
				return new T();
			}
			return instance;
		}

		private void Dispose__Instance__<T>(ref T instance)
		{
			instance = default;
		}

		public MyWebServices()
		{
		}
	}

	[ComVisible(false)]
	internal sealed class ThreadSafeObjectProvider<T> where T : new()
	{
		[CompilerGenerated]
		[ThreadStatic]
		private static T m_ThreadStaticValue;

		internal T GetInstance
		{
			get
			{
				if (m_ThreadStaticValue == null)
				{
					m_ThreadStaticValue = new T();
				}
				return m_ThreadStaticValue;
			}
		}

		public ThreadSafeObjectProvider()
		{
		}
	}

	private static readonly ThreadSafeObjectProvider<MyComputer> m_ComputerObjectProvider = new ThreadSafeObjectProvider<MyComputer>();

	private static readonly ThreadSafeObjectProvider<MyApplication> m_AppObjectProvider = new ThreadSafeObjectProvider<MyApplication>();

	private static readonly ThreadSafeObjectProvider<User> m_UserObjectProvider = new ThreadSafeObjectProvider<User>();

	private static readonly ThreadSafeObjectProvider<MyWebServices> m_MyWebServicesObjectProvider = new ThreadSafeObjectProvider<MyWebServices>();

	internal static MyComputer Computer
	{
		get
		{
			return m_ComputerObjectProvider.GetInstance;
		}
	}

	internal static MyApplication Application
	{
		get
		{
			return m_AppObjectProvider.GetInstance;
		}
	}

	internal static User User
	{
		get
		{
			return m_UserObjectProvider.GetInstance;
		}
	}

	internal static MyWebServices WebServices
	{
		get
		{
			return m_MyWebServicesObjectProvider.GetInstance;
		}
	}
}
