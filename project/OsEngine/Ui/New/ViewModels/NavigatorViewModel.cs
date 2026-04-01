using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Material.Icons;

namespace OsEngine.Ui.New.ViewModels
{
    public class NavigatorViewModel : BaseViewModel
    {
        public ObservableCollection<NavigatorNodeViewModel> Nodes { get; } = new();

        public ICommand OpenBotCommand { get; }
        public ICommand StartBotCommand { get; }
        public ICommand StopBotCommand { get; }
        public ICommand DeleteBotCommand { get; }

        public NavigatorViewModel()
        {
            OpenBotCommand = new RelayCommand<NavigatorNodeViewModel>(OpenBot);
            StartBotCommand = new RelayCommand<NavigatorNodeViewModel>(StartBot);
            StopBotCommand = new RelayCommand<NavigatorNodeViewModel>(StopBot);
            DeleteBotCommand = new RelayCommand<NavigatorNodeViewModel>(DeleteBot);

            // Инициализация дерева навигации
            InitializeTree();
        }

        private void InitializeTree()
        {
            // Создание корневого узла "Боты"
            var botsNode = new NavigatorNodeViewModel
            {
                Name = "Боты",
                Type = NodeType.BotGroup,
                IsExpanded = true,
                Icon = MaterialIconKind.Robot
            };

            // Добавление тестовых узлов
            var portfolioNode = new NavigatorNodeViewModel
            {
                Name = "Портфель 1",
                Type = NodeType.Portfolio,
                IsExpanded = true,
                Icon = MaterialIconKind.Wallet
            };

            var strategyNode = new NavigatorNodeViewModel
            {
                Name = "Торговый робот 1",
                Type = NodeType.Strategy,
                Status = "Остановлен",
                Icon = MaterialIconKind.ChartLine
            };

            portfolioNode.Children.Add(strategyNode);
            botsNode.Children.Add(portfolioNode);
            Nodes.Add(botsNode);
        }

        private void OpenBot(NavigatorNodeViewModel node)
        {
            if (node?.Type == NodeType.Strategy)
            {
                // Открытие окна робота через INavigationService
                // Реализация будет в задаче 2.6
            }
        }

        private void StartBot(NavigatorNodeViewModel node)
        {
            if (node?.Type == NodeType.Strategy)
            {
                node.Status = "Запущен";
            }
        }

        private void StopBot(NavigatorNodeViewModel node)
        {
            if (node?.Type == NodeType.Strategy)
            {
                node.Status = "Остановлен";
            }
        }

        private void DeleteBot(NavigatorNodeViewModel node)
        {
            if (node?.Type == NodeType.Strategy)
            {
                var parentNode = FindParentNode(Nodes, node);
                if (parentNode != null)
                {
                    parentNode.Children.Remove(node);
                }
            }
        }

        private NavigatorNodeViewModel FindParentNode(ObservableCollection<NavigatorNodeViewModel> nodes, NavigatorNodeViewModel target)
        {
            foreach (var node in nodes)
            {
                if (node.Children.Contains(target))
                {
                    return node;
                }

                var result = FindParentNode(node.Children, target);
                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }

        public override void Dispose()
        {
            // Очистка ресурсов
            base.Dispose();
        }
    }

    public enum NodeType
    {
        BotGroup,
        Portfolio,
        Strategy
    }
}
