using SistemaAgendamento.BancoSpace;
using SistemaAgendamento.Enums;

namespace SistemaAgendamento.Usuarios;

public class Recepcionista : Usuario
{
    public override void MostrarOpc()
    {
        byte escolha;
        do
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("==========================================");
            Console.WriteLine("         Escolha a opção desejada:");
            Console.WriteLine("==========================================");
            Console.WriteLine("    1 || Registrar novo animal");
            Console.WriteLine("    2 || Registrar veterinário");
            Console.WriteLine("    3 || Registrar nova consulta");
            Console.WriteLine("    4 || Visualizar a lista de consultas");
            Console.WriteLine("    0 || SAIR");

            Console.WriteLine("==========================================");
            Console.Write("    ESCOLHA: ");
            bool escolhaValida = byte.TryParse(Console.ReadLine(), out escolha);

            Console.WriteLine("==========================================");
            switch (escolha)
            {
                case 1:
                    RegistrarAnimal();
                    break;
                case 2:
                    RegistrarVeterinario();
                    break;
                case 3:
                    RegistrarConsulta();
                    break;
                case 4:
                    VisualizarConsultas();
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("           ERRO: OPÇÃO INVÁLIDA");
                    break;
            }
        } while (escolha != 0);
    }

    private static void RegistrarAnimal()
    {
        Console.WriteLine("          REGISTRAR NOVO ANIMAL:");
        Console.WriteLine("==========================================");

        bool animnalAdicionado = Banco.AddAnimal(new Animal(
            Utils.ReadLine("    Nome: "),
            Enum.Parse<Especie>(Utils.ReadLine("    Espécie: ").Trim().ToLower().Replace('ã','a')),
            Utils.ReadInt("    Idade: "),
            Utils.ReadLine("    Nome do tutor: "),
            Utils.ReadLine("    Telefone do tutor: ")
        ));
        Console.WriteLine("==========================================");
        Console.WriteLine("        REGISTRO FEITO COM SUCESSO");
    }
    private static void RegistrarVeterinario()
    {
        Console.WriteLine("          REGISTRAR VETERINÁRIO:");
        Console.WriteLine("==========================================");

        Autenticador.CriarUsuario(TipoUsuario.veterinario);

        Console.WriteLine("==========================================");
        Console.WriteLine("        REGISTRO FEITO COM SUCESSO");
    }
    private static void RegistrarConsulta()
    {
        Console.WriteLine("          REGISTRAR NOVA CONSULTA:");
        Console.WriteLine("==========================================");
        Console.WriteLine("    Formato do horário: dd/MM/yyyy HH:mm");

        bool consultaAdicionada = Banco.AddConsulta(new Consulta(
            Utils.ReadAnimal("    ID do Animal: "),
            Utils.ReadVet("    ID do Veterinario: "),
            Utils.ReadTime("    Horário da consulta: ")
        ));

        Console.WriteLine("==========================================");
        Console.WriteLine("        REGISTRO FEITO COM SUCESSO");
    }
    private static void VisualizarConsultas()
    {
        foreach (Consulta consulta in Banco.Consultas) {
            consulta.Mostrar();
            Console.WriteLine("==========================================");
        }
    }
}
