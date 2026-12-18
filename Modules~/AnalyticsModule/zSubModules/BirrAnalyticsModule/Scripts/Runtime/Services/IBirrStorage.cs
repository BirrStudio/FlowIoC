namespace Modules.AnalyticsModule.BirrAnalyticsModule.Services
{
    /// <summary>Where the plug keeps its state and its queue between launches: named text files.</summary>
    public interface IBirrStorage
    {
        /// <summary>The file's text, or empty when there is none.</summary>
        string Read(string name);

        void Write(string name, string text);

        void Delete(string name);
    }
}
