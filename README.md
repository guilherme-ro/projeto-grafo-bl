# 🌐 Rede Social & Sistema de Recomendações/Conexões com Grafos (C# .NET 8 & Blazor)

Projeto full-stack desenvolvido 100% em **C# (.NET 8)** e **Blazor Web App (Interactive Server)** para fins de estudo e prática de **Estruturas de Dados (Grafos)**, **Programação Reativa no Servidor (SignalR)**, **Injeção de Dependência** e **Renderização Interativa em SVG sem JavaScript**.

A aplicação simula uma rede social onde os usuários são representados como **vértices (nós)** e suas conexões/amizades como **arestas**, permitindo adicionar/remover pessoas, criar conexões, obter recomendações de amigos (2º grau) e calcular graus de separação (menor caminho) utilizando o algoritmo **BFS (*Breadth-First Search* / Busca em Largura)**.

---

## 📋 Índice

1. [Arquitetura e Estrutura de Pastas](#-arquitetura-e-estrutura-de-pastas)
2. [Conceitos de Estrutura de Dados Aplicados](#-conceitos-de-estrutura-de-dados-aplicados)
3. [Como Compilar e Executar o Projeto](#-como-compilar-e-executar-o-projeto)
4. [Funcionamento do Blazor Interactive Server](#-funcionamento-do-blazor-interactive-server)
5. [Próximos Passos (Ideias de Evolução)](#-próximos-passos-ideias-de-evolução)

---

## 📁 Arquitetura e Estrutura de Pastas

O projeto segue a estrutura padrão do **Blazor Web App (.NET 8)**, separando a estrutura de dados pura, o gerenciamento de estado em memória e os componentes Razor interativos:

```text
projeto_grafos_bl/
├── Structures/
│   └── Graph.cs                 # Implementação genérica da estrutura de dados Grafo<T>
├── Services/
│   └── NetworkGraphService.cs   # Serviço Singleton que mantém o grafo em memória (Thread-Safe)
├── Components/
│   ├── Pages/
│   │   └── Home.razor           # Componente principal: Interface + SVG interativo + Lógica C#
│   ├── App.razor                # Documento HTML raiz, Tailwind CSS e modo InteractiveServer
│   └── Routes.razor             # Configuração de roteamento dos componentes Blazor
├── Program.cs                   # Configuração do pipeline ASP.NET Core, SignalR e DI
└── projeto_grafos_bl.csproj      # Arquivo de projeto e dependências do .NET 8
```

---

## 🧠 Conceitos de Estrutura de Dados Aplicados

* **Lista de Adjacência (`Dictionary<T, HashSet<T>>`):**
  Cada vértice (`T`) é armazenado como uma chave no dicionário apontando para um conjunto (`HashSet<T>`) de vizinhos. Isso garante tempo médio de inserção e busca em $O(1)$ e impede automaticamente conexões duplicadas.
* **Grafo Não-Direcionado:**
  Ao conectar dois usuários (`Alice` e `Bob`), a aresta é registrada em ambos os sentidos (`Alice <-> Bob`).
* **Busca em Largura (BFS - `FindShortestPath`):**
  Explora o grafo em camadas utilizando uma fila (`Queue<T>`) e um conjunto de visitados (`HashSet<T>`), garantindo o encontro do trajeto com o menor número de saltos (graus de separação) entre dois usuários.
* **Sistema de Recomendações (`RecommendConnections`):**
  Percorre os vizinhos de 2º grau ("amigos de amigos") filtrando o próprio usuário e suas conexões diretas já existentes para sugerir novas pessoas na rede.

---

## ⚙️ Como Compilar e Executar o Projeto

### Pré-requisitos

* [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado na máquina.
* Terminal (PowerShell, Bash, Zsh ou terminal integrado do VS Code / Visual Studio).

### 1. Clonar o repositório e acessar a pasta

```bash
git clone <URL_DO_SEU_REPOSITORIO>
cd projeto_grafos_bl
```

### 2. Restaurar dependências e compilar o código

Para verificar se não há erros de sintaxe/tipagem e gerar os binários do projeto:

```bash
dotnet restore
dotnet build
```

*(Para gerar uma compilação otimizada para produção, utilize `dotnet build -c Release`).*

### 3. Executar a aplicação

Inicie o servidor web embutido (Kestrel):

```bash
dotnet run
```

*(Opcional — modo watch para recompilar e atualizar o navegador automaticamente ao salvar alterações):*

```bash
dotnet watch run
```

### 4. Acessar no navegador

Após executar `dotnet run`, abra no navegador o endereço local exibido no terminal (por exemplo, `http://localhost:5042` ou `https://localhost:7042`).

---

## 🖥️ Funcionamento do Blazor Interactive Server

Diferente de abordagens tradicionais que exigem escrever código JavaScript para manipular o DOM ou o SVG, neste projeto **100% da interatividade é executada em C#**:

1. **Comunicação em Tempo Real via SignalR (`@rendermode="InteractiveServer"`):**
   As ações do usuário na tela (cliques em botões, seleção em `<select>`, digitação e eventos de ponteiro) são enviadas ao servidor por meio de uma conexão WebSocket persistente, atualizando apenas as diferenças necessárias na interface.
2. **Persistência em Memória (`Singleton`):**
   O `NetworkGraphService` é registrado via `builder.Services.AddSingleton<NetworkGraphService>()` no `Program.cs`, mantendo os vértices e arestas salvos enquanto a aplicação estiver em execução.
3. **SVG Interativo com Drag & Drop em C# (`Home.razor`):**
   * Os vértices (círculos azul escuro `#0A2540` com fundo branco) e as arestas são renderizados diretamente por laços `@foreach` dentro da tag `<svg>`.
   * Os eventos `@onpointerdown`, `@onpointermove` e `@onpointerup` atualizam as coordenadas `(X, Y)` no dicionário `_positions` em C#, permitindo arrastar qualquer nó livremente pela tela.

---

## 🚀 Próximos Passos (Ideias de Evolução)

* [ ] Adicionar layout automático baseado em forças (*Force-Directed Graph*) em C# para evitar sobreposição de nós.
* [ ] Persistir os dados do grafo em banco de dados utilizando **Entity Framework Core** (SQLite ou PostgreSQL).
* [ ] Implementar **Grafo Ponderado** com pesos nas conexões e cálculo de rota mínima via **Algoritmo de Dijkstra**.
