using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Threading;
using System.Threading.Tasks;
using V4mvc.DataAccess;
using V4mvc.Entities;

using DependencyAttribute = Unity.DependencyAttribute;

namespace V4mvc.ConcurrencyTest
{
    public class Program
    {
        [Dependency]
        public static IDAColab_Usuario colab { get; set; }
        static void Main(string[] args)
        {
            UnityMvcActivator.Start();
            TestParalel();
        }

        public static void TestParalel() {

            var users = colab.GetAll();
            string ans = string.Empty;
            int a = 0;
            Parallel.ForEach<Colab_Usuario>(users, delegate (Colab_Usuario item)
            {
                var set = colab.ValidarLogin(item.IdEmpresa,item.Rut);
                Console.WriteLine(item.NOMBRES , Thread.CurrentThread.ManagedThreadId);
                if (item.APELLIDOS != set.APELLIDOS)
                {
                    ans = ans + item.APELLIDOS + " " + item.NOMBRES + "\n";
                }
                else {
                    Console.WriteLine("error : " + ans);
                }
                a++;
                
            });
        }
    }
}
