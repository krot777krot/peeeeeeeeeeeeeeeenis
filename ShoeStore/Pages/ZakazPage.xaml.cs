using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ShoeStore.Models;
using ShoeStore.Windows;

namespace ShoeStore.Pages
{
    public partial class ZakazPage : Page
    {
        private ShoeStoreEntities1 db;

        public ZakazPage()
        {
            InitializeComponent();
            db = new ShoeStoreEntities1();
            LoadData();

            if (App.CurrentUserRole == 1)
            {
                btnEdit.Visibility = Visibility.Visible;
            }
        }

        private void LoadData()
        {
            var zakazList = new List<ZakazDisplay>();
            var zakazy = db.Zakaz.ToList();

            foreach (var z in zakazy)
            {
                var user = db.User.FirstOrDefault(u => u.ID_User == z.ID_User);
                var pvz = db.Pvz.FirstOrDefault(p => p.ID_Pvz == z.ID_Pvz);
                var status = db.Status.FirstOrDefault(s => s.ID_Status == z.ID_Status);

                var sostav = db.Sostav_zakaza.Where(s => s.ID_Zakaz == z.ID_Zakaz).ToList();
                decimal total = 0;

                foreach (var s in sostav)
                {
                    var tovar = db.Tovar.FirstOrDefault(t => t.ID_Tovar == s.ID_Tovar);
                    if (tovar != null)
                    {
                        decimal price = (decimal)(tovar.Price ?? 0);
                        decimal skidka = (decimal)(tovar.Skidka ?? 0);
                        decimal finalPrice = price - (price * skidka / 100);
                        int kolvo = s.Kol_vo == null ? 0 : (int)s.Kol_vo;
                        total += finalPrice * kolvo;
                    }
                }

                zakazList.Add(new ZakazDisplay
                {
                    ID_Zakaz = z.ID_Zakaz,
                    Zakaz_date = z.Zakaz_date,
                    Dostavka_date = z.Dostavka_date,
                    PvzAddress = pvz != null ? $"{pvz.Gorod}, {pvz.Ulitsa}, {pvz.Dom}" : "",
                    ClientName = user != null ? $"{user.Last_Name} {user.First_name}" : "",
                    Code = z.Code,
                    StatusName = status != null ? status.Status_Name : "",
                    TotalSum = total
                });
            }

            dgZakaz.ItemsSource = zakazList;
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgZakaz.SelectedItem as ZakazDisplay;
            if (selected != null)
            {
                ZakazWindow window = new ZakazWindow(selected.ID_Zakaz);
                window.ShowDialog();
                LoadData();
            }
            else
            {
                MessageBox.Show("Выберите заказ для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }

    public class ZakazDisplay
    {
        public int ID_Zakaz { get; set; }
        public System.DateTime? Zakaz_date { get; set; }
        public System.DateTime? Dostavka_date { get; set; }
        public string PvzAddress { get; set; }
        public string ClientName { get; set; }
        public string Code { get; set; }
        public string StatusName { get; set; }
        public decimal TotalSum { get; set; }
    }
}