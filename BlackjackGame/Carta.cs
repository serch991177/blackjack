public class Carta
{
    public string Valor { get; set; } // A, 2, 3... K
    public string Palo { get; set; }  // ♥ ♦ ♣ ♠

    public int ObtenerValorNumerico()
    {
        if (Valor == "J" || Valor == "Q" || Valor == "K")
            return 10;

        if (Valor == "A")
            return 11; // luego lo mejoramos

        return int.Parse(Valor);
    }
}
//explicacion del codigo
/**
 Valor: número o letra de la carta
 Palo: tipo de carta
 ObtenerValorNumerico(): convierte la carta en puntos
 */
