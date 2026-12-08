using System;
using System.Collections.Generic;
using System.Text;

namespace NexosMed.Models
{
    public class MedicalRecord
    {
        public DateTime DataAbertura { get; private set; } = DateTime.Now;
        public string Alergias { get; set; }
        public string MedicamentosUsoContinuo { get; set; }
        public string HistoricoFamiliar { get; set; }
        public virtual Patient Paciente { get; private set; }

        //public virtual ICollection<EvolucaoMedica> Evolucoes { get; set; } = new List<EvolucaoMedica>();
    }
}
