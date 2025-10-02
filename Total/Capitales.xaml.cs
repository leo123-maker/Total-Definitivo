using Total.Models;

namespace Total;

public partial class Capitales : ContentPage
{
    Random ram = new Random();
    int actual = 0;
    int puntos = 0;
    int indice;
    int incorrecto = 0;
    int correcto1;

    Button[] botones;
    public Capitales()
	{
		InitializeComponent();
        botones = new Button[] { primero, segundo, tercero, cuarto };
        muestra();
	}
    private void muestra()
    {
        indice = ram.Next(Listas.lpaises.Length);
        String pais = Listas.lpaises[indice];
        String correcto2 = Listas.lcapitales[indice];

        Pregunta.Text = $"¿Cuál es la capital de {pais}?";

        List<String> opciones = new List<String> { correcto2 };

        while (opciones.Count < 4)
        {
            String candi = Listas.lcapitales[ram.Next(Listas.lcapitales.Length)];
            if (!opciones.Contains(candi))
                opciones.Add(candi);
        }
        opciones = opciones.OrderBy(x => ram.Next()).ToList();

        for (int i = 0; i < botones.Length; i++)
        {
            botones[i].Text = opciones[i];
        }
        correcto1 = opciones.IndexOf(correcto2);
    }
    private void respuesta(object sender, EventArgs e)
    {
        Button boton = (Button)sender;


        if (boton.Text == Listas.lcapitales[indice])
        {
            puntos++;
            DisplayAlert("Correcto", "Puntos: "+puntos, "Ok");
        }
        else
        {
            incorrecto++;
            DisplayAlert("Incorrecto", "La correcta era : " + Listas.lcapitales[indice], "Ok");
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