using System;
using System.Collections.Generic;
using System.Text;

namespace NexosMed.Models
{
    public class MedicalRecord
    {
        private readonly List<Exam> _exames = new();
        public DateTime DataAbertura { get; private set; }
        public string Alergias { get; private set; }
        public string MedicamentosUsoContinuo { get; private set; }
        public string HistoricoFamiliar { get; private set; }
        public decimal Altura { get; private set; }
        public decimal Peso {  get; private set; }
        public string Sintomas { get; private set; }
        public IReadOnlyCollection<Exam> Exames => _exames.AsReadOnly();
        public Consulta Consulta { get; private set; }
        public virtual Patient Paciente { get; private set; }
        public MedicalRecord(Consulta consulta, string historicoFamiliar, decimal altura, decimal peso, string sintomas, Patient paciente ) 
        {

            if (consulta is null)
                throw new ArgumentNullException(nameof(consulta), "Consulta nao existe");

            this.DataAbertura = DateTime.Now;
            this.Consulta = consulta;

            SetPaciente(paciente);
            SetAlergias(null);
            SetMedicamentosUsoContinuo(null);
            SetHistoricoFamiliar( historicoFamiliar );
            SetAltura(altura);
            SetPeso(peso);
            SetSintomas(sintomas);

            consulta.VincularProntuario(this);
        }
        public void SetAlergias(string? alergia)
        {
            this.Alergias = alergia ?? string.Empty;
        }

        public void SetMedicamentosUsoContinuo(string? medicamento)
        {
            this.MedicamentosUsoContinuo = medicamento ?? string.Empty;
        }

        public void SetHistoricoFamiliar(string? historicoFamiliar)
        {
            this.HistoricoFamiliar = historicoFamiliar ?? string.Empty;
        }

        public void SetAltura(decimal altura) 
        {
            if (altura <= 0)
                throw new ArgumentException("Altura nao pode ser menor ou igual a zero");

            this.Altura = altura;
        }

        public void SetPeso(decimal peso)
        {
            if (peso <= 0)
                throw new ArgumentException("Peso nao pode ser menor ou igual a zero");

            this.Peso = peso;
        }

        public void SetSintomas(string sintomas)
        {
            if (string.IsNullOrWhiteSpace(sintomas))
                throw new ArgumentException( "Sintomas e obrigatorio nao pode ser Vazio", nameof(sintomas));

            this.Sintomas = sintomas;
        }

        public void AdicionarExame(Exam exame)
        {
            if (!Enum.IsDefined(typeof(Exam), exame))
                throw new ArgumentException("Exame inválido.", nameof(exame));

            if (Consulta.Status == InquiryStatus.Cancelada)
                throw new InvalidOperationException("Não é possível adicionar exames a uma consulta cancelada.");

            _exames.Add(exame);
        }

        public void SetPaciente(Patient paciente)
        {
            if (paciente is null)
                throw new ArgumentNullException(nameof(paciente), "O paciente do pontuario é obrigatório.");

            if (paciente != Consulta.Paciente)
                throw new ArgumentException($"O paciente {paciente} deve ser o mesmo da consulta: {Consulta.Paciente}", nameof(paciente));

            this.Paciente = paciente;
        }
    }
}
