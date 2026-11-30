using UnityEngine;

namespace F1Sim.Season
{
    public readonly struct TeamInfo
    {
        public readonly string Name;
        public readonly string DriverOne;
        public readonly string DriverTwo;
        public readonly Color Color;

        public TeamInfo(string name, string driverOne, string driverTwo, Color color)
        {
            Name = name;
            DriverOne = driverOne;
            DriverTwo = driverTwo;
            Color = color;
        }
    }

    public static class SeasonData
    {
        public const int Year = 2026;
        public const int RoundCount = 24;

        public static readonly TeamInfo[] Teams =
        {
            new TeamInfo("Aurora Racing", "L. Nova", "M. Vega", new Color(0.15f, 0.45f, 0.95f)),
            new TeamInfo("Terra Motorsport", "A. Cruz", "R. Díaz", new Color(0.9f, 0.2f, 0.2f)),
            new TeamInfo("Veloce GP", "S. Marín", "N. Ortega", new Color(0.95f, 0.75f, 0.15f)),
            new TeamInfo("Nébula F1", "K. Sol", "I. Ríos", new Color(0.2f, 0.75f, 0.65f)),
            new TeamInfo("Pódium Cars", "J. Vidal", "E. Lago", new Color(0.95f, 0.45f, 0.1f)),
            new TeamInfo("Escudo GP", "D. Fuentes", "P. Silva", new Color(0.55f, 0.3f, 0.9f)),
            new TeamInfo("Alas Rojas", "T. Rojas", "C. Mena", new Color(0.75f, 0.1f, 0.25f)),
            new TeamInfo("Boreal Racing", "O. Berg", "H. Lund", new Color(0.35f, 0.85f, 0.95f)),
            new TeamInfo("Delta Sport", "F. Arce", "G. Pardo", new Color(0.5f, 0.55f, 0.6f)),
            new TeamInfo("Cielo GP", "V. Costa", "B. León", new Color(0.2f, 0.6f, 0.3f)),
            new TeamInfo("Fénix Auto", "Z. Ibarra", "Q. Torres", new Color(0.95f, 0.9f, 0.85f))
        };

        public static readonly string[] Rounds =
        {
            "Gran Premio de Aurora",
            "Gran Premio del Puerto Solar",
            "Gran Premio de la Costa Blanca",
            "Gran Premio del Valle Verde",
            "Gran Premio de la Ciudad Espejo",
            "Gran Premio de las Dunas",
            "Gran Premio del Lago Cristal",
            "Gran Premio de la Sierra Alta",
            "Gran Premio de Isla Norte",
            "Gran Premio de la Bahía Roja",
            "Gran Premio del Bosque Azul",
            "Gran Premio de Campo Dorado",
            "Gran Premio de la Meseta",
            "Gran Premio del Cabo Sur",
            "Gran Premio de la Ciudad Luz",
            "Gran Premio del Río Grande",
            "Gran Premio de Piedra Negra",
            "Gran Premio de la Playa Larga",
            "Gran Premio del Monte Claro",
            "Gran Premio de la Llanura",
            "Gran Premio de la Torre Alta",
            "Gran Premio de la Fuente Fría",
            "Gran Premio del Cielo Gris",
            "Gran Premio Final de Campeones"
        };
    }
}
