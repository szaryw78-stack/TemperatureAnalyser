using System;

namespace TemperatureAnalyser.DataCollector
{
    public class GasCounterExchange
    {
        public int Id { get; set; }
        /// <summary>
        /// Dzień wymiany licznika. Odczyty z tego dnia i późniejsze dotyczą nowego licznika.
        /// </summary>
        public DateTime ExchangeDate { get; set; }
        /// <summary>
        /// Ostatnie (końcowe) wskazanie zdemontowanego licznika.
        /// </summary>
        public double OldCounterValue { get; set; }
        /// <summary>
        /// Początkowe wskazanie nowo zamontowanego licznika.
        /// </summary>
        public double NewCounterValue { get; set; }
        public string Note { get; set; }
        public DateTime CreatedDatetime { get; set; }
    }
}
