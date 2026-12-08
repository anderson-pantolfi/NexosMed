using System;
using System.Collections.Generic;
using System.Text;

namespace NexosMed.Models
{
    public abstract class People
    {

        public string FullName { get; private set; }
        public DateOnly BirthDay { get; private set; }
        public string Email { get; private set; }
        public string CelNumber  { get; private set; }
        public string RG {  get; private set; }

        protected People(string name, DateOnly birthday, string email, string celNumber, string rg) 
        {
            SetName(name);
            SetBirthDay(birthday);
            SetEmail(email);
            SetCelNumber(celNumber);
            SetRG(rg);
        }
       
        public void SetName(string fullName)
        {
            if (string.IsNullOrEmpty(fullName))
                throw new ArgumentException("O nome é obrigatorio");

            this.FullName = fullName;
        }

        public void SetEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
                throw new ArgumentException("O Email é obrigatorio");


            this.Email = email;
        }

        public void SetCelNumber(string number)
        {
            ValidateType.ValidarSomenteNumeros(number, "Numero do Telefone");

            this.CelNumber = number;
        }

        public void SetRG(string rg)
        {
            if (string.IsNullOrEmpty(rg))
                throw new ArgumentException("O RG é obrigatorio");

            this.RG = rg;
        }

        public void SetBirthDay(DateOnly birthDay)
        {
            DateOnly Today = DateOnly.FromDateTime(DateTime.Now);

            if (birthDay == DateOnly.MinValue)
                throw new ArgumentException("Data de Nascimento nao pode ser");

            if (birthDay > Today)
                throw new ArgumentException("Data de nacimento nao pode ser no futuro");

            this.BirthDay = birthDay;
        }

        }
    }
