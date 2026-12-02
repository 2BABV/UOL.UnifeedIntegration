namespace UOL.SharedCode.IO
{
	using System;
	using System.IO;
	using System.Reflection;

	public class ApplicationHelper
	{
		public static string AssemblyDirectory
		{
			get
			{
				var assemblyLocation = Assembly.GetExecutingAssembly().Location;
				return Path.GetDirectoryName(assemblyLocation);
			}
		}
	}
}
