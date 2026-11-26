namespace Starflare.State
{
    /// <summary>What the sky is doing: the icon by the clock, and the rain and snow plates.</summary>
    public enum Sky { Clear, PartlyCloudy, Cloudy, Rain, Storm, Snow }

    /// <summary>
    /// The weather at one moment, as the top bar shows it: the sky and the temperature in
    /// degrees Fahrenheit. The two always agree (<see cref="Forecast"/>): snow only at
    /// <see cref="Forecast.SnowAtOrBelow"/> or colder, rain only above it.
    /// </summary>
    public readonly struct Weather
    {
        public readonly Sky Sky;
        public readonly int Temperature;

        public Weather(Sky sky, int temperature)
        {
            Sky = sky;
            Temperature = temperature;
        }

        /// <summary>Rain or a thunderstorm: the views' rain plates.</summary>
        public bool Raining => Sky == Sky.Rain || Sky == Sky.Storm;

        public string TemperatureLabel => $"{Temperature}°";

        public override string ToString() => $"{Sky}, {TemperatureLabel}";
    }
}
