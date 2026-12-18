using System;
using System.IO;
using FlowIoC.ConsoleModule;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Services
{
    /// <summary>
    /// Text files in one folder of the app's persistent data. A write goes to a temporary file
    /// first and replaces the old one, so a launch killed mid-write keeps the previous version.
    /// </summary>
    public class FileBirrStorage : IBirrStorage
    {
        private readonly string _folder;

        public FileBirrStorage(string folder) => _folder = folder;

        public string Read(string name)
        {
            try
            {
                string path = Path.Combine(_folder, name);
                return File.Exists(path) ? File.ReadAllText(path) : string.Empty;
            }
            catch (Exception exception)
            {
                FlowLogger.LogWarning($"FileBirrStorage - could not read {name}: {exception.Message}");
                return string.Empty;
            }
        }

        public void Write(string name, string text)
        {
            try
            {
                Directory.CreateDirectory(_folder);
                string path = Path.Combine(_folder, name);
                string temporary = path + ".tmp";
                File.WriteAllText(temporary, text);

                if (File.Exists(path))
                    File.Delete(path);

                File.Move(temporary, path);
            }
            catch (Exception exception)
            {
                FlowLogger.LogWarning($"FileBirrStorage - could not write {name}: {exception.Message}");
            }
        }

        public void Delete(string name)
        {
            try
            {
                string path = Path.Combine(_folder, name);

                if (File.Exists(path))
                    File.Delete(path);
            }
            catch (Exception exception)
            {
                FlowLogger.LogWarning($"FileBirrStorage - could not delete {name}: {exception.Message}");
            }
        }
    }
}
