/*
 * Your rights to use code governed by this license http://o-s-a.net/license_simple_engine.pdf
 * Ваши права на использование кода регулируются данной лицензией http://o-s-a.net/license_simple_engine.pdf
*/

using System.Collections.Generic;
using System.Windows.Controls;
using OsEngine.Entity;
using OsEngine.Journal;

namespace OsEngine.Ui.New.Views.Wrappers
{
    /// <summary>
    /// Прокси-обёртка для JournalUi2 (WPF Window).
    /// Не использует WindowsFormsHost, т.к. JournalUi2 - это WPF Window.
    /// Открывает JournalUi2 через .Show() как отдельное окно.
    /// </summary>
    public partial class JournalHost : UserControl
    {
        private JournalUi2 _journalUi;

        public JournalHost()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Показать окно JournalUi2.
        /// </summary>
        /// <param name="botsJournals">Список журналов ботов</param>
        /// <param name="startProgram">Программа запуска</param>
        public void ShowDialog(List<BotPanelJournal> botsJournals, StartProgram startProgram)
        {
            if (_journalUi == null || !_journalUi.IsLoaded)
            {
                _journalUi = new JournalUi2(botsJournals, startProgram);
            }

            _journalUi.Show();
            _journalUi.Activate();
        }

        /// <summary>
        /// Освободить ресурсы.
        /// </summary>
        public void Dispose()
        {
            if (_journalUi != null)
            {
                _journalUi.Close();
                _journalUi = null;
            }
        }
    }
}
