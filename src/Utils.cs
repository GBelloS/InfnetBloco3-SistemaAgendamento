using System.Globalization;
using SistemaAgendamento.BancoSpace;
using SistemaAgendamento.Enums;
using SistemaAgendamento.Usuarios;

namespace SistemaAgendamento;

public class Utils {
    public const string separator = "==========================================";

    public static void WriteList<T>(List<T> lista) {
        for (int i = 0; i < lista.Count; i++)
            Console.WriteLine($"    {i} || {lista[i]}");
        Console.WriteLine(separator);
    }
    public static void WriteError(string text) {
        Console.WriteLine(separator);
        Console.WriteLine(text);
        Console.WriteLine(separator);
    }

    public static string ReadLine(string text) {
        Console.Write(text);
        return Console.ReadLine() ?? "";
    }
    public static int ReadInt(string text) {
        int inteiro;

        Console.Write(text);
        while (!int.TryParse(Console.ReadLine(), out inteiro)) {
            WriteError("           ERRO: INSIRA UM NÚMERO");
            Console.Write(text);
        }
        return inteiro;
    }
    public static Animal ReadAnimal(string text) {
        Console.WriteLine(separator);
        WriteList(Banco.Animais.Select(animal => animal.Info).ToList());

        Animal animal = null!;
        bool animalValido;
        do {
            try {
                animal = Banco.Animais[ReadInt(text)];
                animalValido = true;
            } catch (ArgumentOutOfRangeException) {
                WriteError("        ERRO: INSIRA UM ID VÁLIDO");
                animalValido = false;
            }
        } while (!animalValido);

        return animal;
    }
    public static Veterinario ReadVet(string text) {
        Console.WriteLine(separator);
        Veterinario.MostrarVeterinarios();

        Veterinario veterinario = null!;
        bool vetValido;
        do {
            try {
                veterinario = Veterinario.GetVeterinario(ReadInt(text));
                vetValido = true;
            } catch (ArgumentOutOfRangeException) {
                WriteError("        ERRO: INSIRA UM ID VÁLIDO");
                vetValido = false;
            }
        } while (!vetValido);

        return veterinario;
    }
    public static DateTime ReadTime(string text) {
        DateTime consultaHorario;
        bool horarioValido;

        do {
            Console.Write(text);

            if (!DateTime.TryParseExact(
                Console.ReadLine(),
                "dd/MM/yyyy HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out consultaHorario
            )) {
                WriteError("      ERRO: INSIRA UM FORMATO VÁLIDO");
                horarioValido = false;

            } else if (!Consulta.ValidaHorario(consultaHorario)) {
                WriteError("        ERRO: HORÁRIO INDISPONÍVEL");
                horarioValido = false;

            } else
                horarioValido = true;

        } while (!horarioValido);

        return consultaHorario;
    }
    public static Especie ReadEspecie(string text) {
        string mensagemErro = "         ERRO: INSIRA CÃO OU GATO";

        Especie? especie = null!;
        bool especieValida;
        do {
            try {
                especie = Enum.Parse<Especie>(ReadLine(text).Trim().ToLower().Replace('ã', 'a'));
            } catch (ArgumentException) {
                WriteError(mensagemErro);
                especieValida = false;
                continue;
            }
            if (!Enum.IsDefined((Especie)especie)) {
                WriteError(mensagemErro);
                especieValida = false;
            } else
                especieValida = true;
                
        } while (!especieValida);

        return (Especie)especie;
    }
}
