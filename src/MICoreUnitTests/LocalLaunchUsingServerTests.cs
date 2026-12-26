// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Linq;
using MICore;
using Xunit;

namespace MICoreUnitTests
{
    public class LocalLaunchUsingServerTests
    {
        private class TestDebugger : Debugger
        {
            public TestDebugger(LaunchOptions options) : base(options, null)
            {
            }

            public bool UsingServer => IsLocalLaunchUsingServer();
        }

        private static bool IsUsingServer(string serverAddress, params string[] customLaunchSetupCommands)
        {
            var options = new LocalLaunchOptions("/usr/bin/gdb", serverAddress);
            if (customLaunchSetupCommands.Length > 0)
            {
                options.CustomLaunchSetupCommands = new ReadOnlyCollection<LaunchCommand>(customLaunchSetupCommands.Select(c => new LaunchCommand(c)).ToList());
            }
            return new TestDebugger(options).UsingServer;
        }

        [Fact]
        public void TestLocalLaunchUsingServer_ServerAddress()
        {
            Assert.True(IsUsingServer("localhost:3333"));
            Assert.False(IsUsingServer(null));
        }

        [Fact]
        public void TestLocalLaunchUsingServer_CustomRemoteTarget()
        {
            Assert.True(IsUsingServer(null, "-file-exec-and-symbols a.out", "-target-select remote localhost:3333"));
            Assert.True(IsUsingServer(null, "-target-select extended-remote localhost:3333"));
            Assert.True(IsUsingServer(null, "target remote localhost:3333"));
            Assert.True(IsUsingServer(null, "target extended-remote localhost:3333"));
        }

        [Fact]
        public void TestLocalLaunchUsingServer_CustomLocalTarget()
        {
            Assert.False(IsUsingServer(null, "-file-exec-and-symbols a.out", "-target-attach 1234"));
            Assert.False(IsUsingServer(null, "-target-select core core.1234"));
            Assert.False(IsUsingServer(null, "-file-exec-and-symbols remote"));
        }
    }
}
