# Calculadora de CDB - B3

Aplicação full-stack desenvolvida para cálculo de rendimento de CDB (Certificado de Depósito Bancário), estruturada em Arquitetura Limpa (Clean Architecture), .NET 10, Angular e alta cobertura de testes automatizados.

## 🛠 Tecnologias Utilizadas

- **Backend:** .NET 10 (C#), ASP.NET Core Web API, Arquitetura Limpa (Domain, Application, API, Tests)
- **Frontend:** Angular 18 (Standalone Components, Reactive Forms), TypeScript
- **Testes:** xUnit, Coverlet (Backend) / Jasmine, Karma (Frontend)
- **Qualidade de Código:** SonarQube (Clean Code, Análise de Alertas e Métricas)

---

## 🏛 Arquitetura e Justificativa de Escolhas

O projeto foi desenhado utilizando os princípios de **Clean Architecture (Arquitetura Limpa)** e **Domain-Driven Design (DDD)**. A principal justificativa para essa escolha é a **separação de responsabilidades**:

1. **Domain:** O coração da aplicação. Contém apenas regras matemáticas financeiras e tabelas de impostos (`CdbCalculatorRule`). Não conhece o banco de dados, nem a web. Isso garante que a regra de negócio do CDB possa ser testada com 100% de precisão de forma isolada, rápida e sem dependência de frameworks externos.
2. **Application:** Orquestra o fluxo de dados. Valida as entradas do usuário e chama as regras de domínio. Caso o input seja inválido, interrompe o fluxo imediatamente, protegendo o domínio de dados inconsistentes.
3. **API (Presentation):** Focada exclusivamente em receber requisições HTTP, gerenciar tokens de cancelamento (`CancellationToken`) para economizar recursos do servidor em caso de interrupção, e devolver respostas formatadas.
4. **Frontend (Angular 18):** Escolhido pela tipagem forte com TypeScript e pela abordagem de _Standalone Components_, que reduz o _boilerplate_ (arquivos modulares excessivos) e melhora a performance de carregamento da aplicação.

Essa estrutura garante um código altamente testável, manutenível e preparado para escalar caso novas regras de investimento sejam adicionadas no futuro.

---

## 🔄 Fluxo de Execução End-to-End

Para entender como a aplicação funciona de ponta a ponta, este é o fluxo completo de uma interação do usuário:

1. **Interação do Usuário (UI):** O usuário preenche os campos "Valor Inicial" e "Prazo (meses)" no formulário web. O Angular (via _Reactive Forms_) faz a primeira validação visual, impedindo o envio de valores negativos ou meses zerados.
2. **Requisição HTTP (Frontend -> Backend):** Ao clicar em "Calcular", o serviço Angular (`CdbService`) dispara uma requisição HTTP POST assíncrona para a API .NET, enviando os dados em formato JSON.
3. **Recepção e Roteamento (API):** O `CdbController` intercepta a requisição HTTP. Ele extrai os dados do _body_, vincula o `CancellationToken` (para resiliência) e os repassa para a camada de _Application_.
4. **Validação de Negócio (Application):** O `CdbCalculationService` recebe os dados e faz a validação de guarda (garantindo na segurança do backend que meses > 1 e valor > 0). Estando tudo certo, ele aciona a camada de _Domain_.
5. **Processamento Matemático (Domain):** A classe estática e pura `CdbCalculatorRule` assume o controle. Ela aplica a fórmula de juros compostos iterando mês a mês (usando as taxas de CDI e TB), calcula o lucro, identifica a faixa de imposto regressivo (22,5% a 15%) e subtrai o valor do imposto.
6. **Resposta da API (Backend -> Frontend):** O domínio devolve o DTO `InvestmentResult` para a Application, que o repassa ao Controller. O Controller empacota o resultado num HTTP 200 OK e o envia de volta ao navegador.
7. **Exibição do Resultado (UI):** O Angular recebe a resposta da API de forma reativa, atualiza o estado do componente através do `ChangeDetectorRef`, e exibe o valor Bruto e Líquido formatados em moeda na tela do usuário.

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
