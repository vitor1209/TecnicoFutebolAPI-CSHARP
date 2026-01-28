using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TecnicoFutebol.Validations;
using Microsoft.EntityFrameworkCore;


namespace TecnicoFutebol.Models
{
    [Table("Jogadores")]
    [Index(nameof(Camisa), IsUnique = true)]
    public class Jogador
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public required int JogadorId { get; set; }

        [Required]
        [StringLength(80)]
        public required string Nome { get; set; }

        [Required]
        [NumeroJogador(min: 1, max: 2, exception: 123, errorMensage: "O numero da camisa deve estar entre 1 e 99 ou ser o Guedes 123!!!")]
        public required int Camisa { get; set; }

        [Required]
        [Range(0.0, 100.0)]
        public required float OVR { get; set; }

        [Required]
        [AllowedValues("Gol", "Zag", "Lat", "Vol", "Mei", "Ata", ErrorMessage = "Posição invalida, selecione entre: Gol, Zag, Lat, Vol, Mei ou Ata")]
        public required string Posicao { get; set; }

        public ICollection<Escalacao>? Escalacao { get; set; }

    }
}
