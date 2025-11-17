using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LB_8
{
    public partial class Form1 : Form
    {
        private Stack myStack = new Stack();

        private int stackSize = 0;
        public Form1()
        {
            InitializeComponent();
            buttonAdd.Enabled = true;
            buttonRemove.Enabled = false;
            buttonCalculate.Enabled = false;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            // 1. Очищення попереднього стану
            myStack.Clear();
            listBoxStack.Items.Clear();
            buttonRemove.Enabled = false;
            buttonCalculate.Enabled = false;

            // 2. Зчитування та перевірка розміру стеку
            if (!int.TryParse(textBoxSize.Text, out stackSize) || stackSize <= 0)
            {
                MessageBox.Show("Будь ласка, введіть коректний розмір стеку (ціле число > 0).", "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. Заповнення стеку
            for (int i = 0; i < stackSize; i++)
            {
                string input = Microsoft.VisualBasic.Interaction.InputBox(
                    $"Введіть елемент {i + 1} з {stackSize}:",
                    "Введення елементів",
                    "0");

                if (int.TryParse(input, out int number))
                {
                    myStack.Push(number); // КОМЕНТАР: Додавання елемента до стеку (операція Push)
                                          // Оновлення ListBox (стек відображається від першого доданого до останнього)
                    listBoxStack.Items.Insert(0, number.ToString());
                }
                else if (input != "") // Ігноруємо порожній ввід (якщо натиснуто "Скасувати")
                {
                    MessageBox.Show("Некоректний формат числа. Спробуйте ще раз.", "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    i--; // Повторити ітерацію для коректного вводу
                }
            }

            // 4. Оновлення стану кнопок
            if (myStack.Count > 0)
            {
                buttonRemove.Enabled = true;
                buttonCalculate.Enabled = true;
            }
        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            if (myStack.Count > 0)
            {
                int poppedElement = (int)myStack.Pop(); // КОМЕНТАР: Видалення верхнього елемента (операція Pop)
                listBoxStack.Items.RemoveAt(0); // Видаляємо перший елемент зі списку, оскільки він відповідає верхівці стеку

                MessageBox.Show($"Видалено елемент: {poppedElement}", "Видалення", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // Оновлення стану кнопок, якщо стек став порожнім
            if (myStack.Count == 0)
            {
                buttonRemove.Enabled = false;
                buttonCalculate.Enabled = false;
                MessageBox.Show("Стек порожній.", "Порожній стек", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            if (myStack.Count == 0)
            {
                MessageBox.Show("Стек порожній. Додайте елементи для обчислення.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            long negativeSum = 0; // Використовуємо long для запобігання переповненню

            // КОМЕНТАР: Створення тимчасового стеку, оскільки для обходу ми використовуємо Peek/Pop, 
            // що руйнує оригінальний стек. Якщо потрібно зберегти оригінальний, 
            // робимо копію або використовуємо масив, як тут.
            object[] tempArray = myStack.ToArray();

            // КОМЕНТАР: Ітерація по елементах стеку (через масив-копію)
            foreach (object item in tempArray)
            {
                if (item is int number) // Перевірка типу
                {
                    // КОМЕНТАР: Перевірка на від'ємність
                    if (number < 0)
                    {
                        negativeSum += number; // КОМЕНТАР: Додавання від'ємного елемента до суми
                    }
                }
            }

            // КОМЕНТАР: Виведення результату
            MessageBox.Show($"Сума від'ємних елементів стеку: {negativeSum}", "Результат обчислення", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
