using System;
using System.IO;
using System.Text;
using FlowIoC.ConsoleModule;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Services
{
    /// <summary>
    /// Text files in one folder of the app's persistent data. A write goes to a temporary file
    /// first, reaches the disk, and replaces the old one in one rename, so a launch killed or a
    /// device powered off mid-write keeps the previous version - the state file holds the
    /// install_id, and losing it counts the player as a new install.
    /// </summary>
    public class FileBirrStorage : IBirrStorage
    {
        private const string TEMPORARY_SUFFIX = ".tmp";

        private readonly string _folder;

        public FileBirrStorage(string folder) => _folder = folder;

        public string Read(string name)
        {
            try
            {
                string path = Path.Combine(_folder, name);
                string source = HasContent(path) ? path : HasContent(path + TEMPORARY_SUFFIX) ? path + TEMPORARY_SUFFIX : null;
                return source == null ? string.Empty : File.ReadAllText(source);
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
                string temporary = path + TEMPORARY_SUFFIX;
                byte[] bytes = Encoding.UTF8.GetBytes(text ?? string.Empty);

                using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush(true);
                }

                // One rename, never a delete followed by a move: a kill between those two steps left
                // no state file at all, and the next start made a new install_id.
                if (File.Exists(path))
                    File.Replace(temporary, path, null);
                else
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

                if (File.Exists(path + TEMPORARY_SUFFIX))
                    File.Delete(path + TEMPORARY_SUFFIX);
            }
            catch (Exception exception)
            {
                FlowLogger.LogWarning($"FileBirrStorage - could not delete {name}: {exception.Message}");
            }
        }

        /// <summary>
        /// A file worth reading. The temporary one is read only when the real one is missing or
        /// empty: an older build deleted the real file before moving the temporary one over it, and
        /// did so only once the temporary one was whole, so what such a kill left is the newest copy.
        /// </summary>
        private bool HasContent(string path) => File.Exists(path) && new FileInfo(path).Length > 0;
    }
}
