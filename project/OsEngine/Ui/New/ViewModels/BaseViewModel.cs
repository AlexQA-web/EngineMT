using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;

namespace OsEngine.Ui.New.ViewModels
{
    /// <summary>
    /// Базовый класс для всех ViewModel в новом UI.
    /// Наследуется от ObservableObject (CommunityToolkit.Mvvm).
    /// Предоставляет thread-safe методы для обновления коллекций из non-UI потоков.
    /// </summary>
    public abstract class BaseViewModel : ObservableObject, IDisposable
    {
        private readonly Dispatcher _dispatcher;

        protected BaseViewModel()
        {
            _dispatcher = Application.Current?.Dispatcher ?? Dispatcher.CurrentDispatcher;
        }

        #region Thread-safe методы обновления коллекций

        /// <summary>
        /// Безопасно добавляет элемент в коллекцию из любого потока.
        /// </summary>
        protected void SafeAdd<T>(ObservableCollection<T> collection, T item)
        {
            if (collection == null) throw new ArgumentNullException(nameof(collection));

            if (_dispatcher.CheckAccess())
            {
                collection.Add(item);
            }
            else
            {
                _dispatcher.InvokeAsync(() => collection.Add(item), DispatcherPriority.DataBind);
            }
        }

        /// <summary>
        /// Безопасно удаляет элемент из коллекции из любого потока.
        /// </summary>
        protected bool SafeRemove<T>(ObservableCollection<T> collection, T item)
        {
            if (collection == null) throw new ArgumentNullException(nameof(collection));

            if (_dispatcher.CheckAccess())
            {
                return collection.Remove(item);
            }
            else
            {
                bool result = false;
                _dispatcher.InvokeAsync(() => result = collection.Remove(item), DispatcherPriority.DataBind);
                return result;
            }
        }

        /// <summary>
        /// Безопасно очищает коллекцию из любого потока.
        /// </summary>
        protected void SafeClear<T>(ObservableCollection<T> collection)
        {
            if (collection == null) throw new ArgumentNullException(nameof(collection));

            if (_dispatcher.CheckAccess())
            {
                collection.Clear();
            }
            else
            {
                _dispatcher.InvokeAsync(() => collection.Clear(), DispatcherPriority.DataBind);
            }
        }

        /// <summary>
        /// Безопасно заменяет все элементы коллекции из любого потока.
        /// </summary>
        protected void SafeUpdate<T>(ObservableCollection<T> collection, IEnumerable<T> newItems)
        {
            if (collection == null) throw new ArgumentNullException(nameof(collection));
            if (newItems == null) throw new ArgumentNullException(nameof(newItems));

            if (_dispatcher.CheckAccess())
            {
                collection.Clear();
                foreach (var item in newItems)
                {
                    collection.Add(item);
                }
            }
            else
            {
                _dispatcher.InvokeAsync(() =>
                {
                    collection.Clear();
                    foreach (var item in newItems)
                    {
                        collection.Add(item);
                    }
                }, DispatcherPriority.DataBind);
            }
        }

        /// <summary>
        /// Безопасно вставляет элемент в коллекцию по индексу из любого потока.
        /// </summary>
        protected void SafeInsert<T>(ObservableCollection<T> collection, int index, T item)
        {
            if (collection == null) throw new ArgumentNullException(nameof(collection));

            if (_dispatcher.CheckAccess())
            {
                collection.Insert(index, item);
            }
            else
            {
                _dispatcher.InvokeAsync(() => collection.Insert(index, item), DispatcherPriority.DataBind);
            }
        }

        /// <summary>
        /// Безопасно удаляет элемент из коллекции по индексу из любого потока.
        /// </summary>
        protected void SafeRemoveAt<T>(ObservableCollection<T> collection, int index)
        {
            if (collection == null) throw new ArgumentNullException(nameof(collection));

            if (_dispatcher.CheckAccess())
            {
                collection.RemoveAt(index);
            }
            else
            {
                _dispatcher.InvokeAsync(() => collection.RemoveAt(index), DispatcherPriority.DataBind);
            }
        }

        /// <summary>
        /// Безопасно выполняет действие над коллекцией из любого потока.
        /// </summary>
        protected void SafeInvoke(Action action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));

            if (_dispatcher.CheckAccess())
            {
                action();
            }
            else
            {
                _dispatcher.InvokeAsync(action, DispatcherPriority.DataBind);
            }
        }

        #endregion

        #region IDisposable

        private bool _disposed = false;

        /// <summary>
        /// Освобождает ресурсы. Переопределите в наследниках для отписки от событий.
        /// </summary>
        public virtual void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
            }
        }

        /// <summary>
        /// Проверяет, был ли объект уже освобождён.
        /// </summary>
        protected bool IsDisposed => _disposed;

        /// <summary>
        /// Выбрасывает ObjectDisposedException, если объект был освобождён.
        /// </summary>
        protected void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(GetType().FullName);
            }
        }

        #endregion
    }
}
