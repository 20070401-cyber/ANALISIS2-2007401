namespace AnalisisResultado2_20070401;

public partial class DetallePage : ContentPage
{
	public DetallePage(string titulo, string autor, string resumen)
    {
		InitializeComponent();
        Title = "Detalle del Libro";
        lblTitulo.Text = titulo;
        lblAutor.Text = "Autor: " + autor;
        lblResumen.Text = resumen;
    }
    private async void OnRegresarClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}