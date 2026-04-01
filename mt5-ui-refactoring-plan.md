# План рефакторинга UI OsEngine в стиле MetaTrader 5

## Обзор проекта

**Текущая архитектура UI:**
- Главное окно: [`MainWindow.xaml`](project/OsEngine/MainWindow.xaml) + [`MainWindow.xaml.cs`](project/OsEngine/MainWindow.xaml.cs)
- Точка входа: [`App.xaml`](project/OsEngine/App.xaml) + [`App.xaml.cs`](project/OsEngine/App.xaml.cs)
- Гибрид WPF + WinForms (WinFormsChartPainter - 287KB)
- Более 50 UI-окон в разных модулях

**Основные UI-модули:**
- `Alerts/` - 4 окна алертов
- `Charts/` - Графики (WinForms) + 60+ индикаторов с UI
- `Entity/` - 10+ окон сущностей
- `Journal/` - 2 окна журнала (102KB + 226KB)
- `Market/` - Серверы, коннекторы, автоследование
- `OsData/` - 8 окон работы с данными
- `OsOptimizer/` - 2 окна оптимизатора
- `OsTrader/` - 10+ окон трейдинга
- `Logging/` - 7 окон логирования

---

## Фаза 1: Инфраструктура и базовая оболочка
**Цель фазы:** Рабочее главное окно с тёмной темой, докингом и заглушками панелей
**Время:** ~16 часов

### Задача 1.1: Добавление NuGet-пакетов в проект
- **Файл:** [`project/OsEngine/OsEngine.csproj`](project/OsEngine/OsEngine.csproj)
- **Действие:** Добавить ссылки на NuGet-пакеты:
  ```xml
  <PackageReference Include="Dirkster.AvalonDock" Version="4.72.1" />
  <PackageReference Include="Dirkster.AvalonDock.Themes.VS2013" Version="4.72.1" />
  <PackageReference Include="WPF-UI" Version="3.0.5" />
  <PackageReference Include="ScottPlot.WPF" Version="5.1.57" />
  <PackageReference Include="CommunityToolkit.Mvvm" Version="8.3.2" />
  <PackageReference Include="Material.Icons.WPF" Version="2.1.0" />
  <PackageReference Include="Syncfusion.SfGrid.WPF" Version="27.*" />
  <PackageReference Include="Wpf.Extensions.Hosting" Version="1.2.0" />
  ```
- **Библиотека:** NuGet Package Manager
- **Проверка:** Проект компилируется без ошибок

### Задача 1.2: Создание структуры папок нового UI
- **Файл:** Новые папки в `project/OsEngine/`
- **Действие:** Создать директории:
  ```
  Ui/New/
  Ui/New/Infrastructure/
  Ui/New/ViewModels/
  Ui/New/Views/
  Ui/New/Views/Panels/
  Ui/New/Views/Panels/Tabs/
  Ui/New/Views/Wrappers/
  Ui/New/Converters/
  Ui/New/Themes/
  Ui/New/Resources/
  ```
- **Библиотека:** Файловая система
- **Проверка:** Папки созданы в Solution Explorer

### Задача 1.3: Создание базовой тёмной темы WPF-UI
- **Файл:** [`Ui/New/Themes/DarkTheme.xaml`](project/OsEngine/Ui/New/Themes/DarkTheme.xaml)
- **Действие:** Создать ResourceDictionary с тёмной темой:
  - Цвета фона: #1E1E2E (основной), #2D2D3D (панели), #3D3D4D (акценты)
  - Цвета текста: #E0E0E0 (основной), #A0A0A0 (вторичный)
  - Цвета акцентов: #0078D4 (синий), #00B050 (зелёный/прибыль), #FF4444 (красный/убыток)
  - Стили для Button, TextBox, DataGrid, TabControl
- **Библиотека:** WPF-UI (FluentTheme)
- **Проверка:** Тема применяется к тестовому окну

### Задача 1.4: Создание BaseViewModel с thread-safe обновлением коллекций
- **Файл:** [`Ui/New/ViewModels/BaseViewModel.cs`](project/OsEngine/Ui/New/ViewModels/BaseViewModel.cs)
- **Действие:** Создать базовый класс ViewModel:
  - Наследование от ObservableObject (CommunityToolkit.Mvvm)
  - Реализация IDisposable для отписки от событий
  - Метод SafeAdd<T>(ObservableCollection<T> collection, T item) с Dispatcher.InvokeAsync
  - Метод SafeRemove<T>(ObservableCollection<T> collection, T item) с Dispatcher.InvokeAsync
  - Метод SafeClear<T>(ObservableCollection<T> collection) с Dispatcher.InvokeAsync
  - Метод SafeUpdate<T>(ObservableCollection<T> collection, IEnumerable<T> newItems) с Dispatcher.InvokeAsync
  - Виртуальный метод Dispose() для переопределения в наследниках
  - **Все ViewModel должны наследоваться от BaseViewModel и переопределять Dispose()**
- **Библиотека:** CommunityToolkit.Mvvm + WPF Dispatcher
- **Проверка:** Коллекции обновляются из non-UI потока без исключений, Dispose() вызывается при закрытии

### Задача 1.5: Настройка DI-контейнера в App.xaml.cs
- **Файл:** [`App.xaml.cs`](project/OsEngine/App.xaml.cs)
- **Действие:** Настроить DI через Microsoft.Extensions.Hosting.Wpf:
  - Использовать Host.CreateDefaultBuilder() с ConfigureWpfServices()
  - Регистрация MainViewModel как Singleton
  - Регистрация MarketWatchViewModel, NavigatorViewModel, TerminalViewModel как Transient
  - Регистрация ChartViewModel как Transient
  - Инжекция зависимостей (ServerMaster, BotPanel, CandleManager)
  - Автоматическая привязка MainWindow к MainViewModel
