using System;
using System.Collections.Generic;
using System.Linq;

namespace TemperatureAnalyser
{
    /// <summary>
    /// Wyliczenia zużycia gazu uwzględniające wymiany licznika.
    /// Wskazanie licznika jest sprowadzane do "ciągłego" wskazania (jakby licznik nigdy nie był wymieniany)
    /// przez dodanie przesunięcia równego sumie (wskazanie końcowe starego - wskazanie początkowe nowego)
    /// dla wszystkich wymian, które nastąpiły przed danym dniem (odczyt z dnia wymiany dotyczy jeszcze starego licznika).
    /// </summary>
    public static class GasCounterExchangeCalculator
    {
        public static double GetOffset(DateTime date, IEnumerable<DataCollector.GasCounterExchange> exchanges)
        {
            if (exchanges == null)
            {
                return 0;
            }

            return exchanges
                .Where(e => e.ExchangeDate.Date < date.Date)
                .Sum(e => e.OldCounterValue - e.NewCounterValue);
        }

        public static double ToContinuousValue(double counterValue, DateTime date, IEnumerable<DataCollector.GasCounterExchange> exchanges)
        {
            return counterValue + GetOffset(date, exchanges);
        }

        public static double FromContinuousValue(double continuousValue, DateTime date, IEnumerable<DataCollector.GasCounterExchange> exchanges)
        {
            return continuousValue - GetOffset(date, exchanges);
        }

        /// <summary>
        /// Czy pomiędzy odczytem z dnia previousDate a odczytem z dnia nextDate zarejestrowano wymianę licznika.
        /// </summary>
        public static bool HasExchangeBetween(DateTime previousDate, DateTime nextDate, IEnumerable<DataCollector.GasCounterExchange> exchanges)
        {
            return exchanges != null
                && exchanges.Any(e => e.ExchangeDate.Date >= previousDate.Date && e.ExchangeDate.Date < nextDate.Date);
        }

        /// <summary>
        /// Sortuje odczyty po dacie i wylicza zużycie (Usage) każdego odczytu jako różnicę do odczytu następnego.
        /// </summary>
        public static List<DataCollector.GasData> CalculateUsage(List<DataCollector.GasData> data, IList<DataCollector.GasCounterExchange> exchanges)
        {
            var result = data.OrderBy(i => i.CollectionDatetime).ToList();

            for (int i = 0; i < result.Count; i++)
            {
                result[i].Usage = 0;
            }

            for (int i = 0; i < result.Count - 1; i++)
            {
                double current = ToContinuousValue(result[i].Value, result[i].CollectionDatetime, exchanges);
                double next = ToContinuousValue(result[i + 1].Value, result[i + 1].CollectionDatetime, exchanges);
                result[i].Usage = Math.Round(next - current, 1);
            }

            return result;
        }
    }
}
