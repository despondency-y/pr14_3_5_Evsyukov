using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace prakt14_Evsyukov
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox_N_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_Result_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.TryParse(textBox_N.Text, out int n) && n >= 1)
                {
                    Queue<int> numbers = new Queue<int>();
                    string result = "";
                    for (int i = 1; i <= n; i++)
                    {
                        numbers.Enqueue(i);
                    }
                    while (numbers.Count > 0)
                    {
                        result = result + numbers.Dequeue() + " ";
                    }
                    textBox_Result.Text = result;
                }
                else { MessageBox.Show("Ошибка: n должна быть > 1", "Ошибка"); }
            }
            catch (Exception) { MessageBox.Show("Ошибка: некорректные данные", "Ошибка"); }
            
        }

        private void button_Info_Click(object sender, EventArgs e)
        {
            try
            {
                Queue<Person> young = new Queue<Person>();
                Queue<Person> others = new Queue<Person>();
                string[] lines = File.ReadAllLines("persons.txt");
                foreach (string line in lines)
                {
                    string[] data = line.Split(' ');
                    if (data.Length >= 5)
                    {
                        Person p = new Person();
                        p.LastName = data[0];
                        p.FirstName = data[1];
                        p.MiddleName = data[2];
                        p.Age = int.Parse(data[3]);
                        p.Weight = int.Parse(data[4]);
                        if (p.Age < 40) young.Enqueue(p);
                        else others.Enqueue(p);
                    }
                }
                textBox1.Clear();
                textBox1.AppendText("--- Младше 40 лет ---\r\n");
                while (young.Count > 0)
                {
                    Person p = young.Dequeue();
                    textBox1.AppendText($"{p.LastName} {p.FirstName} {p.MiddleName}, {p.Age} лет\r\n");
                }
                textBox1.AppendText("\r\n--- Остальные ---\r\n");
                while (others.Count > 0)
                {
                    Person p = others.Dequeue();
                    textBox1.AppendText($"{p.LastName} {p.FirstName} {p.MiddleName}, {p.Age} лет\r\n");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button_Sort_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists("persons.txt"))
                {
                    MessageBox.Show("Файл persons.txt не найден.", "Ошибка");
                    return;
                }

                List<Person> people = new List<Person>();
                string[] lines = File.ReadAllLines("persons.txt");

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string[] data = line.Split(' ');
                    if (data.Length >= 5)
                    {
                        Person p = new Person();
                        p.LastName = data[0];
                        p.FirstName = data[1];
                        p.MiddleName = data[2];
                        p.Age = int.Parse(data[3]);
                        p.Weight = int.Parse(data[4]);
                        people.Add(p);
                    }
                }
                textBox1.Clear();
                textBox1.AppendText("--- Сортировка по алфавиту ---\r\n");
                
                var groups = people
                    .GroupBy(p => p.LastName[0])
                    .OrderBy(g => g.Key);

                foreach (var group in groups)
                {
                    var sorted = group.OrderBy(p => p.Age);
                    foreach (Person p in sorted)
                    {
                        textBox1.AppendText($"{p.LastName} {p.FirstName} {p.MiddleName} {p.Age} {p.Weight}\r\n");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        /*private void button_Clear_Click(object sender, EventArgs e)
        {

        }*/
    }
}
