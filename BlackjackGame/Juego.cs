using System;

public class Juego
{
    private Mazo mazo;
    private Jugador jugador;
    private Jugador crupier;

    public Juego()
    {
        mazo = new Mazo();
        jugador = new Jugador();
        crupier = new Jugador();
    }

    public void Iniciar()
    {
        // Repartir cartas iniciales
        jugador.RecibirCarta(mazo.SacarCarta());
        jugador.RecibirCarta(mazo.SacarCarta());

        crupier.RecibirCarta(mazo.SacarCarta());
        crupier.RecibirCarta(mazo.SacarCarta());

        Console.WriteLine("Tus cartas:");
        jugador.MostrarMano();
        Console.WriteLine("Puntos: " + jugador.CalcularPuntos());

        TurnoJugador();
        TurnoCrupier();
        MostrarResultado();
    }

    private void TurnoJugador()
    {
        while (jugador.CalcularPuntos() < 21)
        {
            Console.WriteLine("¿Otra carta? (s/n)");
            string op = Console.ReadLine();

            if (op.ToLower() != "s") break;

            jugador.RecibirCarta(mazo.SacarCarta());
            jugador.MostrarMano();
            Console.WriteLine("Puntos: " + jugador.CalcularPuntos());
        }
    }

    private void TurnoCrupier()
    {
        while (crupier.CalcularPuntos() < 17)
        {
            crupier.RecibirCarta(mazo.SacarCarta());
        }
    }

    private void MostrarResultado()
    {
        Console.WriteLine("\nCrupier:");
        crupier.MostrarMano();
        Console.WriteLine("Puntos: " + crupier.CalcularPuntos());

        int j = jugador.CalcularPuntos();
        int c = crupier.CalcularPuntos();

        if (j > 21)
            Console.WriteLine("Te pasaste 😢");
        else if (c > 21 || j > c)
            Console.WriteLine("Ganaste 🎉");
        else if (j == c)
            Console.WriteLine("Empate 🤝");
        else
            Console.WriteLine("Perdiste 😭");
    }
}