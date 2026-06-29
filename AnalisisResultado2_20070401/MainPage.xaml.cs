namespace AnalisisResultado2_20070401
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }
        private async void OnQuijoteClicked(object sender, EventArgs e)
        {
            string texto = "La historia narra las aventuras de un hidalgo pobre de la Mancha que, de tanto leer novelas de caballerías, pierde la cordura y decide convertirse en caballero andante bajo el nombre de Don Quijote.";
            await Navigation.PushAsync(new DetallePage("Don Quijote de la Mancha", "Miguel de Cervantes", texto));
        }

        private async void OnSoledadClicked(object sender, EventArgs e)
        {
            string texto = "Crónica de la familia Buendía a lo largo de siete generaciones en el pueblo ficticio de Macondo, combinando elementos cotidianos con hechos fantásticos y realismo mágico.";
            await Navigation.PushAsync(new DetallePage("Cien años de soledad", "Gabriel García Márquez", texto));
        }

    }
}
