using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.AnagramDetector
{
    /// <summary>
    /// Query options for the Anagram Detector API
    /// </summary>
    public class AnagramDetectorQueryOptions
    {
        /// <summary>
        /// The first text to compare
        /// </summary>
        [JsonProperty("text1")]
        public string Text1 { get; set; }

        /// <summary>
        /// The second text to compare
        /// </summary>
        [JsonProperty("text2")]
        public string Text2 { get; set; }

        /// <summary>
        /// Ignore case when comparing (default: true)
        /// </summary>
        [JsonProperty("ignorecase")]
        public bool? Ignorecase { get; set; }

        /// <summary>
        /// Ignore spaces when comparing (default: true)
        /// </summary>
        [JsonProperty("ignorespaces")]
        public bool? Ignorespaces { get; set; }

        /// <summary>
        /// Ignore punctuation and symbols when comparing, so Funeral! and Real fun. match (default: true)
        /// </summary>
        [JsonProperty("ignorepunctuation")]
        public bool? Ignorepunctuation { get; set; }

        /// <summary>
        /// Ignore accents and other diacritics when comparing, so résumé matches resume (default: true)
        /// </summary>
        [JsonProperty("ignoreaccents")]
        public bool? Ignoreaccents { get; set; }
    }
}
