# 🛠️ Sistema-OS — Gestão de Ordens de Serviço e Assistência Técnica

Sistema desktop em **C# (.NET Framework 4.7.2 / Windows Forms)** e **SQL Server** voltado para assistências técnicas e prestadores de serviço, cobrindo desde a entrada do equipamento e checklist até orçamento, relatórios RDLC e atualizador próprio.

---

## ✨ Principais Funcionalidades

- **Fluxo Completo de Ordem de Serviço (`OS_BLL` / `OS_DAL`):**
  - Abertura de OS vinculada a cliente e equipamento (marca, modelo, número de série, observações iniciais e **checklist dinâmico por categoria**).
  - Controle de status/situação, técnico responsável, parecer técnico, prazos e retirada.
- **Orçamentos, Serviços e Itens (`Orcamento_BLL`, `Servico_Dash`):**
  - Montagem de orçamentos com serviços e peças/itens, descontos, data de abertura e aprovação.
- **Clientes, Validações e Utilitários:**
  - Cadastro de clientes com validação de **CPF/CNPJ** (`CPFeCNPJ.dll`) e consulta de endereço por **CEP** (`Correios.CEP.dll`).
- **Relatórios e Impressão (`Reports/`, `ReportViewer`):**
  - Templates `.rdlc` (`FolhaEntrada.rdlc` e `Orcamento.rdlc`) com telas dedicadas de impressão.
- **Autenticação & Auto-Updater:**
  - Tela de login com níveis de acesso (`fLogin`, tabela `Acesso`) e configuração de servidor SQL (`fConnection`).
  - Módulo independente **`Updater`** (`Updater/Updater.csproj`) para verificação remota de atualizações e `SplashScreen`.

---

## 🏗️ Arquitetura e Estrutura

```text
├── CLDB_Script.sql                     # Script de criação do banco CL_DB no SQL Server
├── Sistema_CLI.sln                     # Solution principal
├── Interface_UI/
│   ├── Models/                         # Modelos (OS, Cliente, Equipamento, Serviço, Orçamento, Login)
│   ├── Data_Acess_Layer/               # Camada DAL (SqlClient, Criptografia/Functions, Config)
│   ├── Business_Logic_Layer/           # Regras de negócio (BLL)
│   ├── UI - Dash's/                    # Dashboards principais (Home, Clientes, Serviços, Relatórios, Config)
│   ├── UI - Outros/                    # Login, Conexão, Impressão, Ajuda, Sobre
│   └── Reports/                        # Relatórios RDLC (FolhaEntrada e Orcamento)
└── Updater/Updater/                    # Biblioteca/componente próprio de atualização automática
```

---

## 🧰 Tecnologias

- **Linguagem & Plataforma:** C# / .NET Framework 4.7.2 (Windows Forms)
- **Banco de Dados:** SQL Server (`CLDB_Script.sql`)
- **Relatórios:** Microsoft ReportViewer (`RDLC`)
- **Integrações:** `CPFeCNPJ.dll`, `Correios.CEP.dll`, componente `Updater`

---

## ⚙️ Como Configurar e Executar

1. Execute [`CLDB_Script.sql`](CLDB_Script.sql) no **SQL Server** para criar o banco `CL_DB`.
2. Abra `Sistema_CLI.sln` no Visual Studio.
3. Na primeira execução, configure os dados de conexão com o SQL Server na tela de conexão (`fConnection`) e utilize o usuário inicial cadastrado no script (`Acesso`).
