using SistemaAgendamento.Enums;
using SistemaAgendamento.Usuarios;

namespace SistemaAgendamento;

public class Autenticador {
    public static Usuario? CriarUsuario(TipoUsuario tipoUsuario) {
        return tipoUsuario switch {
            TipoUsuario.veterinario => new Veterinario(
                Utils.ReadLine("    Nome: "),
                Utils.ReadLine("    CRMV: ")
            ),
            _ => null
        };
    }
}