- **Библиотека:** Wpf.Extensions.Hosting v1.2.0
- **Проверка:** ViewModel-ы создаются через DI, MainWindow получает MainViewModel автоматически

### Задача 1.6: Создание MainViewModel (MVVM)
- **Файл:** [`Ui/New/ViewModels/MainViewModel.cs`](project/OsEngine/Ui/New/ViewModels/MainViewModel.cs)
- **Действие:** Создать ViewModel главного окна:
  - Наследование от BaseViewModel
  - ObservableProperty для Title, StatusText, ServerTime, DayPnl
  - RelayCommand для подключения, старта/стопа роботов
  - Коллекции для инструментов, позиций, ордеров
  - Интеграция с существующими классами OsEngine (ServerMaster, BotPanel)
- **Библиотека:** CommunityToolkit.Mvvm
- **Проверка:** Компилируется, DataContext устанавливается

### Задача 1.7: Создание нового главного окна (NewMainWindow.xaml)
- **Файл:** [`Ui/New/Views/NewMainWindow.xaml`](project/OsEngine/Ui/New/Views/NewMainWindow.xaml)
- **Действие:** Создать WPF-окно с AvalonDock:
  - DockingManager как корневой элемент
  - LayoutRoot с LayoutAnchorablePaneGroup для левых/правых панелей
  - LayoutDocumentPane для центральных вкладок
  - LayoutAnchorablePane для нижней панели
  - Toolbar с кнопками подключения, старт/стоп
  - StatusBar с привязкой к ViewModel
- **Библиотека:** AvalonDock + WPF-UI
- **Проверка:** Окно отображается с докингом

### Задача 1.8: Создание NewMainWindow.xaml.cs (code-behind)
- **Файл:** [`Ui/New/Views/NewMainWindow.xaml.cs`](project/OsEngine/Ui/New/Views/NewMainWindow.xaml.cs)
- **Действие:** Создать code-behind:
  - Инициализация DataContext через DI
  - Загрузка/сохранение layout через XmlLayoutSerializer
  - Обработка событий закрытия окна
  - Подписка на события ServerMaster
- **Библиотека:** AvalonDock.Serialization
- **Проверка:** Layout сохраняется между запусками

### Задача 1.9: Изменение App.xaml для запуска нового окна
- **Файл:** [`App.xaml.cs`](project/OsEngine/App.xaml.cs)
- **Действие:** Изменить StartupUri на NewMainWindow.xaml или добавить логику выбора:
  - **Выполняется ПОСЛЕ Task 1.5** (не перезаписывать DI-инициализацию)
  - Добавить логику выбора UI в уже существующий OnStartup с DI
  - Параметр командной строки "--new-ui" для нового UI
  - По умолчанию старый MainWindow (обратная совместимость)
  - Не создавать новый метод, а модифицировать существующий
- **Библиотека:** WPF Application + Microsoft.Extensions.Hosting.Wpf
- **Проверка:** Приложение запускается с новым окном, DI работает

### Задача 1.10: Создание базовых UserControl-заглушек панелей
- **Файлы:**
  - [`Ui/New/Views/Panels/MarketWatchPanel.xaml`](project/OsEngine/Ui/New/Views/Panels/MarketWatchPanel.xaml)
  - [`Ui/New/Views/Panels/NavigatorPanel.xaml`](project/OsEngine/Ui/New/Views/Panels/NavigatorPanel.xaml)
  - [`Ui/New/Views/Panels/TerminalPanel.xaml`](project/OsEngine/Ui/New/Views/Panels/TerminalPanel.xaml)
  - [`Ui/New/Views/Panels/ChartPanel.xaml`](project/OsEngine/Ui/New/Views/Panels/ChartPanel.xaml)
- **Действие:** Создать UserControl с заглушками:
  - Текст "Market Watch" / "Navigator" / "Terminal" / "Chart"
  - Минимальный размер для проверки докинга
- **Библиотека:** WPF UserControl
- **Проверка:** Панели отображаются в DockingManager

### Задача 1.11: Создание INavigationService
- **Файлы:**
  - [`Ui/New/Infrastructure/INavigationService.cs`](project/OsEngine/Ui/New/Infrastructure/INavigationService.cs)
  - [`Ui/New/Infrastructure/NavigationService.cs`](project/OsEngine/Ui/New/Infrastructure/NavigationService.cs)
- **Действие:** Создать сервис навигации для открытия вкладок из ViewModel:

**INavigationService.cs:**
```csharp
public interface INavigationService
{
    void OpenDocument(string contentId, string title, Func<UIElement> viewFactory);
    void CloseDocument(string contentId);
    bool IsDocumentOpen(string contentId);
    UIElement RestoreByContentId(string contentId);
    void RegisterFactory(string contentIdPrefix, Func<string, UIElement> factory);
}
```

