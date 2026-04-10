using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace prKol_ind1_Taztdinova_v8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ProcessFile(openFileDialog.FileName);
                        labelInfo.Text = $"Файл: {Path.GetFileName(openFileDialog.FileName)}";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }

        private void ProcessFile(string filePath)
        {
            Queue<Employee> young = new Queue<Employee>();
            Queue<Employee> others = new Queue<Employee>();

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                Employee emp = new Employee
                {
                    LastName = parts[0],
                    FirstName = parts[1],
                    Patronymic = parts[2],
                    Gender = parts[3],
                    Age = int.Parse(parts[4]),
                    Salary = decimal.Parse(parts[5])
                };

                if (emp.Age < 30)
                    young.Enqueue(emp);
                else
                    others.Enqueue(emp);
            }

            listBoxResult.Items.Clear();

            listBoxResult.Items.Add("МЛАДШЕ 30 ЛЕТ");
            listBoxResult.Items.Add($"Всего: {young.Count}");
            listBoxResult.Items.Add("");

            while (young.Count > 0)
                listBoxResult.Items.Add(young.Dequeue().ToString());

            listBoxResult.Items.Add("");
            listBoxResult.Items.Add("30 ЛЕТ И СТАРШЕ");
            listBoxResult.Items.Add($"Всего: {others.Count}");
            listBoxResult.Items.Add("");

            while (others.Count > 0)
                listBoxResult.Items.Add(others.Dequeue().ToString());
        }
    }

}
