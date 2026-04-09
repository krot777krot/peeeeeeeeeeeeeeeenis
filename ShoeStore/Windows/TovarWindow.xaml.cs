using System;
using System.Linq;
using System.Windows;
using ShoeStore.Models;

namespace ShoeStore.Windows
{
    public partial class TovarWindow : Window
    {
        private ShoeStoreEntities1 db;
        private int? editId;

        public TovarWindow()
        {
            InitializeComponent();
            db = new ShoeStoreEntities1();
            editId = null;
        }

        public TovarWindow(int id)
        {
            InitializeComponent();
            db = new ShoeStoreEntities1();
            editId = id;

            var tovar = db.Tovar.Find(id);
            if (tovar != null)
            {
                txtID_Tovar.Text = tovar.ID_Tovar.ToString();
                txtArtikul.Text = tovar.Artikul;
                txtTovarName.Text = tovar.Tovar_name;
                txtPrice.Text = tovar.Price.ToString();
                txtSkidka.Text = tovar.Skidka.ToString();
                txtKolichestvo.Text = tovar.Kolichestvo_na_sklade.ToString();
                txtOpisanie.Text = tovar.Opisanie_tovara;
                txtID_Tovar.IsEnabled = false;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtArtikul.Text) ||
                    string.IsNullOrWhiteSpace(txtTovarName.Text))
                {
                    MessageBox.Show("Заполните артикул и наименование", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtID_Tovar.Text) && !editId.HasValue)
                {
                    MessageBox.Show("Введите ID товара", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Tovar tovar;
                if (editId.HasValue)
                {
                    tovar = db.Tovar.Find(editId.Value);
                }
                else
                {
                    int newId = int.Parse(txtID_Tovar.Text);
                    var existing = db.Tovar.Find(newId);
                    if (existing != null)
                    {
                        MessageBox.Show("Товар с таким ID уже существует", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    tovar = new Tovar();
                    tovar.ID_Tovar = newId;
                    db.Tovar.Add(tovar);
                }

                tovar.Artikul = txtArtikul.Text;
                tovar.Tovar_name = txtTovarName.Text;
                tovar.Ed_izmerenya = "шт.";
                tovar.Price = (double?)(decimal.TryParse(txtPrice.Text, out decimal price) ? price : 0);
                tovar.Skidka = (double?)(decimal.TryParse(txtSkidka.Text, out decimal skidka) ? skidka : 0);
                tovar.Kolichestvo_na_sklade = int.TryParse(txtKolichestvo.Text, out int kol) ? kol : 0;
                tovar.Opisanie_tovara = txtOpisanie.Text;
                tovar.ID_Postavchik = 1;
                tovar.ID_Proizvoditel = 1;
                tovar.ID_Category = 1;

                db.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}