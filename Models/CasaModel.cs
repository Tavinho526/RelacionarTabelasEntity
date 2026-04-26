using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RelacionarTabelasEntity.Models
{
    public class CasaModel
    {
        public int Id { get; set; }
        public string Descricao { get; set; }
        public EnderecoModel Endereco { get; set; }
        public List<QuartoModel> Quartos { get; set; }
        public List<MoradorModel> Moradores { get; set; }
        
    }
}