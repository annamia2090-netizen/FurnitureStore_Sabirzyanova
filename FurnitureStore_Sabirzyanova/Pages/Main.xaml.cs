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
using FurnitureStore_Sabirzyanova.Classes;

namespace FurnitureStore_Sabirzyanova.Pages
{
    /// <summary>
    /// Логика взаимодействия для Main.xaml
    /// </summary>
    public partial class Main : Page
    {
        public List<Item> items = new List<Item>();
        public Main()
        {
            InitializeComponent();
            items.Add(new Item("Шкаф", 20000, "img1.jpg"));
            items.Add(new Item("Стол", 8000, "img2.jpg"));
            items.Add(new Item("Диван", 3000, "img3.jpg"));
            items.Add(new Item("Стул", 25000, "img4.jpg"));
            items.Add(new Item("Кровать", 18000, "img5.jpg"));
            items.Add(new Item("Тумба", 12000, "img6.jpg"));
            LoadItems();
        }
        public void LoadItems() {
            parent.Children.Clear(); 
            foreach (Item item in items) {
                parent.Children.Add(new Elements.Item(item));
            }
        }
    }
}
