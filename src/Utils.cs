using System.Globalization;
using SistemaAgendamento.BancoSpace;
using SistemaAgendamento.Usuarios;

namespace SistemaAgendamento;

public class Utils {
    public static void WriteList<T>(List<T> lista) {
        for (int i = 0; i < lista.Count; i++)
            Console.WriteLine($"    {i} || {lista[i]}");
        Console.WriteLine("==========================================");
    }

    public static string ReadLine(string text) {
        Console.Write(text);
        return Console.ReadLine() ?? "";
    }
    public static int ReadInt(string text) {
        Console.Write(text);
        bool inteiroValido = int.TryParse(Console.ReadLine(), out int inteiro);
        return inteiro;
    }
    public static Animal ReadAnimal(string text) {
        Console.WriteLine("==========================================");
        WriteList(Banco.Animais.Select(animal => animal.Info).ToList());
        return Banco.Animais[ReadInt(text)];
    }
    public static Veterinario ReadVet(string text) {
        Console.WriteLine("==========================================");
        Veterinario.MostrarVeterinarios();
        return Veterinario.GetVeterinario(ReadInt(text));
    }
    public static DateTime ReadTime(string text) {
        DateTime consultaHorario;
        do {
            Console.Write(text);
            bool horarioValido = DateTime.TryParseExact(
                Console.ReadLine(),
                "dd/MM/yyyy HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out consultaHorario
            );

            if (!Consulta.ValidaHorario(consultaHorario))
            {
                Console.WriteLine("==========================================");
                Console.WriteLine("          ERRO: HORÁRIO INVÁLIDO");
                Console.WriteLine("==========================================");
                continue;
            }
            break;
        } while (!Consulta.ValidaHorario(consultaHorario));
        
        return consultaHorario;
    }
}
