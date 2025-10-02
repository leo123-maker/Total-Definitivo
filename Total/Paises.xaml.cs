namespace Total;
using Total.Models;
public partial class Paises : ContentPage
{
    Random ram = new Random();
    int actual = 0;
    int puntos = 0;
    int indice;
    int incorrecto = 0;
    int correcto1;

    Button[] botones;
    public Paises()
	{
		InitializeComponent();
        botones = new Button[] { primero, segundo, tercero, cuarto };
        muestra();
    }
    private void muestra()
    {
        
        indice = ram.Next(Listas.lpaises.Length);

        
        string capital = Listas.lcapitales[indice];
        string Correcto2 = Listas.lpaises[indice];

       
        Pregunta.Text = $"¿A qué país pertenece la capital {capital}?";

        
        List<string> opciones = new List<string> { Correcto2 };

        
        while (opciones.Count < 4)
        {
            string candidato = Listas.lpaises[ram.Next(Listas.lpaises.Length)];
            if (!opciones.Contains(candidato))
                opciones.Add(candidato);
        }

        
        opciones = opciones.OrderBy(x => ram.Next()).ToList();

        for (int i = 0; i < botones.Length; i++)
        {
            botones[i].Text = opciones[i];
        }
        correcto1 = opciones.IndexOf(Correcto2);
    }

    private async void respuesta(object sender, EventArgs e)
    {
        Button boton = (Button)sender;
         

        if (boton.Text == Listas.lpaises[indice])
        {
            puntos++;
            await DisplayAlert("Correcto", "Puntos: " + puntos, "Ok");
        }
        else
        {
            incorrecto++;
            await DisplayAlert("Incorrecto", "La respuesta correcta era: " + Listas.lpaises[indice], "Ok");
        }
    }
    private void siguiente1(object sender, EventArgs a)
    {
        actual++;
        if (actual < 10)
        {
            muestra();
        }
        else
        {
            DisplayAlert("Fin del Juego", "Aciertos: " + puntos + " Fallos: " + incorrecto, "Ok");
            actual = 0;
            puntos = 0;
            incorrecto = 0;
            muestra();
        }
    }
}