**NavigationService.cs:**
```csharp
public class NavigationService : INavigationService
{
    private DockingManager _dockingManager;
    private readonly Dictionary<string, Func<string, UIElement>> _factories = new();

    // Вызывается из NewMainWindow.xaml.cs после InitializeComponent
    public void Initialize(DockingManager manager) => _dockingManager = manager;

    public void OpenDocument(string contentId, string title, Func<UIElement> viewFactory)
    {
        // Проверить не открыта ли уже вкладка
        var existing = FindDocument(contentId);
        if (existing != null) { existing.IsActive = true; return; }

        var doc = new LayoutDocument
        {
            ContentId = contentId,
            Title = title,
            Content = viewFactory()
        };

        // Найти LayoutDocumentPane ПОСЛЕ возможной десериализации
        var pane = _dockingManager.Layout
            .Descendents()
            .OfType<LayoutDocumentPane>()
            .FirstOrDefault();

        pane?.Children.Add(doc);
        doc.IsActive = true;
    }

    public void RegisterFactory(string contentIdPrefix, Func<string, UIElement> factory)
    {
        _factories[contentIdPrefix] = factory;
    }

    public void CloseDocument(string contentId)
    {
        var doc = FindDocument(contentId);
        if (doc != null)
            doc.Close();
    }

    public bool IsDocumentOpen(string contentId) =>
        FindDocument(contentId) != null;

    public UIElement RestoreByContentId(string contentId)
    {
        // Вызывается из XmlLayoutSerializer.LayoutSerializationCallback
        // Префиксный поиск: "chart_SBER_M5" найдёт фабрику "chart_"
        var match = _factories
            .FirstOrDefault(kv => contentId.StartsWith(kv.Key));
        return match.Value?.Invoke(contentId);
    }

    private LayoutDocument FindDocument(string contentId) =>
        _dockingManager.Layout.Descendents()
            .OfType<LayoutDocument>()
            .FirstOrDefault(d => d.ContentId == contentId);
}
```

- **Регистрация в DI (Task 1.5):** `services.AddSingleton<INavigationService, NavigationService>()`
- **Инициализация в NewMainWindow.xaml.cs (Task 1.8):**
  ```csharp
  var nav = App.ServiceProvider.GetService<INavigationService>();
  nav.Initialize(dockingManager); // передать ссылку на DockingManager
  ```
- **Использование в ViewModel (Task 6.4, Task 2.6):**
  ```csharp
  // Вместо new LayoutDocument() прямо в ViewModel:
  _navigationService.OpenDocument(
      contentId: $"chart_{security.Name}",
      title: security.Name,
      viewFactory: () => new ChartPanel(new ChartViewModel(security))
  );
  ```
- **Библиотека:** AvalonDock + Microsoft.Extensions.DI
- **Проверка:** Двойной клик в MarketWatch открывает вкладку; повторный двойной клик — активирует существующую, не дублирует

### Задача 1.12: Создание AGENT.md с ограничениями
- **Файл:** [`AGENT.md`](project/OsEngine/AGENT.md)
- **Действие:** Создать файл с ограничениями для агента:
  ```markdown
  ## Жёсткие ограничения
  - НЕ изменять файлы вне папки Ui/New/ без явного запроса
  - НЕ трогать бизнес-логику: Engine/, Connectors/, Robots/, Entity/
  - НЕ удалять старые WinForms-окна
  - Все ViewModel наследуют от BaseViewModel
  - Все обновления коллекций — через SafeAdd/SafeUpdate
  - Все открытия вкладок — через INavigationService
  ```
- **Библиотека:** Markdown
- **Проверка:** Файл создан в корне проекта

---

## Фаза 2: WindowsFormsHost-мост (интеграция существующих окон)
**Цель фазы:** Все существующие WinForms-окна работают внутри нового UI
**Время:** ~14 часов

> **Важно:** Эта фаза выполняется СРАЗУ после Фазы 1, чтобы торговая функциональность была доступна немедленно. Без этого моста красивая оболочка бесполезна.

### Задача 2.1: Создание WinFormsHostWrapper для ServerMasterUi
- **Файл:** [`Ui/New/Views/Wrappers/ServerMasterHost.xaml`](project/OsEngine/Ui/New/Views/Wrappers/ServerMasterHost.xaml)
- **Действие:** Создать UserControl:
  - WindowsFormsHost внутри Grid
  - Инициализация ServerMasterUi в code-behind
  - Обработка Dispose при закрытии
- **Библиотека:** WindowsFormsHost
- **Проверка:** ServerMasterUi отображается в WPF

Task 2.1 — ServerMasterHost:

ServerMasterUi является WinForms Window (Form), НЕ UserControl.
НЕ пытаться встраивать его в WindowsFormsHost.

Реализация:
1. Создать ServerMasterHost.xaml как пустой UserControl-прокси
2. В code-behind хранить ссылку на экземпляр ServerMasterUi
3. Метод Show() просто вызывает _serverMasterUi.Show()

Пример:
```csharp
public partial class ServerMasterHost : UserControl
{
    private ServerMasterUi _serverMasterUi;

    public ServerMasterHost(ServerMaster serverMaster)
    {
        InitializeComponent();
        _serverMasterUi = new ServerMasterUi(serverMaster);
    }

    public void ShowDialog() => _serverMasterUi.Show();
}
```

Кнопка "Подключиться" в тулбаре вызывает:
_serverMasterHost.ShowDialog();

НЕ открывать через INavigationService — это НЕ вкладка.

### Задача 2.3: Создание WinFormsHostWrapper для JournalUi2
- **Файл:** [`Ui/New/Views/Wrappers/JournalHost.xaml`](project/OsEngine/Ui/New/Views/Wrappers/JournalHost.xaml)
- **Действие:** Создать UserControl:
  - WindowsFormsHost для JournalUi2
  - Передача Journal в конструктор
- **Библиотека:** WindowsFormsHost
- **Проверка:** JournalUi2 отображается в WPF

### Задача 2.4: Создание WinFormsHostWrapper для WinFormsChartPainter
- **Файл:** [`Ui/New/Views/Wrappers/ChartHost.xaml`](project/OsEngine/Ui/New/Views/Wrappers/ChartHost.xaml)
- **Действие:** Создать UserControl:
  - WindowsFormsHost для WinFormsChartPainter
  - Передача ChartCandleMaster в конструктор
  - Обработка обновлений свечей
- **Библиотека:** WindowsFormsHost
- **Проверка:** График WinForms отображается в WPF

