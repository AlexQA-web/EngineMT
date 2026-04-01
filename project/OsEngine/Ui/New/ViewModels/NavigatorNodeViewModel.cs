using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Material.Icons;

namespace OsEngine.Ui.New.ViewModels
{
    public class NavigatorNodeViewModel : BaseViewModel
    {
        public string Name { get; set; }
        
        public NodeType Type { get; set; }
        
        public string Status { get; set; }
        
        public MaterialIconKind Icon { get; set; }
        
        public ObservableCollection<NavigatorNodeViewModel> Children { get; } = new();
        
        private bool _isExpanded;
        public bool IsExpanded
        {
            get => _isExpanded;
            set => SetProperty(ref _isExpanded, value);
        }
        
        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        public NavigatorNodeViewModel()
        {
            // Установка иконки в зависимости от типа узла
            SetIconByType();
        }

        private void SetIconByType()
        {
            switch (Type)
            {
                case NodeType.BotGroup:
                    Icon = MaterialIconKind.Robot;
                    break;
                case NodeType.Portfolio:
                    Icon = MaterialIconKind.Wallet;
                    break;
                case NodeType.Strategy:
                    Icon = MaterialIconKind.ChartLine;
                    break;
                default:
                    Icon = MaterialIconKind.File;
                    break;
            }
        }

        public override void Dispose()
        {
            // Очистка ресурсов
            foreach (var child in Children)
            {
                if (child is IDisposable disposable)
                {
                    disposable.Dispose();
                }
            }
            
            base.Dispose();
        }
    }
}