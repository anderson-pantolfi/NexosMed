using NexosMed.Method;
using System;

namespace NexosMed.Models
{
    public class Patient : People
    {
        public BloodType BloodType { get; private set; }
        public TypePlan TypePlan { get; private set; }
        public string HealthCardNumber { get; private set; }

        public Patient(string name, DateOnly birthday, string email, string celNumber, string rg, TypePlan plano, string healthCardNumber, BloodType bloodType)
            : base(name, birthday, email, celNumber, rg)
        {
            SetTypePlan(plano);
            SetHealthCardNumber(healthCardNumber);
            SetBloodType(bloodType);
        }

        public void SetHealthCardNumber(string numberCard)
        {
            ValidateType.ValidarSomenteNumeros(numberCard, "Numero do Cartão do Plano");
            this.HealthCardNumber = numberCard;
        }

        public void SetTypePlan(TypePlan typePlan)
        {
            if (!Enum.IsDefined(typeof(TypePlan), typePlan))
                throw new ArgumentException("Tipo de plano inválido.", nameof(typePlan));

            this.TypePlan = typePlan;
        }

        public void SetBloodType(BloodType bloodType)
        {
            if(!Enum.IsDefined(typeof (BloodType), bloodType)) 
                throw new ArgumentException("Tipo Snaguineo Invalido");

            this.BloodType = bloodType;
        }
    }
}