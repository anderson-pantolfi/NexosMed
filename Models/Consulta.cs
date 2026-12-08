using System;

namespace NexosMed.Models
{
    public class Consulta
    {
        public DateTime DataHora { get; private set; }
        public InquiryStatus Status { get; private set; }
        public RiskClassification RiskClassification { get; private set; }
        public string Observacoes { get; private set; }
        public virtual Patient Paciente { get; private set; }

        public virtual Doctor Doutor { get; private set; }

        public virtual MedicalRecord Prontuario { get; private set; }

        public Consulta(DateTime dateTime, InquiryStatus status, RiskClassification riskClassification, string observacoes, Patient paciente, Doctor doctor)
        {
            SetDataHora(dateTime);
            SetStatus(status);
            SetRiskClassification(riskClassification);
            SetPaciente(paciente);
            SetDoutor(doctor);
            SetObservacoes(observacoes);
        }

        public void SetDataHora(DateTime dataHora)
        {
            if (dataHora == DateTime.MinValue || dataHora == DateTime.MaxValue)
                throw new ArgumentException("A data e hora da consulta são obrigatórias.", nameof(dataHora));

            DateTime limiteMinimo = DateTime.Now.AddMinutes(-5);
            if (dataHora < limiteMinimo)
                throw new ArgumentException("A consulta não pode ser agendada para uma data/hora no passado.", nameof(dataHora));

            DateTime limiteMaximo = DateTime.Now.AddYears(1);
            if (dataHora > limiteMaximo)
                throw new ArgumentException("A consulta não pode ser agendada com mais de 1 ano de antecedência.", nameof(dataHora));

            this.DataHora = dataHora;
        }

        public void SetStatus(InquiryStatus status)
        {
            if (!Enum.IsDefined(typeof(InquiryStatus), status))
                throw new ArgumentException("Status Invalido");

            this.Status = status;
        }

        public void SetRiskClassification(RiskClassification riskClassification)
        {
            if (!Enum.IsDefined(typeof(RiskClassification), riskClassification))
                throw new ArgumentException("Classificação de risco inválida");

            this.RiskClassification = riskClassification;
        }

        public void SetObservacoes(string observacoes)
        {
            this.Observacoes = observacoes ?? string.Empty;
        }

        public void SetPaciente(Patient paciente)
        {
            if (paciente is null)
                throw new ArgumentNullException(nameof(paciente), "O paciente da consulta é obrigatório.");

            if (this.Prontuario != null && this.Prontuario.Paciente != paciente)
                throw new InvalidOperationException("O paciente informado não corresponde ao titular do prontuário já vinculado.");

            this.Paciente = paciente;
        }

        public void SetDoutor(Doctor doutor)
        {
            if (doutor is null)
                throw new ArgumentNullException(nameof(doutor), "O médico responsável pela consulta é obrigatório.");

            this.Doutor = doutor;
        }

        public void RegistrarProntuario(MedicalRecord prontuario)
        {
            if (prontuario is null)
                throw new ArgumentNullException(nameof(prontuario), "O prontuário não pode ser nulo.");

            if (this.Prontuario != null)
                throw new InvalidOperationException("Esta consulta já possui um prontuário vinculado.");

            if (prontuario.Paciente != null && prontuario.Paciente != this.Paciente)
                throw new ArgumentException("O prontuário informado pertence a outro paciente.", nameof(prontuario));

            this.Prontuario = prontuario;
        }
    }
}
