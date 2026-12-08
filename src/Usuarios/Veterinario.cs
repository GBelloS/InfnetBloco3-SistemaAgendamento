namespace SistemaAgendamento.Usuarios;

public class Veterinario : Usuario {
    private static readonly List<Veterinario> veterinarios = [];

    public string Nome { get; }
    private readonly string crmv;

    public static void MostrarVeterinarios() {
        Utils.WriteList(veterinarios.Select(veterinario => veterinario.Nome).ToList());
    }
    public static Veterinario GetVeterinario(int indice) {
        return veterinarios[indice];
    }
    public static bool ExisteVeterinario() {
        return veterinarios.Count > 0;
    }
    public override void MostrarOpc() { }

    public Veterinario(string nome, string crmv) {
        Nome = nome;
        this.crmv = crmv;

        veterinarios.Add(this);
    }
}
