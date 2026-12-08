using SistemaAgendamento.BancoSpace;
using SistemaAgendamento.Enums;

namespace SistemaAgendamento.Usuarios;

public class Recepcionista : Usuario {
    public override void MostrarOpc() {
        byte escolha;
        do {
            Console.WriteLine(Utils.separator);
            Console.WriteLine(Utils.separator);
            Console.WriteLine("         Escolha a opção desejada:");
            Console.WriteLine(Utils.separator);
            Console.WriteLine("    1 || Registrar novo animal");
            Console.WriteLine("    2 || Registrar veterinário");
            Console.WriteLine("    3 || Registrar nova consulta");
            Console.WriteLine("    4 || Visualizar a lista de consultas");
            Console.WriteLine("    0 || SAIR");

            bool escolhaValida;
            do {
                Console.WriteLine(Utils.separator);
                Console.Write("    ESCOLHA: ");
                escolhaValida = byte.TryParse(Console.ReadLine(), out escolha);

                if (escolhaValida) break;
                else {
                    Console.WriteLine(Utils.separator);
                    Console.WriteLine("          ERRO: INSIRA UM NÚMERO");
                    continue;
                }
            } while (!escolhaValida);

            switch (escolha) {
                case 1:
                    Console.WriteLine(Utils.separator);
                    RegistrarAnimal();
                    break;
                case 2:
                    Console.WriteLine(Utils.separator);
                    RegistrarVeterinario();
                    break;
                case 3:
                    Console.WriteLine(Utils.separator);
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

    private static void RegistrarAnimal() {
        Console.WriteLine("          REGISTRAR NOVO ANIMAL:");
        Console.WriteLine(Utils.separator);

        bool animnalAdicionado = Banco.AddAnimal(new Animal(
            Utils.ReadLine("    Nome: "),
            Utils.ReadEspecie("    Espécie: "),
            Utils.ReadInt("    Idade: "),
            Utils.ReadLine("    Nome do tutor: "),
            Utils.ReadLine("    Telefone do tutor: ")
        ));
        Console.WriteLine(Utils.separator);
        Console.WriteLine("        REGISTRO FEITO COM SUCESSO");
    }
    private static void RegistrarVeterinario() {
        Console.WriteLine("          REGISTRAR VETERINÁRIO:");
        Console.WriteLine(Utils.separator);

        Autenticador.CriarUsuario(TipoUsuario.veterinario);

        Console.WriteLine(Utils.separator);
        Console.WriteLine("        REGISTRO FEITO COM SUCESSO");
    }
    private static void RegistrarConsulta() {
        Console.WriteLine("          REGISTRAR NOVA CONSULTA:");
        Console.WriteLine(Utils.separator);

        if (Banco.Animais.Count == 0) {
            Console.WriteLine("        ERRO: AINDA NÃO HÁ ANIMAIS");
            return;
        } else if (!Veterinario.ExisteVeterinario()) {
            Console.WriteLine("     ERRO: AINDA NÃO HÁ VETERINÁRIOS");
            return;
        }

        Console.WriteLine("    Formato do horário: dd/MM/yyyy HH:mm");

        bool consultaAdicionada = Banco.AddConsulta(new Consulta(
            Utils.ReadAnimal("    ID do Animal: "),
            Utils.ReadVet("    ID do Veterinario: "),
            Utils.ReadTime("    Horário da consulta: ")
        ));

        Console.WriteLine(Utils.separator);
        Console.WriteLine("        REGISTRO FEITO COM SUCESSO");
    }
    private static void VisualizarConsultas() {
        foreach (Consulta consulta in Banco.Consultas) {
            Console.WriteLine(Utils.separator);
            consulta.Mostrar();
        }
    }
}
