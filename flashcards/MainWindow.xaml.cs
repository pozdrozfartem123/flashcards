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

namespace flashcards
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int randomIndex;
        int choice = 1;
        int rand;
        public bool EnPl = true;
        public string[] wordsEn = new string[]
        {
           "apple", "banana", "cherry", "date", "data",
        };
        public string[] wordsPl = new string[]
        {
           "jabłko", "Banan", "Wiśnia", "data", "dane",
        };
        public string[] animalsEn = new string[]
       {
           "pink fairy armadillo", "star-nosed mole", "Bigfin squid", "chicken turtle", "irrawaddy dolphin", "Aye-aye",
       };
        public string[] animalsPl = new string[]
      {
           "Puklerzniczek karłowaty", "Gwiazdonos amerykański", "Magnapinna", "żółw kurczak", "Oreczka krótkogłowa", "Palczak madagaskarski",
      };
        public string[] planetsEn = new string[]
       {
           "WASP-76 b", "Planet 4546B", "Tatooine", "Krypton", "Dune",
       };
        public string[] planetsPl = new string[]
      {
           "WASP-76 b", "Planeta 4546B", "Tatooine", "Krypton", "Diuna",
      };
        public MainWindow()
        {
            InitializeComponent();
            rand = new Random().Next(wordsEn.Length);
            randomIndex = rand;
            nextword();

        }
        public void nextword() {
            do {  rand = new Random().Next(wordsEn.Length); }
            while (rand == randomIndex);
            randomIndex = rand;
            
            switch (choice)
            {
                case 1:
                    if (EnPl)
                        flash.Content = wordsEn[randomIndex];
                    else
                        flash.Content = wordsPl[randomIndex];
                    break;
                case 2:
                    if (EnPl)
                        flash.Content = animalsEn[randomIndex];
                    else
                        flash.Content = animalsPl[randomIndex];
                    break;
                case 3:
                    if (EnPl)
                        flash.Content = planetsEn[randomIndex];
                    else
                        flash.Content = planetsPl[randomIndex];
                    break;
            }

            
        }

        private void flash_Click(object sender, RoutedEventArgs e)
        {
            EnPl = !EnPl;
            switch (choice)
            {
                case 1:
                    if (EnPl)
                        flash.Content = wordsEn[randomIndex];
                    else
                        flash.Content = wordsPl[randomIndex];
                    break;
                case 2:
                    if (EnPl)
                        flash.Content = animalsEn[randomIndex];
                    else
                        flash.Content = animalsPl[randomIndex];
                    break;
                case 3:
                    if (EnPl)
                        flash.Content = planetsEn[randomIndex];
                    else
                        flash.Content = planetsPl[randomIndex];
                    break;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            nextword();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            choice = 1;
            nextword();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            choice = 2;
            nextword();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            choice = 3;
            nextword();
        }
    }
}
