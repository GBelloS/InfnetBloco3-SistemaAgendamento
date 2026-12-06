using SistemaAgendamento.Enums;
using static System.Globalization.CultureInfo;

namespace SistemaAgendamento.BancoSpace;

public class Animal {
    private readonly string nome;
    private readonly Especie especie;
    public string Info { get; }
    public int Idade { private get; set; }
    public string NomeTutor { private get; set; }
    public string TelTutor { private get; set; }

    public Animal(string nome, Especie especie, int idade, string nomeTutor, string telTutor)
    {
        this.nome = nome;
        this.especie = especie;

        string titleEspecie = CurrentCulture.TextInfo.ToTitleCase(especie.ToString());
        Info = $"{titleEspecie} {nome}";

        Idade = idade;
        NomeTutor = nomeTutor;
        TelTutor = telTutor;
    }
}
