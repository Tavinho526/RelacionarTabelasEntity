using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RelacionarTabelasEntity.Models
{
    public class MoradorModel
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        [JsonIgnore]
        public List<CasaModel> Casas { get; set; }

    }
}