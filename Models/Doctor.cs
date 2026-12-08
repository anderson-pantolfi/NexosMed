using NexosMed.Models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace NexosMed.Models
{
    public class Doctor : People
    {
        public string CRM {  get; private set; }
        public MedicalSpecialty Especialidade { get; private set; }

        public Doctor(string crm, MedicalSpecialty especialidade, string name, DateOnly birthday, string email, string celNumber, string rg) 
            :base(name, birthday, email, celNumber, rg)
        { 
            SetCRM(crm);
            SetEspecialidade(especialidade);
        }

        public void SetCRM(string crm)
        {
            if (string.IsNullOrWhiteSpace(crm))
                throw new ArgumentException("O CRM é obrigatório e não pode estar vazio.", nameof(crm));

            this.CRM = crm;
        }

        public void SetEspecialidade(MedicalSpecialty especialidade)
        {
            if (!Enum.IsDefined(typeof(MedicalSpecialty), especialidade))
                throw new ArgumentException("A especilidade é invalida");

            this.Especialidade = especialidade;
        }
    }
}
