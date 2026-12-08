# 🏥 NexosMed

Sistema de gerenciamento médico e hospitalar desenvolvido em **C# (.NET)** com foco em estudos avançados de **Arquitetura MVC**, **Princípios SOLID** e **Padrões de Projeto GoF (Gang of Four)**.

---

## 🎯 Objetivos do Projeto

O **NexosMed** simula o fluxo clínico e administrativo de uma unidade médica — desde o cadastro de pacientes e médicos até o agendamento de consultas, abertura de prontuários eletrônicos e solicitação de exames — aplicando boas práticas de engenharia de software e modelagem orientada a objetos.

---

## 🏛️ Arquitetura e Boas Práticas Aplicadas

### 1. Padrão Arquitetural MVC (Model-View-Controller)
* **Models (`NexosMed.Models`):** Camada de domínio rica e independente de interface gráfica ou persistência. Centraliza invariantes de negócio, validações de estado e relacionamentos entre entidades.
* **Views (`NexosMed.View`):** Interface via console desacoplada das regras de negócio, responsável exclusivamente pela apresentação de dados e captura/validação sintática de entradas do usuário.
* **Controllers (`NexosMed.Controllers`):** Orquestram o fluxo da aplicação, conectando as ações do usuário na `View` às regras e entidades dos `Models`.

### 2. Princípios SOLID na Prática
* **SRP (Single Responsibility Principle):** Cada entidade protege suas próprias invariantes (`People`, `Patient`, `Doctor`, `Consulta`, `MedicalRecord`), enquanto validações reutilizáveis de formato ficam isoladas em utilitários dedicados (`ValidateType`).
* **OCP (Open/Closed Principle):** Menus dinâmicos na `View` baseados em listas/enums (`IReadOnlyList<string>`), permitindo expandir planos de saúde (`TypePlan`) ou especialidades (`MedicalSpecialty`) sem alterar a camada de apresentação.
* **LSP (Liskov Substitution Principle):** Hierarquia consistente entre a classe base abstrata `People` e suas especializações (`Patient` e `Doctor`), preservando contratos e validações da superclasse.
* **ISP (Interface Segregation Principle):** Segregação de contratos de interface na camada de visualização (`IBaseView`, `IMainView`, `IPatientView`), garantindo que cada `Controller` enxergue apenas os métodos necessários para o seu contexto.
* **DIP (Dependency Inversion Principle):** Os `Controllers` dependem de abstrações (`IMainView`, `IPatientView`) em vez de depender diretamente da implementação concreta `NexosView`.

### 3. Padrões de Projeto GoF (Roadmap & Implementação)
* **Strategy:** Cálculo dinâmico de cobertura, coparticipação e descontos de consultas conforme o plano de saúde do paciente (`TypePlan`).
* **Factory Method:** Criação desacoplada de estratégias de cobertura, prontuários ou tipos de atendimento conforme o contexto clínico.
* **Singleton:** Gerenciamento centralizado de recursos compartilhados (como registro/repositório em memória ou configurações globais do sistema).
* **Composite:** Estruturação hierárquica de exames médicos, permitindo tratar exames individuais e pacotes completos de check-up de forma uniforme no prontuário.

---

## 📂 Estrutura de Pastas

```text
NexosMed/
├── Models/
│   ├── Enums/
│   │   ├── BloodType.cs
│   │   ├── Exam.cs
│   │   ├── InquiryStatus.cs
│   │   ├── MedicalSpecialty.cs
│   │   ├── RiskClassification.cs
│   │   └── TypePlan.cs
│   ├── People.cs
│   ├── Patient.cs
│   ├── Doctor.cs
│   ├── Consulta.cs
│   └── MedicalRecord.cs
├── View/
│   ├── Interfaces/
│   │   ├── IBaseView.cs
│   │   ├── IMainView.cs
│   │   └── IPatientView.cs
│   └── NexosView.cs
├── Controllers/
│   └── ...
├── Utils/
│   └── ValidateType.cs