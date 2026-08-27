# Calculadora de CDB - B3

Aplicação full-stack desenvolvida para cálculo de rendimento de CDB (Certificado de Depósito Bancário), estruturada em Arquitetura Limpa (Clean Architecture), .NET 10, Angular e alta cobertura de testes automatizados.

## 🛠 Tecnologias Utilizadas

- **Backend:** .NET 10 (C#), ASP.NET Core Web API, Arquitetura Limpa (Domain, Application, API, Tests)
- **Frontend:** Angular (Standalone Components, Reactive Forms), TypeScript
- **Testes:** xUnit, Coverlet (Backend) / Jasmine, Karma (Frontend)
- **Qualidade de Código:** SonarQube (Clean Code, Análise de Alertas e Métricas)

---

## 📋 Pré-requisitos

Antes de clonar e executar o projeto na sua máquina, certifique-se de ter instalado:

1. **[.NET 10 SDK](https://dotnet.microsoft.com/download)** ou superior.
2. **[Node.js](https://nodejs.org/)** (versão LTS recomendada, que já inclui o npm).
3. **Angular CLI** instalado globalmente (caso não tenha, execute `npm install -g @angular/cli`).

---

## 🚀 Como Executar o Projeto Passo a Passo

Abra o seu terminal de preferência (PowerShell, CMD ou Bash) e siga os passos abaixo.

### 1. Clonar o Repositório e Acessar a Pasta Raiz

```bash
git clone https://github.com/RODRIGO20031112/B3-CDB-CALCULATOR.git

cd B3-CDB-CALCULATOR
```

### 2. Executar o Backend (.NET API)

Navegue até a raiz da solução onde está o arquivo de configuração e execute os comandos do .NET:

Restaurar as dependências e compilar a solução:

```bash
dotnet restore
dotnet build
```

Rodar os testes unitários com relatório de cobertura:

```bash
dotnet test B3.CdbCalculator.Tests/B3.CdbCalculator.Tests.csproj /p:CollectCoverage=true -tl:off
```

Iniciar a API:

```
dotnet run --project B3.CdbCalculator.Api/B3.CdbCalculator.Api.csproj
```

_(A API estará rodando e escutando em http://localhost:5164)_

### 3. Executar o Frontend (Angular)

Abra uma nova aba ou janela do terminal, acesse a pasta do projeto frontend (B3.CdbCalculator.Web) e instale as dependências:

Instalar dependências do Node:

```bash
cd B3.CdbCalculator.Web
npm install
```

Executar os testes automatizados do Front (Opcional):

```bash
npm test -- --watch=false
```

Subir a aplicação web:

```bash
ng serve -o
```

_(O comando -o compila a aplicação e abre automaticamente o navegador em http://localhost:4200 conectada à API)._

### 📂 Estrutura da Solução

- B3.CdbCalculator.Domain: Contém as regras de negócio puras (cálculo financeiro e tabela regressiva de impostos).

- B3.CdbCalculator.Application: Serviços de aplicação e interfaces que orquestram as regras de negócio.

- B3.CdbCalculator.Api: Endpoints da API, Controllers, ViewModels e configurações de CORS/Swagger.

- B3.CdbCalculator.Tests: Testes unitários do backend garantindo alta cobertura de código.

- B3.CdbCalculator.Web: Interface gráfica em Angular interativa integrada aos endpoints de cálculo.
