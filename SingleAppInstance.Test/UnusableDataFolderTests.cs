// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.SingleAppInstance.Test;

using System.Reflection;
using System.Runtime.Loader;

/// <summary>
/// Runs a fresh copy of the library, with its static state not yet initialized, where the
/// application-data folder can't be created (#233), as for a service account or a container UID
/// with an unwritable or missing HOME.
/// </summary>
[TestClass]
[DoNotParallelize]
public class UnusableDataFolderTests
{
	// Linux takes ApplicationData from XDG_CONFIG_HOME when it is set, and otherwise from HOME.
	private const string ConfigVariable = "XDG_CONFIG_HOME";
	private const string HomeVariable = "HOME";

	[TestMethod]
	public void ShouldLaunch_WhenDataFolderCannotBeCreated_ThrowsTheDocumentedExceptionOnEveryCall()
	{
		// macOS doesn't resolve ApplicationData from a HOME set inside the process, so only Linux, where
		// #233 was reported, can point it at a folder that can't be created.
		if (!OperatingSystem.IsLinux())
		{
			Assert.Inconclusive("Only Linux resolves ApplicationData from an in-process HOME or XDG_CONFIG_HOME");
		}

		// A file where the folder should be: nothing can be created beneath it, even by root.
		string blocker = Path.GetTempFileName();
		string? previousConfig = Environment.GetEnvironmentVariable(ConfigVariable);
		string? previousHome = Environment.GetEnvironmentVariable(HomeVariable);
		AssemblyLoadContext context = new(nameof(UnusableDataFolderTests), isCollectible: true);
		try
		{
			Environment.SetEnvironmentVariable(ConfigVariable, Path.Combine(blocker, "config"));
			Environment.SetEnvironmentVariable(HomeVariable, Path.Combine(blocker, "home"));

			Assembly fresh = context.LoadFromAssemblyPath(typeof(SingleAppInstance).Assembly.Location);
			MethodInfo shouldLaunch = fresh.GetType(typeof(SingleAppInstance).FullName!, throwOnError: true)!
				.GetMethod(nameof(SingleAppInstance.ShouldLaunch))!;

			for (int call = 1; call <= 2; call++)
			{
				TargetInvocationException thrown = Assert.ThrowsExactly<TargetInvocationException>(() => shouldLaunch.Invoke(null, null));
				Assert.IsTrue(
					thrown.InnerException is IOException or UnauthorizedAccessException,
					$"Call {call} threw {thrown.InnerException}");
				StringAssert.Contains(thrown.InnerException!.Message, "PID file", $"Call {call}");
			}
		}
		finally
		{
			Environment.SetEnvironmentVariable(ConfigVariable, previousConfig);
			Environment.SetEnvironmentVariable(HomeVariable, previousHome);
			context.Unload();
			File.Delete(blocker);
		}
	}
}
