using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace BusinessManager
{
    public class AziendaJson
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("nomeAzienda")]
        public string NomeAzienda { get; set; } = string.Empty;

        [JsonPropertyName("percorsoLogo")]
        public string PercorsoLogo { get; set; } = string.Empty;

        [JsonPropertyName("nomeDirettore")]
        public string NomeDirettore { get; set; } = string.Empty;

        [JsonPropertyName("cognomeDirettore")]
        public string CognomeDirettore { get; set; } = string.Empty;

        [JsonPropertyName("via")]
        public string Via { get; set; } = string.Empty;

        [JsonPropertyName("civico")]
        public string Civico { get; set; } = string.Empty;

        [JsonPropertyName("paese")]
        public string Paese { get; set; } = string.Empty;

        [JsonPropertyName("cap")]
        public string Cap { get; set; } = string.Empty;
    }
}
