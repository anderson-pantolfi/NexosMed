using System;
using System.Collections.Generic;
using System.Text;
using NexosMed.View;

namespace NexosMed
{
    internal class Program
    {
        static void Main(string[] args)
        {
            NexosView View = new NexosView();


            View.ExibirMensagem("\n\n ===================================================== \n\n");
            View.ExibirMensagem("Seja Bem vindo ao NexosMed \n");
            View.ExibirMensagem("A Tecnologia onde cada segundo salva vidas.");
            View.ExibirMensagem("\n\n ===================================================== \n\n");


        }
    }
}
