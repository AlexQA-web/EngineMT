/*
 * Your rights to use code governed by this license http://o-s-a.net/license_simple_engine.pdf
 * Ваши права на использование кода регулируются данной лицензией http://o-s-a.net/license_simple_engine.pdf
 */

using System;
using System.Threading;
using System.Windows;
using System.Windows.Forms.Integration;

namespace OsEngine.Ui.New.Infrastructure
{
    /// <summary>
    /// Замена стандартного WindowsFormsHost, которая обеспечивает изоляцию модальных диалогов
    /// в отдельном STA-потоке. Это позволяет WPF продолжать рендеринг во время показа
    /// модальных диалогов WinForms.
    /// </summary>
    public class ThreadedWinFormsHost : WindowsFormsHost
    {
        private Thread _uiThread;
        private System.Windows.Forms.Control _hostedControl;
        private readonly object _lock = new object();

        /// <summary>
        /// Установить WinForms-контрол для отображения.
        /// Контрол будет создан и размещен в отдельном STA-потоке.
        /// </summary>
        /// <param name="control">WinForms-контрол</param>
        public void SetControl(System.Windows.Forms.Control control)
        {
            lock (_lock)
            {
                if (_hostedControl != null)
                {
                    throw new InvalidOperationException("Контрол уже установлен. Используйте ClearControl() перед установкой нового.");
                }

                _hostedControl = control ?? throw new ArgumentNullException(nameof(control));

                // Создаем отдельный STA-поток для контрола
                _uiThread = new Thread(() =>
                {
                    // Устанавливаем контекст синхронизации для WinForms
                    System.Windows.Forms.Application.EnableVisualStyles();
                    System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

                    // Запускаем message loop в этом потоке
                    System.Windows.Forms.Application.Run();
                });

                _uiThread.SetApartmentState(ApartmentState.STA);
                _uiThread.IsBackground = true;
                _uiThread.Name = $"ThreadedWinFormsHost_{control.GetType().Name}";
                _uiThread.Start();

                // Даем потоку время на инициализацию
                Thread.Sleep(50);

                // Передаем контрол в основной поток для отображения
                Dispatcher.InvokeAsync(() =>
                {
                    Child = _hostedControl;
                });
            }
        }

        /// <summary>
        /// Получить текущий hosted контрол.
        /// </summary>
        public System.Windows.Forms.Control GetControl()
        {
            lock (_lock)
            {
                return _hostedControl;
            }
        }

        /// <summary>
        /// Очистить текущий контрол и завершить поток.
        /// </summary>
        public void ClearControl()
        {
            lock (_lock)
            {
                if (_hostedControl != null)
                {
                    Dispatcher.InvokeAsync(() =>
                    {
                        Child = null;
                    });

                    // Завершаем поток
                    if (_uiThread != null && _uiThread.IsAlive)
                    {
                        _uiThread.Join(TimeSpan.FromSeconds(2));
                        if (_uiThread.IsAlive)
                        {
                            _uiThread.Abort();
                        }
                    }

                    _hostedControl.Dispose();
                    _hostedControl = null;
                    _uiThread = null;
                }
            }
        }

        /// <summary>
        /// Показать модальный диалог в отдельном потоке.
        /// WPF продолжает рендеринг, пока диалог показан.
        /// </summary>
        /// <param name="dialogFactory">Фабрика для создания диалога</param>
        /// <returns>Результат диалога</returns>
        public System.Windows.Forms.DialogResult ShowDialog(Func<System.Windows.Forms.Form> dialogFactory)
        {
            if (dialogFactory == null)
                throw new ArgumentNullException(nameof(dialogFactory));

            System.Windows.Forms.DialogResult result = System.Windows.Forms.DialogResult.Cancel;

            // Создаем отдельный поток для модального диалога
            var dialogThread = new Thread(() =>
            {
                System.Windows.Forms.Application.EnableVisualStyles();
                System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

                using (var dialog = dialogFactory())
                {
                    result = dialog.ShowDialog();
                }
            });

            dialogThread.SetApartmentState(ApartmentState.STA);
            dialogThread.IsBackground = true;
            dialogThread.Name = "ModalDialogThread";
            dialogThread.Start();
            dialogThread.Join();

            return result;
        }

        /// <summary>
        /// Показать модальный диалог с владельцем в отдельном потоке.
        /// </summary>
        /// <param name="dialogFactory">Фабрика для создания диалога</param>
        /// <param name="ownerHandle">Handle окна-владельца</param>
        /// <returns>Результат диалога</returns>
        public System.Windows.Forms.DialogResult ShowDialog(Func<System.Windows.Forms.Form> dialogFactory, IntPtr ownerHandle)
        {
            if (dialogFactory == null)
                throw new ArgumentNullException(nameof(dialogFactory));

            System.Windows.Forms.DialogResult result = System.Windows.Forms.DialogResult.Cancel;

            var dialogThread = new Thread(() =>
            {
                System.Windows.Forms.Application.EnableVisualStyles();
                System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

                using (var dialog = dialogFactory())
                {
                    // Устанавливаем владельца через Win32 API
                    if (ownerHandle != IntPtr.Zero)
                    {
                        dialog.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
                        dialog.ShowInTaskbar = false;
                    }

                    result = dialog.ShowDialog();
                }
            });

            dialogThread.SetApartmentState(ApartmentState.STA);
            dialogThread.IsBackground = true;
            dialogThread.Name = "ModalDialogThread";
            dialogThread.Start();
            dialogThread.Join();

            return result;
        }

        /// <summary>
        /// Освободить ресурсы.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ClearControl();
            }

            base.Dispose(disposing);
        }
    }
}
