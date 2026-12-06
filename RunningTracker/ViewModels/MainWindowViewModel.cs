using MsBox.Avalonia;
using MsBox.Avalonia.Dto;
using MsBox.Avalonia.Enums;
using ReactiveUI;
using ReactiveUI.Binding;
using SportTracksXmlReader;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Utilities;

namespace RunningTracker.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private string? _selectedActivityDate;
        private string? _selectedActivityDetails;
        private Logbook? _logbook;

        public MainWindowViewModel()
        {
            ShowDialog = new Interaction<SettingsWindowViewModel, Models.SettingsData?>();
            ShowImportActivitiesDialog = new Interaction<ImportActivitiesWindowViewModel, Models.ImportedActivitesData?>();

            LoadMapCommand = ReactiveCommand.Create(async () => await LoadActivity());
            SettingsCommand = ReactiveCommand.Create(async () => await OpenSettings());
            ImportActivitiesCommand = ReactiveCommand.Create(async () => await OpenImportActivities());
            SaveActivitiesCommand = ReactiveCommand.Create(() => SaveActivities());

            try
            {
                LoadLogbook();           
            }
            catch (Exception)
            {
                ShowErrorMessage();
            }
        }

        public ICommand LoadMapCommand { get; }

        public ICommand SettingsCommand { get; }

        public ICommand ImportActivitiesCommand { get; }

        public ICommand SaveActivitiesCommand { get; }

        public Interaction<SettingsWindowViewModel, Models.SettingsData?> ShowDialog { get; }

        public Interaction<ImportActivitiesWindowViewModel, Models.ImportedActivitesData?> ShowImportActivitiesDialog { get; }

        public async Task OpenSettings()
        {
            var settings = new SettingsWindowViewModel();
            await ShowDialog.Handle(settings);
        }

        public async Task OpenImportActivities()
        {
            var importActivitesViewModel = new ImportActivitiesWindowViewModel();
            await ShowImportActivitiesDialog.Handle(importActivitesViewModel);
        }

        public async Task LoadActivity()
        {
            MapPanels.Clear();
            if (_selectedActivityDate is string selectedActivityDate)
            {
                var selectedActivity = _logbook.Activities.First(a => a.StartTime == DateTime.Parse(selectedActivityDate));
                var distance = (float)Math.Floor(selectedActivity.TotalDistance);
                var timespan = TimeSpan.FromSeconds(selectedActivity.TotalTime);
                SelectedActivityDetails = $"Time : {selectedActivity.StartTime} Distance : {distance}m TotalTime : {timespan.Hours}h {timespan.Minutes}m {timespan.Seconds}s";
                var gpsRoute = selectedActivity.GPSRoute;
                gpsRoute.DecodeBinaryData();
                MapPanels.Add(new StaticPanelViewModel(gpsRoute));

                var bitmapLoad = new List<Task>();
                foreach (var panel in MapPanels)
                {
                    bitmapLoad.Add(panel.LoadBitmap());
                }

                await Task.WhenAll(bitmapLoad);
            }
        }

        public string? SelectedActivityDate
        {
            get => _selectedActivityDate;
            set => this.RaiseAndSetIfChanged(ref _selectedActivityDate, value);
        }

        public string? SelectedActivityDetails
        {
            get => _selectedActivityDetails;
            set => this.RaiseAndSetIfChanged(ref _selectedActivityDetails, value);
        }

        public ObservableCollection<StaticPanelViewModel> MapPanels { get; } = new();

        public ObservableCollection<string> ActivityDates { get; } = new();

        public void LoadActivity(string path)
        {
            var fitDeserializer = new FitDeserializer();
            fitDeserializer.DeserializeAndAddToLogbook(_logbook, path);
            RefreshActivities();
        }

        public void LoadLogbook()
        {
            _logbook = Persistence.LoadLogbook(SettingsPersistence.LogbookPath);

            if (_logbook != null)
            {
                RefreshActivities();
            }
        }

        public void RefreshActivities()
        {
            ActivityDates.Clear();

            var activityDates = new List<string>();
            var sortedActivities = _logbook.Activities
                .OrderBy(o => o.StartTime)
                .Skip(_logbook.Activities.Length - 10)
                .ToList();

            foreach (var activity in sortedActivities)
            {
                activityDates.Add(activity.StartTime.ToString("yyyy-MM-dd HH:mm:ss"));
            }

            // Add all elements in descending order to the existing ActivityDates collection
            foreach (var date in activityDates.OrderByDescending(i => i))
            {
                ActivityDates.Add(date);
            }
        }

        void SaveActivities()
        {
            if (_logbook != null)
            {
                Persistence.SaveLogbook(_logbook, SettingsPersistence.LogbookPath);
            }
        }

        private async void ShowErrorMessage()
        {
            var box = MessageBoxManager.GetMessageBoxStandard(new MessageBoxStandardParams
            {
                ButtonDefinitions = ButtonEnum.Ok,
                ContentTitle = "Error",
                ContentMessage = "Failed to load the logbook. Please check the logbook path in settings.",
                Icon = Icon.Error,
                Topmost = true,
                ShowInCenter = true
            });

            var result = await box.ShowAsync();
        }
    }
}
