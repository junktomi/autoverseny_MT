using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.Generic;
using System.Windows.Threading;

namespace autoverseny_MT
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer = new DispatcherTimer();
        private Dictionary<string, double> sebessegek = new Dictionary<string, double>();
        private List<(string auto, double ido)> eredmenyek = new List<(string, double)>();
        private DateTime kezdoIdo;
        private double celvonalX = 669;


        public MainWindow()
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromMilliseconds(30);
            timer.Tick += Timer_Tick;
        }


        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            Random rnd = new Random();

            double s1, s2, s3;
            do
            {
                s1 = rnd.Next(3, 8);
                s2 = rnd.Next(3, 8);
                s3 = rnd.Next(3, 8);
            }
            while (s1 == s2 || s1 == s3 || s2 == s3);

            sebessegek["PirosAuto"] = s1;
            sebessegek["KekAuto"] = s2;
            sebessegek["ZoldAuto"] = s3;

            
            Canvas.SetLeft(PirosAuto, 0);
            Canvas.SetLeft(KekAuto, 0);
            Canvas.SetLeft(ZoldAuto, 0);

            eredmenyek.Clear();
            ResultText.Text = "";

            kezdoIdo = DateTime.Now;
            timer.Start();
        }


        private void Timer_Tick(object sender, EventArgs e)
        {
            MoveCar(PirosAuto);
            MoveCar(KekAuto);
            MoveCar(ZoldAuto);


            if (eredmenyek.Count == 3)
            {
                timer.Stop();
                ShowResults();
            }
        }


        private void MoveCar(System.Windows.FrameworkElement auto)
        {
            if (auto == null) return;

            string name = auto.Name ?? "(ismeretlen autó)";

            double currentX = Canvas.GetLeft(auto);
            if (double.IsNaN(currentX)) currentX = 0;

            if (!sebessegek.ContainsKey(name))
            {
                return;
            }

            double newX = currentX + sebessegek[name];
            Canvas.SetLeft(auto, newX);

            double width = double.IsNaN(auto.Width) || auto.Width == 0 ? auto.ActualWidth : auto.Width;

            if (newX + width >= celvonalX && !eredmenyek.Exists(r => r.auto == name))
            {
                var time = (DateTime.Now - kezdoIdo).TotalSeconds;
                eredmenyek.Add((name, time));
            }
        }



        private void ShowResults()
        {
            eredmenyek.Sort((a, b) => a.ido.CompareTo(b.ido));
            string text = "Helyezések:\n";
            for (int i = 0; i < eredmenyek.Count; i++)
            {
                text += $"{i + 1}. hely: {(eredmenyek[i].auto == "PirosAuto" ? "Piros Autó" : eredmenyek[i].auto == "ZoldAuto" ? "Zöld Autó" : "Kék Autó")} ({eredmenyek[i].ido:F2} mp)\n";
            }
            ResultText.Text = text;
        }
    }
}