using System;
using System.Collections.Generic;
using System.Text;

namespace NexosMed.View
{
    public interface IBaseView
    {
        void ExibirMensagem(string mensagem);
        string SolicitarInfoUser(string mensagem);
    }
}
