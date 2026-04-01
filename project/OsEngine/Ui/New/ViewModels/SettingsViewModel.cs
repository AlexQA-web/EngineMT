using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Windows;

namespace OsEngine.Ui.New.ViewModels
{
    /// <summary>
    /// ViewModel для настроек приложения.
    /// </summary>
    public partial class SettingsViewModel : BaseViewModel
    {
        // Настройки темы
        [ObservableProperty]
        private string _theme = "Dark";

        // Настройки графиков
        [ObservableProperty]
        private bool _useGreenRedCandles = true;

        [ObservableProperty]
        private double _candleWidth = 8.0;

        [ObservableProperty]
        private double _candleSpacing = 2.0;

        // Настройки таблиц
        [ObservableProperty]
        private int _maxRowsInTables = 1000;

        [ObservableProperty]
        private bool _enableVirtualization = true;

        // Настройки уведомлений
        [ObservableProperty]
        private bool _showNotifications = true;

        [ObservableProperty]
        private bool _playSounds = true;

        // Настройки подключения
        [ObservableProperty]
        private bool _autoConnectOnStartup = false;

        [ObservableProperty]
        private bool _reconnectAutomatically = true;

        // Настройки обновления
        [ObservableProperty]
        private bool _checkForUpdates = true;

        [ObservableProperty]
        private bool _autoUpdate = false;

        public SettingsViewModel()
        {
            // Загружаем настройки из существующих конфигов
            LoadSettings();
            
            // Устанавливаем значения по умолчанию для настроек, которые не зависят от PrimeSettings
            if (string.IsNullOrEmpty(Theme))
                Theme = "Dark";
                
            if (CandleWidth <= 0)
                CandleWidth = 8.0;
                
            if (CandleSpacing <= 0)
                CandleSpacing = 2.0;
                
            if (MaxRowsInTables <= 0)
                MaxRowsInTables = 1000;
                
            if (!UseGreenRedCandles && CandleWidth == 8.0) // Проверяем, не было ли значение изменено
                UseGreenRedCandles = true;
                
            if (!EnableVirtualization && MaxRowsInTables == 1000) // Проверяем, не было ли значение изменено
                EnableVirtualization = true;
                
            if (!AutoConnectOnStartup) // Просто устанавливаем значения по умолчанию для остальных
                AutoConnectOnStartup = false;
                
            if (!ReconnectAutomatically)
                ReconnectAutomatically = true;
                
            if (!CheckForUpdates)
                CheckForUpdates = true;
                
            if (!AutoUpdate)
                AutoUpdate = false;
        }

        [RelayCommand]
        private void Save()
        {
            try
            {
                // Сохранение настроек в конфигурационный файл
                SaveSettings();
                
                // Показываем сообщение об успешном сохранении
                MessageBox.Show("Настройки успешно сохранены!", "Сохранение настроек",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении настроек: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void ResetToDefaults()
        {
            Theme = "Dark";
            UseGreenRedCandles = true;
            CandleWidth = 8.0;
            CandleSpacing = 2.0;
            MaxRowsInTables = 1000;
            EnableVirtualization = true;
            ShowNotifications = true;
            PlaySounds = true;
            AutoConnectOnStartup = false;
            ReconnectAutomatically = true;
            CheckForUpdates = true;
            AutoUpdate = false;
        }

        /// <summary>
        /// Сохранить настройки в файл.
        /// </summary>
        private void SaveSettings()
        {
            // Интеграция с существующими конфигами OsEngine
            // Сохраняем настройки уведомлений в PrimeSettings
            OsEngine.PrimeSettings.PrimeSettingsMaster.ErrorLogMessageBoxIsActive = ShowNotifications;
            OsEngine.PrimeSettings.PrimeSettingsMaster.ErrorLogBeepIsActive = PlaySounds;
            OsEngine.PrimeSettings.PrimeSettingsMaster.TransactionBeepIsActive = PlaySounds;
            
            // Здесь можно добавить сохранение других настроек в соответствующие файлы
            // В реальной реализации нужно использовать PrimeSettings или другие механизмы сохранения
        }

        /// <summary>
        /// Загрузить настройки из файла.
        /// </summary>
        private void LoadSettings()
        {
            // Интеграция с существующими конфигами OsEngine
            // Загружаем настройки уведомлений из PrimeSettings
            ShowNotifications = OsEngine.PrimeSettings.PrimeSettingsMaster.ErrorLogMessageBoxIsActive;
            PlaySounds = OsEngine.PrimeSettings.PrimeSettingsMaster.ErrorLogBeepIsActive;
            
            // Здесь можно добавить загрузку других настроек из соответствующих файлов
        }
    }
}