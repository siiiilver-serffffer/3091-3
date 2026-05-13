using System;
using System.Windows.Forms;

namespace TaskManagerApp
{
    public partial class MainForm : Form
    {
        private TaskManager taskManager;

        public MainForm()
        {
            InitializeComponent();
            taskManager = new TaskManager();
            UpdateTaskList();
        }

        private void UpdateTaskList()
        {
            tasksListBox.Items.Clear();
            foreach (var task in taskManager.Tasks)
                tasksListBox.Items.Add(task.ToString());
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(descriptionTextBox.Text))
                {
                    MessageBox.Show("Введите описание задачи!", "Ошибка");
                    return;
                }
                taskManager.AddTask(descriptionTextBox.Text);
                descriptionTextBox.Clear();
                UpdateTaskList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void removeButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (tasksListBox.SelectedIndex == -1)
                {
                    MessageBox.Show("Выберите задачу для удаления!", "Ошибка");
                    return;
                }
                taskManager.RemoveTask(tasksListBox.SelectedIndex);
                UpdateTaskList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void toggleButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (tasksListBox.SelectedIndex == -1)
                {
                    MessageBox.Show("Выберите задачу для изменения статуса!", "Ошибка");
                    return;
                }
                taskManager.ToggleTaskCompletion(tasksListBox.SelectedIndex);
                UpdateTaskList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}