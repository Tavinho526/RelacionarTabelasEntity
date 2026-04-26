using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RelacionarTabelasEntity.DTOs
{
    public class CasaCriacaoDTO
    {
        public string Descricao { get; set; }
        public  EnderecoCriacaoDTO endereco { get; set; }
        public  List<QuartoCriacaoDTO> quartos { get; set; }
        public  List<MoradorCriacaoDTO> moradores { get; set; }
    }
}