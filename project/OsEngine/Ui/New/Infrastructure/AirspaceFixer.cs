/*
 * Your rights to use code governed by this license http://o-s-a.net/license_simple_engine.pdf
 * Ваши права на использование кода регулируются данной лицензией http://o-s-a.net/license_simple_engine.pdf
 */

using System.Windows;
using System.Windows.Forms.Integration;
using System.Windows.Controls;
using System.Windows.Input;
using AvalonDock;

namespace OsEngine.Ui.New.Infrastructure
{
    /// <summary>
    /// Решение проблемы Airspace Problem для WindowsFormsHost.
    /// Проблема: WinForms контролы не могут быть отображены поверх WPF элементов
    /// при drag-and-drop операциях AvalonDock.
    /// Решение: Скрывать WindowsFormsHost во время drag-and-drop операций.
    /// </summary>
    public static class AirspaceFixer
    {
        /// <summary>
        /// Применить workaround для Airspace Problem к DockingManager.
        /// Скрывает все WindowsFormsHost во время drag-and-drop операций.
        /// </summary>
        /// <param name="dockingManager">DockingManager AvalonDock</param>
        public static void ApplyFix(DockingManager dockingManager)
        {
            if (dockingManager == null)
                return;

            dockingManager.PreviewMouseLeftButtonDown += (s, e) =>
            {
                HideAllWindowsFormsHost(dockingManager);
            };

            dockingManager.PreviewMouseLeftButtonUp += (s, e) =>
            {
                ShowAllWindowsFormsHost(dockingManager);
            };
        }

        /// <summary>
        /// Скрыть все WindowsFormsHost в DockingManager.
        /// </summary>
        private static void HideAllWindowsFormsHost(DockingManager dockingManager)
        {
            var windowsFormsHosts = FindVisualChildren<WindowsFormsHost>(dockingManager);
            foreach (var host in windowsFormsHosts)
            {
                host.Visibility = Visibility.Hidden;
            }
        }

        /// <summary>
        /// Показать все WindowsFormsHost в DockingManager.
        /// </summary>
        private static void ShowAllWindowsFormsHost(DockingManager dockingManager)
        {
            var windowsFormsHosts = FindVisualChildren<WindowsFormsHost>(dockingManager);
            foreach (var host in windowsFormsHosts)
            {
                host.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Найти все дочерние элементы указанного типа в визуальном дереве.
        /// </summary>
        private static System.Collections.Generic.IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj == null)
                yield break;

            for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(depObj); i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(depObj, i);
                if (child is T t)
                    yield return t;

                foreach (var childOfChild in FindVisualChildren<T>(child))
                    yield return childOfChild;
            }
        }
    }
}
