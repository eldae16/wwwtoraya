using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using WindowsFormsApp1.ModelData;
using WindowsFormsApp1.UserElement;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private enum SvipeType
        {
            Left,
            Right
        }

        // Перечисление для удобной перемотки элементов
        private Model1 model = new Model1();
        // Модель объекта для работы с БД
        private List<Product> products = new List<Product>();
        // Процесс списка для хранения данных из таблицы Product
        private int SvipeID;
        // SvipeID переменная для номера записи текущего элемента.

        public Form1()
        {
            InitializeComponent();
            LoadProducts();
            CreateTile();
        }

        // Метод для загрузки первоначальных данных
        private void LoadProducts()
        {
            products.Clear();
            SvipeID = 0;
            // Получение всех товаров из БД
            products = model.Product.ToList();

            if (products.Count >= 6)
            {
                labelCount.Text = $"c {SvipeID + 1} по {SvipeID + 6} из {products.Count} Товаров";
            }
            else if (products.Count > 0)
            {
                labelCount.Text = $"c 1 по {products.Count} из {products.Count} Товаров";
            }
            else
            {
                labelCount.Text = $"c 0 из {products.Count} Товаров";
            }
        }

        // Метод для добавления элементов
        private void CreateTile()
        {
            // Метод удаления всех элементов из FlowLayoutPanel
            FLPTile.Controls.Clear();
            // FLPTile - мое имя элемента FlowLayoutPanel

            SetTextLabel(); // Установка текста в метке

            for (int i = 0; i < 6; i++)
            {
                if (products.Count > i + SvipeID)
                {
                    int count = i + SvipeID;
                    // Создание нового объекта элемента UserTile
                    UserTile tile = new UserTile();
                    tile.Fill(products[count]);
                    // Добавление созданного объекта элемента UserTile
                    // В FLPTile (отображения на экране)
                    FLPTile.Controls.Add(tile);
                }
            }
        }

        // Метод для обновления текста метки
        private void SetTextLabel()
        {
            if (products.Count >= 6)
            {
                labelCount.Text = $"c {SvipeID + 1} по {Math.Min(SvipeID + 6, products.Count)} из {products.Count} Товаров";
            }
            else if (products.Count > 0)
            {
                labelCount.Text = $"c {SvipeID + 1} по {products.Count} из {products.Count} Товаров";
            }
            else
            {
                labelCount.Text = $"c 0 из {products.Count} Товаров";
            }
        }

        // Метод для поиска элементов в БД по имени
        private void Search()
        {
            products.Clear();
            SvipeID = 0;
            // Поиск в БД, где Поле Title содержит написанное в textBoxSearch
            products = model.Product.Where(
                x => x.Title.Contains(textBox1.Text)).ToList();
            labelNothing.Visible = products.Count == 0 ? true : false;
            CreateTile();
        }

        // Метод перемотки элементов
        private void Svipe(SvipeType svipeType)
        {
            if (svipeType == SvipeType.Left && SvipeID != 0)
            {
                SvipeID--;
                CreateTile();
            }
            if (svipeType == SvipeType.Right && SvipeID + 5 < products.Count - 1)
            {
                SvipeID++;
                CreateTile();
            }
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonNextRight_Click(object sender, EventArgs e)
        {
            Svipe(SvipeType.Right);
        }

        private void buttonNextLeft_Click(object sender, EventArgs e)
        {
            Svipe(SvipeType.Left);
        }

        private void buttonRight2_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 6; i++)
                Svipe(SvipeType.Right);
        }

        private void buttonLeft2_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 6; i++)
                Svipe(SvipeType.Left);
        }

        // Обработчик для поиска (добавлен для textBoxSearch или кнопки поиска)
        private void textBoxSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                Search();
            }
        }

        // Обработчик для кнопки поиска (если есть)
        private void buttonSearch_Click(object sender, EventArgs e)
        {
            Search();
        }
    }
}
