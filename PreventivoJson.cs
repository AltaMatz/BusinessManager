using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace BusinessManager
{
    public class PreventivoJson
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("idCliente")]
        public int IdCliente { get; set; }

        [JsonPropertyName("prezzo")]
        public decimal Prezzo { get; set; }

        [JsonPropertyName("descrizione")]
        public string Descrizione { get; set; } = string.Empty;

        [JsonPropertyName("stato")]
        public int Stato { get; set; } = 0;

        [JsonPropertyName("idAzienda")]
        public int IdAzienda { get; set; }
    }
}
