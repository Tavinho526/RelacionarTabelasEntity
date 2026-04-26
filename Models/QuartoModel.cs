using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RelacionarTabelasEntity.Models
{
    public class QuartoModel
    {
        public int Id { get; set; }
        public string Descricao { get; set; }
        public int CasaId { get; set; }
        [JsonIgnore]
        public CasaModel Casa { get; set; }
    }
}