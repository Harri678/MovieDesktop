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

namespace MovieDesktop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private int selectedMovieID;
        public MainWindow()
        {
            InitializeComponent();

            try
            {
                dgMovies.ItemsSource = Database.GetMovies();
            }catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Adatbazis hiba", MessageBoxButton.OK, MessageBoxImage.Error);

                Application.Current.Shutdown();
            }
        }

        private void dgMovies_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(dgMovies.SelectedItem is Movie film)
            {
                selectedMovieID = film.Id;

                tbTitle.Text = film.Title;
                tbGenre.Text = film.Genre;
                tbYear.Text = film.Year.ToString();
                tbRating.Text = film.Rating.ToString();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (dgMovies.SelectedItem is Movie film){
                if (string.IsNullOrWhiteSpace(tbTitle.Text) || string.IsNullOrWhiteSpace(tbGenre.Text) || string.IsNullOrWhiteSpace(tbYear.Text)||string.IsNullOrWhiteSpace(tbRating.Text))
                {
                      MessageBox.Show("Minden mezo kitoltese kotelezo", "Figyelmeztetes", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                else if (!int.TryParse(tbYear.Text, out int year))
                {
                    MessageBox.Show("A megjelens eve csak szam lehet", "Fogyelmezetets", MessageBoxButton.OK, MessageBoxImage.Warning );
                    return;
                }
                else if (!double.TryParse(tbRating.Text, out double rating))
                {
                    MessageBox.Show("A rating csak szam lehet", "Fogyelmezetets", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                else
                {
                    try
                    {
                        Database.UpdateMovie(selectedMovieID, tbTitle.Text, tbGenre.Text, year, rating);
                        dgMovies.ItemsSource = Database.GetMovies();
                        MessageBox.Show("Adatok sikeresen mentve", "Siker", MessageBoxButton.OK, MessageBoxImage.Information );
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    tbTitle.Clear();
                    tbGenre.Clear();
                    tbRating.Clear();
                    tbYear.Clear();
                }
            }
            else
            {
                MessageBox.Show("Nem movie", "Figyelmezetets", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;}
        }
    }
}