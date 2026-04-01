# AGENT.md — Ограничения для AI-агента

## Компиляция для проверки на ошибки после каждого действия!!!
## Выполнил пункт задачи, ПЕРЕПРОВЕРЬ что все правильно привязано и UI корректно отображает в коде!!!

## Жёсткие ограничения

## TimeFrame enum — полный список значений
Источник: OsEngine/OsData/OsDataSetUi.xaml (все чекбоксы таймфреймов)

Подтверждённые значения:
  Sec1, Sec2, Sec5, Sec10, Sec15, Sec20, Sec30
  Min1, Min2, Min5, Min10, Min15, Min30
  Hour1, Hour2, Hour4
  Day

НЕ существуют: Week, Month, Hour3, Hour6, Hour8, Hour12

Маппинг строк для GetTimeFrameEnum():
  "S1"  → Sec1  | "S5"  → Sec5  | "S30" → Sec30
  "M1"  → Min1  | "M5"  → Min5  | "M30" → Min30
  "H1"  → Hour1 | "H2"  → Hour2 | "H4"  → Hour4
  "D1"  → Day

### Запрещено:
- ❌ Изменять файлы вне папки `Ui/New/` без явного запроса пользователя
- ❌ Трогать бизнес-логику: `Engine/`, `Connectors/`, `Robots/`, `Entity/`
- ❌ Удалять старые WinForms-окна до полной замены
- ❌ Изменять интерфейсы `IServer`, `IIndicator`, `IBotTab`
- ❌ Модифицировать JSON/ini конфиги OsEngine (формат должен остаться совместимым)

### Обязательно:
- ✅ Все ViewModel наследуют от `BaseViewModel`
- ✅ Все обновления коллекций — через `SafeAdd`/`SafeUpdate`/`SafeRemove`
- ✅ Все открытия вкладок — через `INavigationService`
- ✅ Все новые файлы — в папке `Ui/New/`
- ✅ Использовать DI для создания ViewModel
- ✅ Thread-safe обновление UI через `Dispatcher.InvokeAsync`

## Работа с незнакомым API — жёсткие правила

### Запрещено
- НЕ писать вызовы методов/свойств если не видел их в исходниках проекта
- НЕ угадывать сигнатуры конструкторов — только из реальных файлов
- НЕ предполагать что класс реализует интерфейс (IDisposable, IServer и т.д.)
  без проверки
- НЕ использовать методы внешних библиотек (ScottPlot, AvalonDock) по памяти —
  версии меняют API

### Обязательно перед написанием кода
Если нужно использовать класс OsEngine — сначала прочитать его исходник:
- grep по имени класса в project/OsEngine/
- Открыть файл и проверить публичные методы/конструкторы/свойства
- Только после этого писать вызов

### При неизвестном API — явная заглушка
Если исходник недоступен — писать:
```csharp
// TODO: проверить реальную сигнатуру WinFormsChartPainter
// Найти в: OsEngine/Charts/CandleChart/WinFormsChartPainter.cs
_windowsFormsHost.Child = _painter.GetChart(); // имя метода под вопросом
```
Не компилируемый код с заглушкой лучше компилируемого с выдуманным API.

### Частые ошибки которые уже были в этом проекте
- `MarketDepth.SecurityName` → правильно `MarketDepth.SecurityNameCode`
- `WinFormsChartPainter` не является `System.Windows.Forms.Control`
- `WinFormsChartPainter` не реализует `IDisposable`
- `CandleManager(IServer, StartProgram)` — не принимает ChartCandleMaster
- `CandleManager` не имеет свойств `TimeFrame`, `Start()`, `Stop()`
- `Security.GetSecurityByName()` — статического метода не существует
- `ChartCandleMaster(string, StartProgram)` — два аргумента обязательны
- Свойство с именем `TimeFrame` затеняет тип `OsEngine.Entity.TimeFrame` —
  использовать полный путь или переименовать свойство

### Внешние библиотеки
ScottPlot 5 (используется в проекте) — API изменился относительно v4:
- `plot.Style()` не существует → использовать `plot.FigureBackground.Color`
- `plot.Grid()` не существует → использовать `plot.ShowGrid()`
- `Scatter.Xs/Ys` нельзя мутировать → `plot.Clear()` + `plot.Add.Scatter()`
- Перед использованием нового метода ScottPlot — проверить документацию v5

## WinForms типы — только реальные
- DialogResult → System.Windows.Forms.DialogResult (OK, Cancel, Yes, No...)
- НЕ ShowDialogResult — такого типа не существует
- MessageBoxResult → System.Windows.MessageBoxResult (только для WPF MessageBox)

