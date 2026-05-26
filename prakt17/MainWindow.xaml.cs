using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace prakt17
{
    public partial class MainWindow : Window
    {
        // поля
        string[] text;
        char[] separators = { ' ', ',', '.', ':' };


        public MainWindow()
        {
            InitializeComponent();
        }

        private void Task1_Click(object sender, RoutedEventArgs e)
        {
            if (Task2.Visibility == Visibility.Visible && Task3.Visibility == Visibility.Visible && Task4.Visibility == Visibility.Visible)
            {
                Task2.Visibility = Visibility.Hidden;
                Task4.Visibility = Visibility.Hidden;
                Task3.Visibility = Visibility.Hidden;
            }
            Task1.Visibility = Visibility.Visible;
            string fileName = "File.txt";
            string tet = File.ReadAllText(fileName);
            text = tet.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            txt.Text = tet;
        }

        private void Exit_Click(object sender, RoutedEventArgs e)  //выход
        {
            this.Close();
        }

        private void Find_Click(object sender, RoutedEventArgs e) //поиск
        {
            if (!string.IsNullOrWhiteSpace(txt.Text))
            {
                if (!string.IsNullOrWhiteSpace(FindWord.Text))
                {
                    string findWord = FindWord.Text;
                    var result = from word in text where word.ToLower() == findWord.ToLower() select word; //сравнивает введенное слово со словом из массива и возвращает совпадение
                    Result.Text = $"Кол-во повторов слова в тексте: {result.Count()}";
                }
            }
        }

        private void Task2_Click(object sender, RoutedEventArgs e) // Начало
        {
            if (Task1.Visibility == Visibility.Visible && Task3.Visibility == Visibility.Visible && Task4.Visibility == Visibility.Visible)
            {
                Task1.Visibility = Visibility.Hidden;
                Task4.Visibility = Visibility.Hidden;
                Task3.Visibility = Visibility.Hidden;
            }
            Task2.Visibility = Visibility.Visible;
            if (!string.IsNullOrWhiteSpace(txtInputWord2.Text))
            {
                string[] lineArray = txtInputWord2.Text.Split(separators, StringSplitOptions.RemoveEmptyEntries);

                var Digits = from symbol in txtInputWord2.Text where char.IsDigit(symbol) select symbol;
                var before = txtInputWord2.Text.TakeWhile(x => x != '/'); //Возвращает символы до /
                var after = txtInputWord2.Text.SkipWhile(x => x != '/').Skip(1); //Возвращает символы после /

                string lineAfter = "";
                string lineBefore = "";

                foreach (char item in after)       //Собирает строку
                {
                    if (char.IsLower(item))
                    {
                        lineAfter += char.ToUpper(item);
                    }
                    else
                    {
                        lineAfter += char.ToLower(item);
                    }
                }

                foreach (char item in before) //Собирает строку из символов до /
                {
                    lineBefore += item;
                }

                string[] afterArray = lineAfter.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                string[] beforeArray = lineBefore.Split(separators, StringSplitOptions.RemoveEmptyEntries); // разделяет слова, используя массив символов separators и ложит их в массив

                string[] fullArray = beforeArray.Concat(afterArray).ToArray(); // соединяет оба массива

                Result2.Text = $"Кол-во цифр: {Digits.Count()}";
                Result3.Text = $"До '/': {string.Join(" ", beforeArray)}";
                Result4.Text = $"После '/': {string.Join(" ", afterArray)}";

                using (StreamWriter sw = File.CreateText("Task2Results.txt"))
                {
                    foreach (var item in fullArray)
                    {
                        sw.WriteLine(item);
                    }
                }
            }
        }

        private void Task3_Click(object sender, RoutedEventArgs e)
        {

            if (Task1.Visibility == Visibility.Visible && Task2.Visibility == Visibility.Visible && Task4.Visibility == Visibility.Visible)
            {
                Task1.Visibility = Visibility.Hidden;
                Task4.Visibility = Visibility.Hidden;
                Task2.Visibility = Visibility.Hidden;
            }
            Task3.Visibility = Visibility.Visible;
            if (txtInputWord3 != null && txtInputWord3.Text != "")
            {
                string[] arraylist = txtInputWord3.Text.Split(';');
                double[] array = new double[arraylist.Length];
                for (int i = 0; i < arraylist.Length; i ++)
                {
                    array[i] = Convert.ToDouble(arraylist[i]);
                }
                // а) Подсчет частоты элементов
                Dictionary<double, int> frequencies = new Dictionary<double, int>();
                foreach (double num in array)
                {
                    if (frequencies.ContainsKey(num))
                        frequencies[num]++;
                    else
                        frequencies[num] = 1;
                }

                string text = "";
                foreach (var pair in frequencies)
                {
                    text = $"{pair.Key}\t{pair.Value}";
                }
                Result5.Text = text;

                // б) Создание нового массива: a[i] = a[i] * частоту
                double[] newArray = new double[array.Length];
                for (int i = 0; i < array.Length; i++)
                {
                    int freq = frequencies[array[i]];
                    newArray[i] = array[i] * freq;
                }

                // Вывод нового массива
                Result6.Text = string.Join("; ", newArray);
            }
        }

        class Country
        {
            public string Name { get; set; }
            public int Population { get; set; }
            public string OriginalPopulationString { get; set; } // Для сохранения исходного формата вывода
        }

        private void Task4_Click(object sender, RoutedEventArgs e)
        {
            if (Task1.Visibility == Visibility.Visible && Task3.Visibility == Visibility.Visible && Task2.Visibility == Visibility.Visible)
            {
                Task1.Visibility = Visibility.Hidden;
                Task2.Visibility = Visibility.Hidden;
                Task3.Visibility = Visibility.Hidden;
            }
            Task4.Visibility = Visibility.Visible;
            string filePath = "countries.txt";
            List<Country> countries = new List<Country>();
            string text = txtInputWord4.Text;
            foreach (string line in File.ReadAllLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                // Находим позицию первой цифры, чтобы отделить имя от численности
                int firstDigitIndex = line.IndexOfAny("0123456789".ToCharArray());
                if (firstDigitIndex > 0)
                {
                    string name = line.Substring(0, firstDigitIndex).Trim();
                    string popStr = line.Substring(firstDigitIndex).Trim();

                    // Удаляем пробелы из строки с числом для успешного парсинга
                    string cleanPopStr = popStr.Replace(" ", "").Replace("\u00A0", "");

                    if (int.TryParse(cleanPopStr, out int population))
                    {
                        countries.Add(new Country
                        {
                            Name = name,
                            Population = population,
                            OriginalPopulationString = popStr
                        });
                    }
                }
                string nn = txtInputWorld5.Text;
                if (nn != null && nn != "")
                {
                    string mis = "";
                    for (int i = 0; i < nn.Length; i++)
                    {
                        if (!char.IsDigit(nn[i])) mis = "mistake";
                    }
                    if (mis == "")
                    {
                        int n = Convert.ToInt32(nn);
                        var result = countries
                            .Where(c => c.Population > n)
                            .OrderBy(c => c.Name.Length)
                            .ThenBy(c => c.Name, StringComparer.Ordinal)
                            .ToList();
                        string text1 = "";
                        foreach (var country in result)
                        {
                            text1 += $"{country.Name} {country.OriginalPopulationString}\n";
                        }
                        Result7.Text = text1;
                    }
                }

            }
        }
    }
}
