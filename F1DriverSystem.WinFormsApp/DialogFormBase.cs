using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using F1DriverSystem.Shared;

namespace F1DriverSystem.WinFormsApp
{
    /// <summary>Общая часть дополнительных окон: показ, закрытие и сообщения.</summary>
    public class DialogFormBase : Form, IDialogView
    {
        public void ShowDialogView() { ShowDialog(); }

        public void CloseView() { Close(); }

        public void ShowMessage(string message)
        {
            MessageBox.Show(this, message, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void ShowError(string message)
        {
            MessageBox.Show(this, message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public bool Confirm(string question)
        {
            return MessageBox.Show(this, question, "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        /// <summary>Выводит строки в таблицу. Столбцы без заголовка в словаре скрываются.</summary>
        protected static void Fill<T>(DataGridView grid, IReadOnlyList<T> rows, Dictionary<string, string> headers)
        {
            grid.DataSource = rows.ToList();
            foreach (DataGridViewColumn column in grid.Columns)
            {
                string header;
                column.Visible = headers.TryGetValue(column.Name, out header);
                if (column.Visible) column.HeaderText = header;
            }
        }
    }
}
