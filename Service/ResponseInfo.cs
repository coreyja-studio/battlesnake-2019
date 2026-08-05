/**
 *  v1 Battlesnake info endpoint response.
 *  Added 2026-05-05 to make this 2019 server compatible with the modern v1 engine.
 */

using Newtonsoft.Json;

namespace BattleSnake.Service {
    /// <summary>
    /// Response object for v1 GET /&lt;name&gt; info requests.
    /// </summary>
    class ResponseInfo {
        [JsonProperty("apiversion")]
        public string ApiVersion { get; set; } = "1";

        [JsonProperty("author")]
        public string Author { get; set; } = "schier-schubert-wuestenbecker";

        [JsonProperty("color")]
        public string Color { get; set; } = "#1a3d6b";

        [JsonProperty("head")]
        public string Head { get; set; } = "default";

        [JsonProperty("tail")]
        public string Tail { get; set; } = "default";

        [JsonProperty("version")]
        public string Version { get; set; } = "battlesnake-2019";
    }
}