### Задача 2.5: Создание WinFormsHostWrapper для остальных окон
- **Файлы:**
  - [`Ui/New/Views/Wrappers/TesterHost.xaml`](project/OsEngine/Ui/New/Views/Wrappers/TesterHost.xaml)
  - [`Ui/New/Views/Wrappers/OptimizerHost.xaml`](project/OsEngine/Ui/New/Views/Wrappers/OptimizerHost.xaml)
  - [`Ui/New/Views/Wrappers/DataHost.xaml`](project/OsEngine/Ui/New/Views/Wrappers/DataHost.xaml)
- **Действие:** Создать обёртки для:
  - TesterServerUi
  - OptimizerUi
  - OsDataUi
- **Библиотека:** WindowsFormsHost
- **Проверка:** Все окна отображаются в WPF

### Задача 2.6: Интеграция обёрток в NavigatorPanel (заглушка)
- **Файл:** [`Ui/New/ViewModels/MainViewModel.cs`](project/OsEngine/Ui/New/ViewModels/MainViewModel.cs)
- **Действие:** Добавить команду OpenBotWindow:
  - По двойному клику на бота в NavigatorPanel (заглушка из Task 1.10)
  - Открытие RobotHost через INavigationService (Task 1.11)
  - Генерация уникального ContentId: $"bot_{botPanel.NameUnique}"
  - Передача выбранного BotPanel в RobotHost
  - **Примечание:** Полноценная интеграция с NavigatorViewModel будет в Фазе 4
- **Библиотека:** AvalonDock + INavigationService
- **Проверка:** RobotUi открывается во вкладке по двойному клику, ContentId уникален

### Задача 2.7: Реализация workaround для Airspace Problem
- **Файл:** [`Ui/New/Views/Wrappers/`](project/OsEngine/Ui/New/Views/Wrappers/)
- **Действие:** Реализовать workaround для Airspace Problem:
  - Скрывать WindowsFormsHost во время drag-and-drop операций AvalonDock
  - Подписаться на PreviewMouseLeftButtonDown/Up у DockingManager
  - Устанавливать Visibility.Hidden/Visible для WindowsFormsHost
  - Пример кода:
    ```csharp
    dockingManager.PreviewMouseLeftButtonDown += (s, e) => 
        winFormsHost.Visibility = Visibility.Hidden;
    dockingManager.PreviewMouseLeftButtonUp += (s, e) => 
        winFormsHost.Visibility = Visibility.Visible;
    ```
  - Применить ко всем обёрткам (ServerMasterHost, RobotHost, JournalHost, ChartHost)
- **Библиотека:** WindowsFormsHost + AvalonDock
- **Проверка:** Тултипы и контекстные меню AvalonDock работают поверх WinForms-контролов


### Задача 2.8: ThreadedWinFormsHost для изоляции модальных диалогов
- Файл: Ui/New/Views/Wrappers/ThreadedWinFormsHost.cs
- Действие: Заменить WindowsFormsHost на ThreadedWinFormsHost во всех обёртках
  - Каждый WinForms-контрол получает собственный STA-поток
  - ShowDialog() блокирует только свой поток, WPF продолжает рендеринг
  - Бизнес-логика Robots/Engine не изменяется
- Проверка: RobotUi показывает диалог → WPF-анимации и resize продолжают работать
---

## Фаза 3: Панель Market Watch (левая панель)
**Цель фазы:** Рабочая панель инструментов с bid/ask/spread, обновление в реальном времени
**Время:** ~12 часов

### Задача 3.1: Создание MarketWatchViewModel
- **Файл:** [`Ui/New/ViewModels/MarketWatchViewModel.cs`](project/OsEngine/Ui/New/ViewModels/MarketWatchViewModel.cs)
- **Действие:** Создать ViewModel:
  - Наследование от BaseViewModel
  - ObservableCollection<SecurityViewModel> для списка инструментов
  - Фильтрация по имени/типу
  - Подписка на обновления котировок от ServerMaster
  - Обновление bid/ask/spread в реальном времени (через SafeAdd/SafeUpdate)
- **Библиотека:** CommunityToolkit.Mvvm
- **Проверка:** Коллекция заполняется данными

### Задача 3.2: Создание SecurityViewModel
- **Файл:** [`Ui/New/ViewModels/SecurityViewModel.cs`](project/OsEngine/Ui/New/ViewModels/SecurityViewModel.cs)
- **Действие:** Создать ViewModel для инструмента:
  - Свойства: Name, Class, Bid, Ask, Spread, Last, Volume, Change
  - INotifyPropertyChanged для обновления в реальном времени
  - Форматирование чисел (decimals)
- **Библиотека:** CommunityToolkit.Mvvm
- **Проверка:** Свойства обновляются при изменении котировок

### Задача 3.3: Реализация MarketWatchPanel.xaml
- **Файл:** [`Ui/New/Views/Panels/MarketWatchPanel.xaml`](project/OsEngine/Ui/New/Views/Panels/MarketWatchPanel.xaml)
- **Действие:** Создать UI панели:
  - TextBox для поиска/фильтрации
  - DataGrid с колонками: Name, Bid, Ask, Spread, Last, Volume, Change
  - Виртуализация строк (VirtualizingStackPanel)
  - Сортировка по клику на заголовок
  - Контекстное меню "Открыть график"
- **Библиотека:** WPF DataGrid или Syncfusion SfDataGrid
- **Проверка:** Таблица отображает 1000+ инструментов без тормозов

### Задача 3.4: Интеграция с ServerMaster для получения инструментов
- **Файл:** [`Ui/New/ViewModels/MarketWatchViewModel.cs`](project/OsEngine/Ui/New/ViewModels/MarketWatchViewModel.cs)
- **Действие:** Подключиться к существующему ServerMaster:
  - Получить список серверов через ServerMaster.GetServers()
  - Подписаться на события NewSecurityIncome
  - Обновлять коллекцию при подключении новых серверов
