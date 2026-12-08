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

        
        public Consulta(
            DateTime dateTime,
            InquiryStatus status,
            RiskClassification riskClassification,
            string observacoes,
            Patient paciente,
            Doctor doctor)
            : this(dateTime, status, riskClassification, observacoes, paciente, doctor, validarDataFutura: true)
        {
        }

        private Consulta(
            DateTime dateTime,
            InquiryStatus status,
            RiskClassification riskClassification,
            string observacoes,
            Patient paciente,
            Doctor doctor,
            bool validarDataFutura)
        {
            SetDataHora(dateTime, validarDataFutura);
            SetStatus(status);
            SetRiskClassification(riskClassification);
            SetPaciente(paciente);
            SetDoutor(doctor);
            SetObservacoes(observacoes);
        }

        public static Consulta Reconstituir(
            DateTime dateTime,
            InquiryStatus status,
            RiskClassification riskClassification,
            string observacoes,
            Patient paciente,
            Doctor doctor,
            MedicalRecord? prontuario = null)
        {
            var consulta = new Consulta(
                dateTime,
                status,
                riskClassification,
                observacoes,
                paciente,
                doctor,
                validarDataFutura: false);

            if (prontuario is not null)
                consulta.Prontuario = prontuario;

            return consulta;
        }

        public void SetDataHora(DateTime dataHora, bool validarDataFutura = true)
        {
            if (dataHora == DateTime.MinValue || dataHora == DateTime.MaxValue)
                throw new ArgumentException("A data e hora da consulta são obrigatórias.", nameof(dataHora));

            if (validarDataFutura)
            {
                DateTime limiteMinimo = DateTime.Now.AddMinutes(-5);
                if (dataHora < limiteMinimo)
                    throw new ArgumentException("A consulta não pode ser agendada para uma data/hora no passado.", nameof(dataHora));

                DateTime limiteMaximo = DateTime.Now.AddYears(1);
                if (dataHora > limiteMaximo)
                    throw new ArgumentException("A consulta não pode ser agendada com mais de 1 ano de antecedência.", nameof(dataHora));
            }

            this.DataHora = dataHora;
        }

        public void SetStatus(InquiryStatus status)
        {
            if (!Enum.IsDefined(typeof(InquiryStatus), status))
                throw new ArgumentException("Status inválido.", nameof(status));

            this.Status = status;
        }

        public void SetRiskClassification(RiskClassification riskClassification)
        {
            if (!Enum.IsDefined(typeof(RiskClassification), riskClassification))
                throw new ArgumentException("Classificação de risco inválida.", nameof(riskClassification));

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

            if (this.Prontuario is not null)
                throw new InvalidOperationException("Não é possível alterar o paciente de uma consulta que já possui prontuário registrado.");

            this.Paciente = paciente;
        }

        public void SetDoutor(Doctor doutor)
        {
            if (doutor is null)
                throw new ArgumentNullException(nameof(doutor), "O médico responsável pela consulta é obrigatório.");

            this.Doutor = doutor;
        }

        public void VincularProntuario(MedicalRecord prontuario)
        {
            if (prontuario is null)
                throw new ArgumentNullException(nameof(prontuario));

            if (this.Prontuario is not null)
                throw new InvalidOperationException("Esta consulta já possui um prontuário vinculado.");

            if (this.Status == InquiryStatus.Cancelada)
                throw new InvalidOperationException("Não é possível vincular prontuário a uma consulta cancelada.");

            if (prontuario.Consulta != this)
                throw new ArgumentException("O prontuário pertence a outra consulta.");

            this.Prontuario = prontuario;
        }
    }
}