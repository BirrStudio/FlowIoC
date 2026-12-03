using System.Runtime.CompilerServices;

// The check, the model and the command stay internal; the workspace's test assembly is the one
// reader allowed past that, the way the package's own tests read the package.
[assembly: InternalsVisibleTo("FlowIoC.Dev.Editor.ModuleTests")]
