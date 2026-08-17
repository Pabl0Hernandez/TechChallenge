using System.ComponentModel.DataAnnotations;

namespace TechChallenge.Models;

public class AlunoEquipe
{
    [Required(ErrorMessage = "O aluno é obrigatório")]
    public int AlunoId { get; set; }

    public Aluno? Aluno { get; set; }

    [Required(ErrorMessage = "A equipe é obrigatória")]
    public int EquipeId { get; set; }

    public Equipe? Equipe { get; set; }

    [DataType(DataType.Date)]
    public DateTime DataEntrada { get; set; } = DateTime.Now;
}