## Иконки — только Material.Icons.WPF
- НЕ использовать MaterialDesignInXAML (PackIcon) — этот пакет НЕ установлен
- Правильный namespace: xmlns:materialIcons="clr-namespace:Material.Icons.WPF;assembly=Material.Icons.WPF"
- Правильный контрол: <materialIcons:MaterialIcon Kind="ИмяИконки" />
- Список иконок: MaterialIconKind enum (Robot, ChartLine, Play, Stop, Cog, etc.)

## Правила редактирования App.xaml
- ВСЕГДА читать весь App.xaml перед изменением
- Application.Resources может быть только ОДИН на весь файл
- Новые ResourceDictionary добавлять ВНУТРЬ существующего MergedDictionaries
- Никогда не создавать второй блок Application.Resources

## Стратегия графиков
- WinFormsChartPainter (через WindowsFormsHost) — свечи + 60+ индикаторов (СОХРАНИТЬ)
- ScottPlot — ТОЛЬКО новые аналитические графики (equity, PnL-кривая, histogram)
## Структура проекта

```
Ui/New/
├── Infrastructure/
│   ├── INavigationService.cs
│   └── NavigationService.cs
├── ViewModels/
│   ├── BaseViewModel.cs
│   ├── MainViewModel.cs
│   ├── MarketWatchViewModel.cs
│   ├── NavigatorViewModel.cs
│   ├── TerminalViewModel.cs
│   ├── ChartViewModel.cs
│   └── ...
├── Views/
│   ├── NewMainWindow.xaml
│   ├── NewMainWindow.xaml.cs
│   ├── Panels/
│   │   ├── MarketWatchPanel.xaml
│   │   ├── NavigatorPanel.xaml
│   │   ├── TerminalPanel.xaml
│   │   ├── ChartPanel.xaml
│   │   └── Tabs/
│   │       ├── PositionsTab.xaml
│   │       ├── OrdersTab.xaml
│   │       ├── TradeHistoryTab.xaml
│   │       └── LogTab.xaml
│   └── Wrappers/
│       ├── ServerMasterHost.xaml
│       ├── RobotHost.xaml
│       ├── JournalHost.xaml
│       └── ChartHost.xaml
├── Converters/
│   └── PnlToColorConverter.cs
├── Themes/
│   └── DarkTheme.xaml
└── Resources/
    └── Strings.xaml
```
## Типы WinForms-окон и стратегия интеграции
- WinForms Form (Window) → открывать через .Show(), НЕ встраивать в Host
- WinForms UserControl/Control → WindowsFormsHost напрямую
- ServerMasterUi, OptimizerUi, TesterUi → тип Form → только .Show()
- WinFormsChartPainter, таблицы → тип Control → WindowsFormsHost

## Паттерны

### Создание новой ViewModel
```csharp
public class MyViewModel : BaseViewModel
{
    private readonly INavigationService _navigationService;
    
    public MyViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;
    }
    
    [ObservableProperty]
    private string _title;
    
    [RelayCommand]
    private void OpenWindow()
    {
        _navigationService.OpenDocument(
            contentId: "my_window",
            title: "My Window",
            viewFactory: () => new MyPanel(new MyViewModel(_navigationService))
        );
    }
    
    public override void Dispose()
    {
        // Отписка от событий
        base.Dispose();
    }
}
```

### Обновление коллекций из non-UI потока
```csharp
// Правильно:
SafeAdd(_securities, securityVm);

// Неправильно:
_securities.Add(securityVm); // InvalidOperationException!
```

### Открытие вкладки
```csharp
// Правильно:
_navigationService.OpenDocument(
    contentId: $"chart_{security.Name}",
    title: security.Name,
    viewFactory: () => new ChartPanel(chartVm)
);

// Неправильно:
var doc = new LayoutDocument { ... }; // ViewModel не должен знать об AvalonDock!
```

## Библиотеки

| Библиотека | Версия | Назначение |
|------------|--------|------------|
| AvalonDock | 4.72.1 | Докинг панелей |
| WPF-UI | 3.0.5 | Тёмная тема, контролы |
| ScottPlot.WPF | 5.1.57 | Графики (простые) |
| CommunityToolkit.Mvvm | 8.3.2 | MVVM, ObservableProperty |
| Material.Icons.WPF | 2.1.0 | Иконки |
| Syncfusion.SfGrid.WPF | 27.* | Таблицы с виртуализацией |
| Microsoft.Extensions.Hosting.Wpf | * | DI-контейнер |

## Проверка перед коммитом

- [ ] Проект компилируется без ошибок
- [ ] Нет предупреждений о неиспользуемых using
- [ ] Все ViewModel наследуют от BaseViewModel
- [ ] Все коллекции обновляются через SafeAdd/SafeUpdate
- [ ] Все вкладки открываются через INavigationService
- [ ] Нет прямых обращений к DockingManager из ViewModel
- [ ] Dispose() переопределён во всех ViewModel с подписками