- **Библиотека:** OsEngine.Market.ServerMaster
- **Проверка:** Инструменты появляются при подключении сервера

### Задача 3.5: Добавление панели в DockingManager
- **Файл:** [`Ui/New/Views/NewMainWindow.xaml`](project/OsEngine/Ui/New/Views/NewMainWindow.xaml)
- **Действие:** Заменить заглушку MarketWatchPanel на реальную панель:
  - LayoutAnchorable с Title="Market Watch"
  - IconSource (иконка из Material.Icons)
  - CanFloat="True", CanHide="True"
- **Библиотека:** AvalonDock
- **Проверка:** Панель открепляется и скрывается

---

## Фаза 4: Панель Navigator (левая панель)
**Цель фазы:** Дерево роботов/портфелей/стратегий с навигацией
**Время:** ~10 часов

### Задача 4.1: Создание NavigatorViewModel
- **Файл:** [`Ui/New/ViewModels/NavigatorViewModel.cs`](project/OsEngine/Ui/New/ViewModels/NavigatorViewModel.cs)
- **Действие:** Создать ViewModel:
  - Наследование от BaseViewModel
  - TreeView с иерархией: Боты → Портфели → Стратегии
  - ObservableCollection<NavigatorNodeViewModel>
  - Команды: OpenBot, StartBot, StopBot, DeleteBot
  - Подписка на события BotPanel
- **Библиотека:** CommunityToolkit.Mvvm
- **Проверка:** Дерево заполняется данными

### Задача 4.2: Создание NavigatorNodeViewModel
- **Файл:** [`Ui/New/ViewModels/NavigatorNodeViewModel.cs`](project/OsEngine/Ui/New/ViewModels/NavigatorNodeViewModel.cs)
- **Действие:** Создать ViewModel узла дерева:
  - Свойства: Name, Type (Bot/Portfolio/Strategy), Status, Icon
  - Children для иерархии
  - IsExpanded, IsSelected
- **Библиотека:** CommunityToolkit.Mvvm
- **Проверка:** Дерево отображает иерархию

### Задача 4.3: Реализация NavigatorPanel.xaml
- **Файл:** [`Ui/New/Views/Panels/NavigatorPanel.xaml`](project/OsEngine/Ui/New/Views/Panels/NavigatorPanel.xaml)
- **Действие:** Создать UI панели:
  - TreeView с HierarchicalDataTemplate
  - Иконки для разных типов узлов (Material.Icons)
  - Контекстное меню с действиями
  - Двойной клик для открытия
- **Библиотека:** WPF TreeView + Material.Icons
- **Проверка:** Дерево навигации работает

### Задача 4.4: Интеграция с OsTraderMaster
- **Файл:** [`Ui/New/ViewModels/NavigatorViewModel.cs`](project/OsEngine/Ui/New/ViewModels/NavigatorViewModel.cs)
- **Действие:** Подключиться к OsTraderMaster:
  - Получить список ботов через OsTraderMaster.Bots
  - Подписаться на события создания/удаления ботов
  - Обновлять статус ботов (запущен/остановлен)
- **Библиотека:** OsEngine.OsTrader
- **Проверка:** Боты отображаются в дереве

---

## Фаза 5: Панель Terminal (нижняя панель)
**Цель фазы:** Таблицы позиций, ордеров, сделок с виртуализацией
**Время:** ~14 часов

### Задача 5.1: Создание TerminalViewModel
- **Файл:** [`Ui/New/ViewModels/TerminalViewModel.cs`](project/OsEngine/Ui/New/ViewModels/TerminalViewModel.cs)
- **Действие:** Создать ViewModel:
  - Наследование от BaseViewModel
  - TabControl с вкладками: Позиции, Ордера, Стоп-ордера, История, Лог
  - ObservableCollection для каждой вкладки
  - Фильтрация по боту/портфелю
  - Подписка на события сделок
- **Библиотека:** CommunityToolkit.Mvvm
- **Проверка:** Вкладки переключаются

### Задача 5.2: Создание PositionViewModel
- **Файл:** [`Ui/New/ViewModels/PositionViewModel.cs`](project/OsEngine/Ui/New/ViewModels/PositionViewModel.cs)
- **Действие:** Создать ViewModel позиции:
  - Свойства: SecurityName, Direction, Volume, EntryPrice, CurrentPrice, PnL, PnLPercent
  - Форматирование PnL (зелёный/красный)
  - Команды: ClosePosition, ModifyStopLoss
- **Библиотека:** CommunityToolkit.Mvvm
- **Проверка:** Позиции отображаются в таблице

### Задача 5.3: Создание OrderViewModel
- **Файл:** [`Ui/New/ViewModels/OrderViewModel.cs`](project/OsEngine/Ui/New/ViewModels/OrderViewModel.cs)
- **Действие:** Создать ViewModel ордера:
  - Свойства: Number, SecurityName, Direction, Type, Price, Volume, State, Time
  - Команды: CancelOrder
- **Библиотека:** CommunityToolkit.Mvvm
- **Проверка:** Ордера отображаются в таблице

### Задача 5.4: Реализация PositionsTab.xaml
- **Файл:** [`Ui/New/Views/Panels/Tabs/PositionsTab.xaml`](project/OsEngine/Ui/New/Views/Panels/Tabs/PositionsTab.xaml)
- **Действие:** Создать таблицу позиций:
  - DataGrid с виртуализацией (VirtualizingStackPanel)
  - Колонки: Security, Direction, Volume, Entry, Current, PnL, PnL%
  - Цветовая индикация PnL (DataTrigger)
  - Контекстное меню: Закрыть, Изменить стоп
