using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace NexosMed.View
{
    public interface IDoctorView
    {

        int ExibirMenuEspecialidade(IReadOnlyList<string> list);
        void ExibirResumoDoctor(string nome, string especialidade, string crm);
    }
}
