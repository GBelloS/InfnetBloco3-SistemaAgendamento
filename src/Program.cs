using SistemaAgendamento.Usuarios;

namespace SistemaAgendamento;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("========= SISTEMA DE AGENDAMENTO =========");

        new Recepcionista().MostrarOpc();

        Console.WriteLine("=========== PROGRAMA ENCERRADO ===========");
        Console.WriteLine("==========================================");
    }
}