- **Библиотека:** WPF DataGrid или Syncfusion SfDataGrid
- **Проверка:** 1000+ позиций без тормозов

### Задача 5.5: Реализация OrdersTab.xaml
- **Файл:** [`Ui/New/Views/Panels/Tabs/OrdersTab.xaml`](project/OsEngine/Ui/New/Views/Panels/Tabs/OrdersTab.xaml)
- **Действие:** Создать таблицу ордеров:
  - DataGrid с виртуализацией
  - Колонки: Number, Security, Direction, Type, Price, Volume, State, Time
  - Фильтр активных/завершённых
  - Контекстное меню: Отменить
- **Библиотека:** WPF DataGrid или Syncfusion SfDataGrid
- **Проверка:** Таблица работает с большим количеством данных

### Задача 5.6: Реализация TradeHistoryTab.xaml
- **Файл:** [`Ui/New/Views/Panels/Tabs/TradeHistoryTab.xaml`](project/OsEngine/Ui/New/Views/Panels/Tabs/TradeHistoryTab.xaml)
- **Действие:** Создать таблицу истории сделок:
  - DataGrid с виртуализацией
  - Колонки: Time, Security, Direction, Price, Volume, Commission, PnL
  - Группировка по дням
  - Экспорт в CSV
- **Библиотека:** WPF DataGrid
- **Проверка:** История загружается быстро

### Задача 5.7: Реализация LogTab.xaml
- **Файл:** [`Ui/New/Views/Panels/Tabs/LogTab.xaml`](project/OsEngine/Ui/New/Views/Panels/Tabs/LogTab.xaml)
- **Действие:** Создать панель логов:
  - ListView с виртуализацией
  - Фильтр по уровню (Info, Warning, Error)
  - Автопрокрутка вниз
  - Поиск по тексту
- **Библиотека:** WPF ListView
- **Проверка:** Логи отображаются в реальном времени

### Задача 5.8: Интеграция с существующими классами позиций/ордеров
- **Файл:** [`Ui/New/ViewModels/TerminalViewModel.cs`](project/OsEngine/Ui/New/ViewModels/TerminalViewModel.cs)
- **Действие:** Подключиться к существующим классам:
  - Position из OsEngine.Entity
  - Order из OsEngine.Entity
  - MyTrade из OsEngine.Entity
  - Подписка на события BotPanel
- **Библиотека:** OsEngine.Entity
- **Проверка:** Данные обновляются в реальном времени

---

## Фаза 6: Центральная область с графиками (WPF-обёртка WinFormsChartPainter)
**Цель фазы:** Графики работают через WindowsFormsHost с WinFormsChartPainter
**Время:** ~10 часов

> **Важно:** OsEngine имеет 60+ индикаторов с собственной системой отрисовки (WinFormsChartPainter — 287KB). Полный перенос на ScottPlot занял бы 80–120 часов. Стратегия: оставить WinFormsChartPainter через WindowsFormsHost, сделать WPF-обёртку, добавить ScottPlot для новых простых графиков.

### Задача 6.1: Создание ChartViewModel
- **Файл:** [`Ui/New/ViewModels/ChartViewModel.cs`](project/OsEngine/Ui/New/ViewModels/ChartViewModel.cs)
- **Действие:** Создать ViewModel графика:
  - Свойства: SecurityName, TimeFrame, ChartType (WinForms/ScottPlot)
  - Команды: ChangeTimeFrame, AddIndicator, RemoveIndicator
  - Подписка на обновления свечей
- **Библиотека:** CommunityToolkit.Mvvm
- **Проверка:** ViewModel заполняется данными

### Задача 6.2: Реализация ChartPanel.xaml с WindowsFormsHost
- **Файл:** [`Ui/New/Views/Panels/ChartPanel.xaml`](project/OsEngine/Ui/New/Views/Panels/ChartPanel.xaml)
- **Действие:** Создать UI графика:
  - WindowsFormsHost для WinFormsChartPainter
  - Toolbar для таймфреймов (M1, M5, H1, D1)
  - ComboBox для выбора инструмента
  - Кнопка добавления индикаторов
- **Библиотека:** WindowsFormsHost + WinFormsChartPainter
- **Проверка:** График WinForms отображается в WPF

### Задача 6.3: Интеграция с существующими CandleSeries
- **Файл:** [`Ui/New/ViewModels/ChartViewModel.cs`](project/OsEngine/Ui/New/ViewModels/ChartViewModel.cs)
- **Действие:** Подключиться к CandleManager:
  - Получить CandleSeries через CandleManager
  - Подписаться на обновления свечей
  - Передавать данные в WinFormsChartPainter
- **Библиотека:** OsEngine.Candles
- **Проверка:** Свечи обновляются в реальном времени

### Задача 6.4: Реализация открытия графика по двойному клику
- **Файл:** [`Ui/New/ViewModels/MarketWatchViewModel.cs`](project/OsEngine/Ui/New/ViewModels/MarketWatchViewModel.cs)
- **Действие:** Добавить команду OpenChart:
  - По двойному клику на инструмент
  - Создание нового ChartViewModel
  - Открытие через INavigationService (Task 1.11)
  - Генерация уникального ContentId: $"chart_{securityName}_{timeFrame}"
  - Добавление вкладки в LayoutDocumentPane
- **Библиотека:** AvalonDock + INavigationService
- **Проверка:** График открывается во вкладке, ContentId уникален

