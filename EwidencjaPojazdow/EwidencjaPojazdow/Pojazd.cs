using System;

namespace EwidencjaPojazdow
{
    public class Pojazd
    {
        // Właściwości (Properties) odpowiadające polom na formularzu
        public string NrRejestracyjny { get; set; }
        public string Marka { get; set; }
        public string Model { get; set; }
        public int RokProdukcji { get; set; }
        public DateTime DataPrzegladu { get; set; }
        public string Wlasciciel { get; set; }
    }
}
