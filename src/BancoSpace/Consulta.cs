using SistemaAgendamento.Enums;
using SistemaAgendamento.Usuarios;

namespace SistemaAgendamento.BancoSpace;

public class Consulta(Animal animal, Veterinario veterinario, DateTime horario) {
    private Animal animal = animal;
    private Veterinario veterinario = veterinario;
    public DateTime Horario { private get; set; } = horario;
    private Situacao situacao = Situacao.agendada;
    public string Obs { private get; set;} = "";

    public void Mostrar() {
        Console.WriteLine($"{Horario:dd/MM/yyyy HH:mm}");
        Console.WriteLine($"    Pet  || {animal.Info}");
        Console.WriteLine($"    Vet. || {veterinario.Nome}");
        Console.WriteLine($"    Sit. || {situacao}");
        Console.WriteLine($"    Obs. || {Obs}");
    }
    public void Cancelar() {
        situacao = Situacao.cancelada;
    }
    public void Concluir() {
        situacao = Situacao.realizada;
    }

    public static bool ValidaHorario(DateTime horario)
    {
        if (
            horario.DayOfWeek == DayOfWeek.Saturday ||
            horario.DayOfWeek == DayOfWeek.Sunday ||
            horario.TimeOfDay < new TimeSpan(8, 0, 0) ||
            horario.TimeOfDay > new TimeSpan(17, 30, 0)
        )
            return false;

        TimeSpan meiaHora = new(0, 30, 0);
        foreach (DateTime horarioAgendado in Banco.Consultas.Select(
            consulta => consulta.Horario
        )) if ((horario - horarioAgendado).Duration() < meiaHora)
            return false;

        return true;
    }
}