### Задача 6.5: Создание простого ScottPlot-графика (опционально)
- **Файл:** [`Ui/New/Views/Panels/SimpleChartPanel.xaml`](project/OsEngine/Ui/New/Views/Panels/SimpleChartPanel.xaml)
- **Действие:** Создать простой график на ScottPlot:
  - WpfPlot из ScottPlot.WPF
  - Отрисовка свечей через Plot.Add.Candlestick()
  - Sequential = true для устранения пробелов на выходных
  - Ручной генератор тиков для MOEX
  - Без индикаторов (только свечи)
- **Библиотека:** ScottPlot.WPF v5.1.57
- **Проверка:** Простой график работает

---

## Фаза 7: Верхний тулбар и команды
**Цель фазы:** Функциональный тулбар с подключением, управлением роботами
**Время:** ~8 часов

### Задача 7.1: Реализация тулбара в NewMainWindow.xaml
- **Файл:** [`Ui/New/Views/NewMainWindow.xaml`](project/OsEngine/Ui/New/Views/NewMainWindow.xaml)
- **Действие:** Создать тулбар:
  - Кнопка "Подключиться" (открытие ServerMasterUi)
  - Кнопки "Старт всех" / "Стоп всех" роботов
  - ComboBox выбора таймфрейма
  - Кнопка "Добавить инструмент"
  - Кнопка "Настройки"
- **Библиотека:** WPF-UI (Button, ComboBox) + Material.Icons
- **Проверка:** Кнопки отображаются и реагируют на клики

### Задача 7.2: Интеграция с ServerMasterUi
- **Файл:** [`Ui/New/ViewModels/MainViewModel.cs`](project/OsEngine/Ui/New/ViewModels/MainViewModel.cs)
- **Действие:** Добавить команду Connect:
  - Открытие существующего ServerMasterUi (WinForms через WindowsFormsHost)
  - Или создание нового WPF-окна подключения
  - Обновление статуса подключения
- **Библиотека:** OsEngine.Market.ServerMaster
- **Проверка:** Окно подключения открывается

### Задача 7.3: Реализация команд управления роботами
- **Файл:** [`Ui/New/ViewModels/MainViewModel.cs`](project/OsEngine/Ui/New/ViewModels/MainViewModel.cs)
- **Действие:** Добавить команды:
  - StartAllBots - запуск всех роботов
  - StopAllBots - остановка всех роботов
  - StartBot(Guid id) - запуск конкретного робота
  - StopBot(Guid id) - остановка конкретного робота
- **Библиотека:** OsEngine.OsTrader
- **Проверка:** Роботы запускаются/останавливаются

---

## Фаза 8: StatusBar и уведомления
**Цель фазы:** Статусбар с информацией о подключении, времени, P&L
**Время:** ~6 часов

### Задача 8.1: Реализация StatusBar в NewMainWindow.xaml
- **Файл:** [`Ui/New/Views/NewMainWindow.xaml`](project/OsEngine/Ui/New/Views/NewMainWindow.xaml)
- **Действие:** Создать StatusBar:
  - TextBlock "Статус: Подключено/Отключено"
  - TextBlock "Серверное время: HH:mm:ss"
  - TextBlock "P&L дня: +1234.56" (зелёный/красный)
  - TextBlock "Позиций: 5"
  - ProgressBar для индикатора загрузки
- **Библиотека:** WPF StatusBar
- **Проверка:** StatusBar отображается внизу окна

### Задача 8.2: Привязка данных StatusBar к ViewModel
- **Файл:** [`Ui/New/Views/NewMainWindow.xaml`](project/OsEngine/Ui/New/Views/NewMainWindow.xaml)
- **Действие:** Создать Binding:
  - StatusText → MainViewModel.ConnectionStatus
  - ServerTime → MainViewModel.ServerTime (обновление каждую секунду)
  - DayPnl → MainViewModel.DayPnl (цвет через Converter)
- **Библиотека:** WPF Binding + ValueConverter
- **Проверка:** Данные обновляются в реальном времени

