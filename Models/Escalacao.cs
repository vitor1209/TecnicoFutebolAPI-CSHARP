using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TecnicoFutebol.Models
{
    [Table("Escalacao")]
    public class Escalacao
    {
        [Key]
        public required int EscalacaoId { get; set; }

        [Required]
        [Range(0.0, 100.0)]
        public required float OVRGeral { get; set; }

        [JsonIgnore]
        [MaxLength(11, ErrorMessage ="Tu e o profesho para colocar mais de 11 em campo???")]
        public Jogador[]? Jogadores { get; set; }
    }
}
