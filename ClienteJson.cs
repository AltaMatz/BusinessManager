using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace BusinessManager
{
    public class ClienteJson
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("idAzienda")]
        public int IdAzienda { get; set; }

        [JsonPropertyName("nomeCliente")]
        public string Nome { get; set; } = string.Empty;

        [JsonPropertyName("cognomeCliente")]
        public string Cognome { get; set; } = string.Empty;

        [JsonPropertyName("percorsoFirma")]
        public string PercorsoFirma { get; set; } = string.Empty;
    }
}
