using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using rakhmatullin_auto.Models;

namespace rakhmatullin_auto
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static rakhmatullin_autoEntities DB = new rakhmatullin_autoEntities();
    }
}
