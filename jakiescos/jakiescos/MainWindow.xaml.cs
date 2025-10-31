using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace TodoListApp
{
    public partial class MainWindow : Window
    {
        private const string FilePath = "tasks.json";
        public ObservableCollection<TaskItem> Tasks { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            Tasks = LoadTasks();
            TaskList.ItemsSource = Tasks;
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TaskInput.Text))
            {
                Tasks.Add(new TaskItem { Text = TaskInput.Text, IsDone = false });
                TaskInput.Clear();
            }
        }

        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.Tag is TaskItem task)
            {
                Tasks.Remove(task);
            }
        }

        private ObservableCollection<TaskItem> LoadTasks()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    string json = File.ReadAllText(FilePath);
                    return JsonSerializer.Deserialize<ObservableCollection<TaskItem>>(json)
                           ?? new ObservableCollection<TaskItem>();
                }
            }
            catch { }
            return new ObservableCollection<TaskItem>();
        }

        private void SaveTasks()
        {
            string json = JsonSerializer.Serialize(Tasks);
            File.WriteAllText(FilePath, json);
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            SaveTasks();
            base.OnClosing(e);
        }
    }

    public class TaskItem
    {
        public string Text { get; set; }
        public bool IsDone { get; set; }
    }
}