### Задача 8.3: Создание PnlToColorConverter
- **Файл:** [`Ui/New/Converters/PnlToColorConverter.cs`](project/OsEngine/Ui/New/Converters/PnlToColorConverter.cs)
- **Действие:** Создать IValueConverter:
  - Если значение > 0 → зелёный (#00B050)
  - Если значение < 0 → красный (#FF4444)
  - Если значение == 0 → серый (#A0A0A0)
- **Библиотека:** WPF IValueConverter
- **Проверка:** P&L отображается правильным цветом

---

## Фаза 9: Сохранение состояния и настройки
**Цель фазы:** Сохранение layout, настроек, конфигурации
**Время:** ~6 часов

### Задача 9.1: Реализация сохранения layout AvalonDock
- **Файл:** [`Ui/New/Views/NewMainWindow.xaml.cs`](project/OsEngine/Ui/New/Views/NewMainWindow.xaml.cs)
- **Действие:** Сохранение/загрузка layout:
  - **Зарегистрировать фабрики через nav.RegisterFactory() ПЕРЕД вызовом Deserialize:**
    ```csharp
    // Регистрируем фабрики для всех типов вкладок
    nav.RegisterFactory("chart_", contentId => {
        var secName = contentId.Replace("chart_", "").Split('_')[0];
        var vm = services.GetService<ChartViewModel>();
        vm.Initialize(secName);
        return new ChartPanel(vm);
    });
    
    nav.RegisterFactory("bot_", contentId => {
        var botName = contentId.Replace("bot_", "");
        var botPanel = OsTraderMaster.GetBotByName(botName);
        return new RobotHost(botPanel);
    });
    ```
  - XmlLayoutSerializer.Serialize в файл layout.xml
  - XmlLayoutSerializer.Deserialize при запуске
  - **Обработка LayoutSerializationCallback для восстановления вкладок по ContentId:**
    ```csharp
    serializer.LayoutSerializationCallback += (s, e) => {
        e.Content = _navigationService.RestoreByContentId(e.Model.ContentId);
    };
    ```
  - Обработка ошибок (если файл повреждён)
  - Путь: %AppData%/OsEngine/layout.xml
- **Библиотека:** AvalonDock.Serialization + INavigationService
- **Проверка:** Layout сохраняется между запусками, вкладки восстанавливаются по ContentId

### Задача 9.2: Создание SettingsViewModel
- **Файл:** [`Ui/New/ViewModels/SettingsViewModel.cs`](project/OsEngine/Ui/New/ViewModels/SettingsViewModel.cs)
- **Действие:** Создать ViewModel настроек:
  - Настройки темы (тёмная/светлая)
  - Настройки графиков (цвета свечей)
  - Настройки таблиц (количество строк)
  - Команда Save
- **Библиотека:** CommunityToolkit.Mvvm
- **Проверка:** Настройки сохраняются

### Задача 9.3: Реализация окна настроек
- **Файл:** [`Ui/New/Views/SettingsWindow.xaml`](project/OsEngine/Ui/New/Views/SettingsWindow.xaml)
- **Действие:** Создать окно настроек:
  - TabControl с категориями
  - Привязка к SettingsViewModel
  - Кнопки OK/Cancel/Apply
- **Библиотека:** WPF-UI
- **Проверка:** Окно настроек открывается и сохраняет

### Задача 9.4: Интеграция с существующими конфигами OsEngine
- **Файл:** [`Ui/New/ViewModels/SettingsViewModel.cs`](project/OsEngine/Ui/New/ViewModels/SettingsViewModel.cs)
- **Действие:** Использовать существующие механизмы:
  - PrimeSettings для глобальных настроек
  - JSON-файлы для конфигурации ботов
  - Обратная совместимость со старыми конфигами
- **Библиотека:** OsEngine.PrimeSettings
- **Проверка:** Старые конфиги не ломаются

### Известные проблемы:
- **Баг с OptimizerUi:** При открытии окна оптимизатора могут появляться ошибки "indicator not found" и другие сообщения об ошибках. Проблема требует дополнительного исследования и возможной адаптации OptimizerUi для работы с новым UI. Требуется анализ внутренней логики OptimizerUi и его зависимостей для обеспечения полной совместимости с новой архитектурой.

---

## Фаза 10: Оптимизация и полировка
**Цель фазы:** Оптимизация производительности, исправление багов
**Время:** ~8 часов

### Задача 10.1: Оптимизация виртуализации таблиц
- **Файлы:** Все *Tab.xaml в Ui/New/Views/Panels/Tabs/
- **Действие:** Проверить и оптимизировать:
  - VirtualizingStackPanel.VirtualizationMode="Recycling"
  - ScrollViewer.CanContentScroll="True"
  - Отключить лишние триггеры
  - Использовать Syncfusion SfDataGrid для больших данных
- **Библиотека:** WPF/Syncfusion
- **Проверка:** 10000+ строк без тормозов

### Задача 10.2: Оптимизация обновления графиков
- **Файл:** [`Ui/New/Views/Panels/ChartPanel.xaml.cs`](project/OsEngine/Ui/New/Views/Panels/ChartPanel.xaml.cs)
- **Действие:** Оптимизировать обновление:
  - Обновление через Dispatcher.InvokeAsync
  - Ограничение частоты обновлений (не чаще 60 FPS)
  - Использование ScottPlot.RenderLock для потокобезопасности (для ScottPlot-графиков)
- **Библиотека:** ScottPlot / WinFormsChartPainter
- **Проверка:** График обновляется плавно

### Задача 10.3: Оптимизация подписок на события
- **Файлы:** Все ViewModel в Ui/New/ViewModels/
- **Действие:** Проверить утечки памяти:
  - Отписка от событий в Dispose
  - Использование WeakEventPattern где возможно
  - Очистка коллекций при закрытии
- **Библиотека:** CommunityToolkit.Mvvm
- **Проверка:** Нет утечек памяти при открытии/закрытии окон

### Задача 10.4: Добавление горячих клавиш
- **Файл:** [`Ui/New/Views/NewMainWindow.xaml`](project/OsEngine/Ui/New/Views/NewMainWindow.xaml)
- **Действие:** Добавить InputBindings:
  - F2 - Подключиться
  - F5 - Старт всех роботов
  - F6 - Стоп всех роботов
  - Ctrl+N - Новый бот
  - Ctrl+O - Открыть график
- **Библиотека:** WPF InputBindings
- **Проверка:** Горячие клавиши работают

---

## Итого

**Общее время:** ~104 часа (~2.5 недели при полной занятости)

**Ключевые принципы:**
1. Каждая фаза заканчивается рабочим результатом
2. Старый UI остаётся доступным (параметр --old-ui)
3. Бизнес-логика не изменяется
4. Инкрементальная миграция (WinForms → WPF)
5. WindowsFormsHost-мост на Фазе 2 — торговая функциональность доступна сразу
6. WinFormsChartPainter остаётся для индикаторов (80–120 часов экономии)
7. Thread-safe обновление коллекций с самого начала (BaseViewModel)
8. DI-контейнер для управления зависимостями

**Риски:**
- Airspace Problem с WindowsFormsHost (задокументирован в Фазе 2)
- ScottPlot может не поддерживать все типы графиков OsEngine
- Сложная индикация остаётся на WinFormsChartPainter

**Митстоуны:**
- Фаза 1: Базовая оболочка работает
- Фаза 2: **Все существующие окна работают в новом UI** ← ключевой митстоун
- Фаза 5: Основной функционал трейдинга доступен
- Фаза 8: Полноценный UI готов
- Фаза 10: Продукт готов к использованию
