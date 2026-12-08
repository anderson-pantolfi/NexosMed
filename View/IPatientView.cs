using System;
using System.Collections.Generic;
using System.Text;

namespace NexosMed.View
{
    public interface IPatientView : IBaseView
    {
        int ExibirMenuPlanos(IReadOnlyList<string> planos);
        int ExibirMenuTiposSangue(IReadOnlyList<string> TipoSangue);
        void ExibirResumoPaciente(string nome, string plano, string carteirinha);
    }
}
