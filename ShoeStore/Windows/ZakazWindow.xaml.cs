using System;
using System.Linq;
using System.Windows;
using ShoeStore.Models;

namespace ShoeStore.Windows
{
    public partial class ZakazWindow : Window
    {
        private ShoeStoreEntities1 db;
        private int? editId;

        public ZakazWindow()
        {
            InitializeComponent();
            db = new ShoeStoreEntities1();
            editId = null;
            LoadStatuses();
        }

        public ZakazWindow(int id)
        {
            InitializeComponent();
            db = new ShoeStoreEntities1();
            editId = id;
            LoadStatuses();

            var zakaz = db.Zakaz.Find(id);
            if (zakaz != null)
            {
                txtID_Zakaz.Text = zakaz.ID_Zakaz.ToString();
                txtID_User.Text = zakaz.ID_User.ToString();
                txtID_Pvz.Text = zakaz.ID_Pvz.ToString();
                txtCode.Text = zakaz.Code;
                dpZakazDate.SelectedDate = zakaz.Zakaz_date;
                dpDostavkaDate.SelectedDate = zakaz.Dostavka_date;
                cbStatus.SelectedValue = zakaz.ID_Status;
                txtID_Zakaz.IsEnabled = false;
            }
        }

        private void LoadStatuses()
        {
            cbStatus.ItemsSource = db.Status.ToList();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtID_Zakaz.Text) && !editId.HasValue)
                {
                    MessageBox.Show("Введите ID заказа", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtID_User.Text))
                {
                    MessageBox.Show("Введите ID пользователя", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtID_Pvz.Text))
                {
                    MessageBox.Show("Введите ID пункта выдачи", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Zakaz zakaz;
                if (editId.HasValue)
                {
                    zakaz = db.Zakaz.Find(editId.Value);
                }
                else
                {
                    int newId = int.Parse(txtID_Zakaz.Text);
                    var existing = db.Zakaz.Find(newId);
                    if (existing != null)
                    {
                        MessageBox.Show("Заказ с таким ID уже существует", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    zakaz = new Zakaz();
                    zakaz.ID_Zakaz = newId;
                    db.Zakaz.Add(zakaz);
                }

                zakaz.ID_User = int.Parse(txtID_User.Text);
                zakaz.ID_Pvz = int.Parse(txtID_Pvz.Text);
                zakaz.Code = txtCode.Text;
                zakaz.Zakaz_date = dpZakazDate.SelectedDate;
                zakaz.Dostavka_date = dpDostavkaDate.SelectedDate;
                zakaz.ID_Status = (int)cbStatus.SelectedValue;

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