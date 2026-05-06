using System;
using System.Collections.Generic;

public class Mazo
{
    private List<Carta> cartas;
    private Random random = new Random();

    public Mazo()
    {
        cartas = new List<Carta>();
        string[] palos = { "♥", "♦", "♣", "♠" };
        string[] valores = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };

        foreach (var palo in palos)
        {
            foreach (var valor in valores)
            {
                cartas.Add(new Carta { Valor = valor, Palo = palo });
            }
        }
    }

    public Carta SacarCarta()
    {
        int index = random.Next(cartas.Count);
        Carta carta = cartas[index];
        cartas.RemoveAt(index);
        return carta;
    }
}
/**
 explicacion del codigo
 Crea las 52 cartas reales
 SacarCarta() devuelve una carta aleatoria y la elimina del mazo
 */