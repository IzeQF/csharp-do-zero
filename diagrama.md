# 📊 Diagrama do Projeto dia1-csharp

## 🗂️ Diagrama de Classes (UML)

```mermaid
classDiagram

    class Usuario {
        +string Nome
        +string Email
        +bool Ativo
        +Usuario(nome, email)
        +Apresentar() void
        +EmailValido() bool
    }

    class Produto {
        +string Nome
        +decimal Preco 🔒
        +Produto(nome, preco)
        +AplicarDesconto(percentual) void
    }

    class Program {
        <<entry point>>
        main()
    }

    Program --> Usuario : cria e usa
    Program --> Produto : cria e usa
```

> 🔒 `Preco` tem setter **privado** — só pode ser alterado pelo método `AplicarDesconto()` dentro da própria classe.

---

## 🔄 Fluxo de Execução (Program.cs)

```mermaid
flowchart TD
    A([▶ Início]) --> B

    subgraph USUARIO ["👤 Bloco Usuario"]
        B["new Usuario(Izequias, iz@email.com)\nAtivo = true por padrão"] --> C
        C["usuario.Apresentar()\n→ imprime nome, e-mail e status"] --> D
        D["usuario.EmailValido()\n→ verifica se Email contém '@'\n→ retorna true"] --> E
        E["Console.WriteLine\n→ exibe: Email válido: True"]
    end

    E --> F

    subgraph PRODUTO ["📦 Bloco Produto"]
        F["new Produto(Teclado, 350.00m)\nPreco = 350.00"] --> G
        G["produto.AplicarDesconto(10)\n→ 350 - (350 × 10 / 100) = 315"] --> H
        H["Console.WriteLine\n→ exibe: Teclado com desconto: R$ 315"]
    end

    H --> Z([⏹ Fim])
```

---

## 🏗️ Estrutura de Encapsulamento

```mermaid
flowchart LR
    subgraph EXT ["Código Externo (Program.cs)"]
        P1["usuario.Nome ✅"]
        P2["usuario.Email ✅"]
        P3["produto.Preco → leitura ✅"]
        P4["produto.Preco → escrita direta ❌"]
    end

    subgraph INT ["Dentro da classe Produto"]
        M["AplicarDesconto()\n→ pode alterar Preco ✅"]
    end

    P4 -. bloqueado pelo\nprivate set .-> INT
    M --> INT
```

---

## 📐 Conceitos Aplicados

| Conceito | Onde aparece | Descrição |
|---|---|---|
| **Classe** | `Usuario`, `Produto` | Molde para criar objetos |
| **Objeto** | `usuario`, `produto` | Instância criada com `new` |
| **Construtor** | `Usuario(nome, email)` | Inicializa o objeto ao criar |
| **Propriedade** | `Nome`, `Email`, `Preco` | Dado armazenado no objeto |
| **Encapsulamento** | `private set` em `Preco` | Protege o dado de acesso externo |
| **Método** | `Apresentar()`, `AplicarDesconto()` | Comportamento/ação do objeto |
| **Tipo decimal** | `350.00m` | Sufixo `m` = decimal (preciso p/ dinheiro) |
| **Interpolação** | `$"texto {variavel}"` | Insere valor de variável na string |
