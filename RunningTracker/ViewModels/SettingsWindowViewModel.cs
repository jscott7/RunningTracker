using ReactiveUI;
using ReactiveUI.Primitives;
using RunningTracker.Models;
using System.Reactive;
using Utilities;

namespace RunningTracker.ViewModels
{
    public class SettingsWindowViewModel : ViewModelBase
    {
        private SettingsData? _settingsData;

        public SettingsWindowViewModel()
        {

            // Behaviours for OK and Cancel Button click
            CancelCommand = ReactiveCommand.Create(() =>
            {
                SettingsData? cancelData = null;
                return cancelData;
            });

            OkCommand = ReactiveCommand.Create(() =>
            {
                if (_settingsData != null)
                {
                    SettingsPersistence.SaveApiKey(ApiKey);
                    SettingsPersistence.SaveLogbookPath(LogbookPath);
                }

                return _settingsData;
            });

            _settingsData = new SettingsData(SettingsPersistence.ApiKey, SettingsPersistence.LogbookPath);
        }

        /// <summary>
        /// Command linked to OK button. Needs to be ReactiveCommand so it can be hooked into Window events.
        /// For example Close
        /// </summary>
        public ReactiveCommand<RxVoid, SettingsData?> OkCommand { get; }

        /// <summary>
        /// Command linked to Cancel button. Needs to be ReactiveCommand so it can be hooked into Window events.
        /// For example Close
        /// </summary>
        public ReactiveCommand<RxVoid, SettingsData?> CancelCommand { get; }

        public string ApiKey
        {
            get { return _settingsData.ApiKey; }
            set { this.RaiseAndSetIfChanged(ref _settingsData.ApiKey, value); }
        }

        public string LogbookPath
        {
            get { return _settingsData.LogbookPath; }
            set { this.RaiseAndSetIfChanged(ref _settingsData.LogbookPath, value); }
        }
    }
}
