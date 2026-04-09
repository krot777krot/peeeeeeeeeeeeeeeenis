using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace ShoeStore
{
    public partial class App : Application
    {
        public static int CurrentUserID { get; set; }
        public static int CurrentUserRole { get; set; }
        public static string CurrentUserName { get; set; }
        public static string CurrentUserRoleName { get; set; }
        public static bool IsAuthenticated { get; set; } = false;
    }
}