using System;
using System.Windows;

namespace OsEngine.Ui.New.Infrastructure
{
    /// <summary>
    /// Сервис навигации для открытия вкладок из ViewModel.
    /// Абстрагирует работу с AvalonDock DockingManager.
    /// </summary>
    public interface INavigationService
    {
        /// <summary>
        /// Открыть документ (вкладку) в DockingManager.
        /// Если вкладка с таким contentId уже открыта — активирует её.
        /// </summary>
        /// <param name="contentId">Уникальный идентификатор вкладки</param>
        /// <param name="title">Заголовок вкладки</param>
        /// <param name="viewFactory">Фабрика для создания UI-элемента</param>
        void OpenDocument(string contentId, string title, Func<UIElement> viewFactory);

        /// <summary>
        /// Закрыть документ (вкладку) по contentId.
        /// </summary>
        /// <param name="contentId">Уникальный идентификатор вкладки</param>
        void CloseDocument(string contentId);

        /// <summary>
        /// Проверить, открыта ли вкладка с данным contentId.
        /// </summary>
        /// <param name="contentId">Уникальный идентификатор вкладки</param>
        /// <returns>True, если вкладка открыта</returns>
        bool IsDocumentOpen(string contentId);

        /// <summary>
        /// Восстановить UI-элемент по contentId (используется при десериализации layout).
        /// </summary>
        /// <param name="contentId">Уникальный идентификатор вкладки</param>
        /// <returns>UI-элемент или null</returns>
        UIElement RestoreByContentId(string contentId);

        /// <summary>
        /// Зарегистрировать фабрику для восстановления вкладок по префиксу contentId.
        /// </summary>
        /// <param name="contentIdPrefix">Префикс contentId (например, "chart_")</param>
        /// <param name="factory">Фабрика, принимающая полный contentId и возвращающая UI</param>
        void RegisterFactory(string contentIdPrefix, Func<string, UIElement> factory);
    }
}
