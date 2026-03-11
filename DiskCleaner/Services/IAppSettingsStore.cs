using DiskCleaner.Models;

namespace DiskCleaner.Services;

public interface IAppSettingsStore
{
    AppSettingsSnapshot Load();

    void Save(AppSettingsSnapshot snapshot);

    string SettingsFilePath { get; }
}