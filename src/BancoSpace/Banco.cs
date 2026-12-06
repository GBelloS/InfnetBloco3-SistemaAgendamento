using SistemaAgendamento.Usuarios;

namespace SistemaAgendamento.BancoSpace;

public class Banco
{
    public static List<Animal> Animais { get; } = [];
    private static readonly Dictionary<string, Usuario> usuarios = [];
    public static List<Consulta> Consultas { get; } = [];

    public static bool AddAnimal(Animal animal)
    {
        try {
            Animais.Add(animal);
            return true;
        } catch {
            return false;
        }
    }
    public static bool AddConsulta(Consulta consulta)
    {
        try {
            Consultas.Add(consulta);
            return true;
        } catch {
            return false;
        }
    }
}
