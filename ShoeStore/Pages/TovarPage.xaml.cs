using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ShoeStore.Models;
using ShoeStore.Windows;

namespace ShoeStore.Pages
{
    public partial class TovarPage : Page
    {
        private ShoeStoreEntities1 db;
        private List<TovarDisplay> allTovarList;
        private List<Category> categories;
        private List<Proizvoditel> manufacturers;

        public TovarPage()
        {
            InitializeComponent();
            db = new ShoeStoreEntities1();
            LoadFilters();
            LoadData();

            if (App.CurrentUserRole == 1)
            {
                btnAdd.Visibility = Visibility.Visible;
                btnEdit.Visibility = Visibility.Visible;
                btnDelete.Visibility = Visibility.Visible;
                FilterPanel.Visibility = Visibility.Visible;
            }
            else if (App.CurrentUserRole == 2)
            {
                btnAdd.Visibility = Visibility.Collapsed;
                btnEdit.Visibility = Visibility.Collapsed;
                btnDelete.Visibility = Visibility.Collapsed;
                FilterPanel.Visibility = Visibility.Visible;
            }
            else
            {
                btnAdd.Visibility = Visibility.Collapsed;
                btnEdit.Visibility = Visibility.Collapsed;
                btnDelete.Visibility = Visibility.Collapsed;
                FilterPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadFilters()
        {
            categories = db.Category.ToList();
            categories.Insert(0, new Category { ID_Category = 0, Category_Name = "Все категории" });
            cbCategory.ItemsSource = categories;
            cbCategory.SelectedValuePath = "ID_Category";
            cbCategory.DisplayMemberPath = "Category_Name";
            cbCategory.SelectedValue = 0;

            manufacturers = db.Proizvoditel.ToList();
            manufacturers.Insert(0, new Proizvoditel { ID_Proizvoditel = 0, Proizvoditel_Name = "Все производители" });
            cbManufacturer.ItemsSource = manufacturers;
            cbManufacturer.SelectedValuePath = "ID_Proizvoditel";
            cbManufacturer.DisplayMemberPath = "Proizvoditel_Name";
            cbManufacturer.SelectedValue = 0;

            if (cbSort.Items.Count > 0)
            {
                cbSort.SelectedIndex = 0;
            }
        }

        private void LoadData()
        {
            var tovars = db.Tovar.ToList();
            allTovarList = new List<TovarDisplay>();

            foreach (var t in tovars)
            {
                var category = categories.FirstOrDefault(c => c.ID_Category == t.ID_Category);
                var manufacturer = manufacturers.FirstOrDefault(m => m.ID_Proizvoditel == t.ID_Proizvoditel);

                allTovarList.Add(new TovarDisplay
                {
                    ID_Tovar = t.ID_Tovar,
                    Artikul = t.Artikul,
                    Tovar_name = t.Tovar_name,
                    Ed_izmereniya = t.Ed_izmerenya,
                    Price = (decimal)(t.Price ?? 0),
                    Skidka = (decimal)(t.Skidka ?? 0),
                    Kolichestvo_na_sklade = t.Kolichestvo_na_sklade ?? 0,
                    Opisanie_tovara = t.Opisanie_tovara,
                    Photo = t.Photo,
                    ID_Category = t.ID_Category ?? 0,
                    ID_Proizvoditel = t.ID_Proizvoditel ?? 0,
                    CategoryName = category?.Category_Name ?? "",
                    ManufacturerName = manufacturer?.Proizvoditel_Name ?? "",
                    BackgroundColor = (t.Skidka > 15) ?
                        (SolidColorBrush)Application.Current.Resources["DiscountBackground"] :
                        (SolidColorBrush)Application.Current.Resources["MainBackground"]
                });
            }

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (allTovarList == null || allTovarList.Count == 0)
            {
                TovarList.ItemsSource = null;
                return;
            }

            var filtered = allTovarList.AsEnumerable();

            if (App.CurrentUserRole == 1 || App.CurrentUserRole == 2)
            {
                string searchText = txtSearch.Text?.Trim();
                if (!string.IsNullOrEmpty(searchText) && searchText != "Поиск по названию или артикулу...")
                {
                    filtered = filtered.Where(t => (t.Tovar_name != null && t.Tovar_name.ToLower().Contains(searchText.ToLower())) ||
                                                   (t.Artikul != null && t.Artikul.ToLower().Contains(searchText.ToLower())));
                }

                if (cbCategory.SelectedValue != null)
                {
                    int selectedCategory = (int)cbCategory.SelectedValue;
                    if (selectedCategory > 0)
                    {
                        filtered = filtered.Where(t => t.ID_Category == selectedCategory);
                    }
                }

                if (cbManufacturer.SelectedValue != null)
                {
                    int selectedManufacturer = (int)cbManufacturer.SelectedValue;
                    if (selectedManufacturer > 0)
                    {
                        filtered = filtered.Where(t => t.ID_Proizvoditel == selectedManufacturer);
                    }
                }

                if (cbSort.SelectedItem != null)
                {
                    string sortType = ((ComboBoxItem)cbSort.SelectedItem)?.Tag?.ToString() ?? "default";
                    switch (sortType)
                    {
                        case "name_asc":
                            filtered = filtered.OrderBy(t => t.Tovar_name);
                            break;
                        case "name_desc":
                            filtered = filtered.OrderByDescending(t => t.Tovar_name);
                            break;
                        case "price_asc":
                            filtered = filtered.OrderBy(t => t.PriceWithDiscountValue);
                            break;
                        case "price_desc":
                            filtered = filtered.OrderByDescending(t => t.PriceWithDiscountValue);
                            break;
                        default:
                            filtered = filtered.OrderBy(t => t.ID_Tovar);
                            break;
                    }
                }
                else
                {
                    filtered = filtered.OrderBy(t => t.ID_Tovar);
                }
            }
            else
            {
                filtered = filtered.OrderBy(t => t.ID_Tovar);
            }

            TovarList.ItemsSource = filtered.ToList();
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void cbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void cbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void btnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            cbCategory.SelectedValue = 0;
            cbManufacturer.SelectedValue = 0;
            if (cbSort.Items.Count > 0)
            {
                cbSort.SelectedIndex = 0;
            }
            ApplyFilters();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            TovarWindow window = new TovarWindow();
            window.ShowDialog();
            LoadData();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selected = TovarList.SelectedItem as TovarDisplay;
            if (selected != null)
            {
                TovarWindow window = new TovarWindow(selected.ID_Tovar);
                window.ShowDialog();
                LoadData();
            }
            else
            {
                MessageBox.Show("Выберите товар для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = TovarList.SelectedItem as TovarDisplay;
            if (selected != null)
            {
                if (MessageBox.Show($"Удалить товар {selected.Tovar_name}?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    var tovar = db.Tovar.Find(selected.ID_Tovar);
                    if (tovar != null)
                    {
                        db.Tovar.Remove(tovar);
                        db.SaveChanges();
                        LoadData();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }

    public class TovarDisplay
    {
        public int ID_Tovar { get; set; }
        public string Artikul { get; set; }
        public string Tovar_name { get; set; }
        public string Ed_izmereniya { get; set; }
        public decimal Price { get; set; }
        public decimal Skidka { get; set; }
        public int Kolichestvo_na_sklade { get; set; }
        public string Opisanie_tovara { get; set; }
        public string Photo { get; set; }
        public int ID_Category { get; set; }
        public int ID_Proizvoditel { get; set; }
        public string CategoryName { get; set; }
        public string ManufacturerName { get; set; }
        public SolidColorBrush BackgroundColor { get; set; }

        public decimal PriceWithDiscountValue
        {
            get
            {
                if (Skidka > 0)
                {
                    return Price - (Price * Skidka / 100);
                }
                return Price;
            }
        }

        public string PriceWithDiscount
        {
            get
            {
                if (Skidka > 0)
                {
                    decimal finalPrice = Price - (Price * Skidka / 100);
                    return $"{finalPrice:F2} руб.";
                }
                return $"{Price:F2} руб.";
            }
        }

        public string PriceOld
        {
            get
            {
                if (Skidka > 0)
                {
                    return $"{Price:F2} руб.";
                }
                return "";
            }
        }

        public Visibility ShowOldPrice
        {
            get
            {
                return Skidka > 0 ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        public string ImagePath
        {
            get
            {
                if (!string.IsNullOrEmpty(Photo))
                {
                    return $"pack://application:,,,/Resources/{Photo}";
                }
                return "pack://application:,,,/Resources/no_image.jpg";
            }
        }
    }
}