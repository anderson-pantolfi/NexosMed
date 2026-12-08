using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace NexosMed.View
{
    public class NexosView : IMainView, IPatientView, IDoctorView
    {
        public void ExibirMensagem(string Mensagem)
        {
            Console.Write(Mensagem);
        }

        public string CapturarInfo()
        {
            return Console.ReadLine() ?? string.Empty;
        }

        public string SolicitarInfoUser(string Mensagem)
        {
            ExibirMensagem(Mensagem);
            return CapturarInfo() ;
        }

        public int MenuGeral()
        {
            ExibirMensagem("Escolha uma das Opçoes Abaixo para continuar/; \n");
            ExibirMensagem("0 -  Sair do Sistema \n");
            ExibirMensagem("1 - Cadastrar um novo Paciente");
            ExibirMensagem("2 - Cadastar um novo Medico");


            return LerOpcaoNumerica(0,0);
        }

        public int ExibirMenuPlanos(IReadOnlyList<string> planos)
        {
            ExibirMensagem("Escolha uma das Opçoes dos planos Abaixo para continuar/; \n");
            ExibirMensagem("0 -  Voltar \n");

            for(int i = 0; i < planos.Count; i++)
                ExibirMensagem($"{i + 1} - {planos[i]} \n");

                return LerOpcaoNumerica(0,planos.Count);
        }

        public int ExibirMenuTiposSangue(IReadOnlyList<string> tipoSangue)
        {
            ExibirMensagem("Escolha uma das Opçoes dos planos Abaixo para continuar/; \n");
            ExibirMensagem("0 -  Voltar \n");

            for (int i = 0; i < tipoSangue.Count; i++)
                ExibirMensagem($"{i + 1} - {tipoSangue[i]} \n");

            return LerOpcaoNumerica(0, tipoSangue.Count);
        }


        public void ExibirResumoPaciente(string nome, string plano, string carteirinha)
        {
            ExibirMensagem($"Paciente: {nome} | Plano: {plano} | Carteirinha: {carteirinha} \n");
        }

        public int ExibirMenuEspecialidade(IReadOnlyList<string> especialidade)
        {
            ExibirMensagem("Escolha uma das Opçoes de Especialidade Abaixo para continuar/; \n");
            ExibirMensagem("0 -  Voltar \n");

            for(int i = 0; i < especialidade.Count; i++) 
                ExibirMensagem($"{i +1} {especialidade[i]} \n");

            return LerOpcaoNumerica(0, especialidade.Count);
        }

        public void ExibirResumoDoctor(string nome, string especialidade, string crm )
        {
            ExibirMensagem($"Doctor: {nome} | Especialidade: {especialidade} | CRM: {crm} \n");
        }

        private int LerOpcaoNumerica(int min, int max)
        {
            int opcao;
            while (!int.TryParse(CapturarInfo(), out opcao) || opcao < min || opcao > max)
            {
                ExibirMensagem("Entrada inválida. Digite apenas o número da opção: \n");
            }

            return opcao;
        }
    }
}
