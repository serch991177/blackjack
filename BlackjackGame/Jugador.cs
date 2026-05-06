using System.Collections.Generic;

public class Jugador
{
    public List<Carta> Mano { get; set; } = new List<Carta>();

    public void RecibirCarta(Carta carta)
    {
        Mano.Add(carta);
    }

    public int CalcularPuntos()
    {
        int total = 0;

        foreach (var carta in Mano)
        {
            total += carta.ObtenerValorNumerico();
        }

        return total;
    }

    public void MostrarMano()
    {
        foreach (var carta in Mano)
        {
            Console.WriteLine($"{carta.Valor} de {carta.Palo}");
        }
    }
}

/**
explicacion del codigo
Guarda cartas del jugador
Calcula puntos
Muestra cartas 
 */