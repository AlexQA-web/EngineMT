using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using AvalonDock;
using AvalonDock.Layout;

namespace OsEngine.Ui.New.Infrastructure
{
    /// <summary>
    /// Реализация сервиса навигации для AvalonDock DockingManager.
    /// </summary>
    public class NavigationService : INavigationService
    {
        private DockingManager _dockingManager;
        private readonly Dictionary<string, Func<string, UIElement>> _factories = new();

        /// <summary>
        /// Инициализация сервиса навигации.
        /// Вызывается из NewMainWindow.xaml.cs после InitializeComponent.
        /// </summary>
        /// <param name="manager">DockingManager из AvalonDock</param>
        public void Initialize(DockingManager manager)
        {
            _dockingManager = manager;
        }

        /// <inheritdoc />
        public void OpenDocument(string contentId, string title, Func<UIElement> viewFactory)
        {
            if (_dockingManager == null)
                throw new InvalidOperationException("NavigationService не инициализирован. Вызовите Initialize() с DockingManager.");

            // Проверить, не открыта ли уже вкладка
            var existing = FindDocument(contentId);
            if (existing != null)
            {
                existing.IsActive = true;
                return;
            }

            // Создать новую вкладку
            var doc = new LayoutDocument
            {
                ContentId = contentId,
                Title = title,
                Content = viewFactory()
            };

            // Найти LayoutDocumentPane
            var pane = _dockingManager.Layout
                .Descendents()
                .OfType<LayoutDocumentPane>()
                .FirstOrDefault();

            if (pane != null)
            {
                pane.Children.Add(doc);
                doc.IsActive = true;
            }
        }

        /// <inheritdoc />
        public void RegisterFactory(string contentIdPrefix, Func<string, UIElement> factory)
        {
            _factories[contentIdPrefix] = factory;
        }

        /// <inheritdoc />
        public void CloseDocument(string contentId)
        {
            var doc = FindDocument(contentId);
            if (doc != null)
            {
                doc.Close();
            }
        }

        /// <inheritdoc />
        public bool IsDocumentOpen(string contentId)
        {
            return FindDocument(contentId) != null;
        }

        /// <inheritdoc />
        public UIElement RestoreByContentId(string contentId)
        {
            // Вызывается из XmlLayoutSerializer.LayoutSerializationCallback
            // Префиксный поиск: "chart_SBER_M5" найдёт фабрику "chart_"
            var match = _factories
                .FirstOrDefault(kv => contentId.StartsWith(kv.Key));

            return match.Value?.Invoke(contentId);
        }

        /// <summary>
        /// Найти LayoutDocument по contentId.
        /// </summary>
        private LayoutDocument FindDocument(string contentId)
        {
            if (_dockingManager?.Layout == null)
                return null;

            return _dockingManager.Layout
                .Descendents()
                .OfType<LayoutDocument>()
                .FirstOrDefault(d => d.ContentId == contentId);
        }
    }
}
