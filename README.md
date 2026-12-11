# Projeto de Serialização em .NET

Este projeto é um exemplo simples de **serialização e deserialização de objetos em JSON** usando C# e a biblioteca `Newtonsoft.Json`.

Este código é um exemplo com minhas alterações da **Formação .NET Developer da DIO**.

## O que o programa faz

1. Cria duas vendas em memória.
2. Converte a lista de vendas para JSON.
3. Salva o resultado no arquivo `files/vendas.json`.
4. Lê o arquivo JSON novamente.
5. Converte o JSON de volta para uma lista de objetos `Venda`.
6. Exibe os dados das vendas no terminal.

## Estrutura do projeto

- `Program.cs`: contém o fluxo principal do programa.
- `models/Venda.cs`: define a classe que representa uma venda.
- `files/vendas.json`: arquivo JSON gerado pelo programa.
- `serializacao.csproj`: configuração do projeto e dependência do `Newtonsoft.Json`.

## Modelo `Venda`

Cada venda possui:

- `Id`: identificador da venda.
- `Produto`: nome do produto.
- `Preco`: preço da venda.
- `DataVenda`: data e hora da venda.

A propriedade `Produto` é gravada no JSON com o nome `Nome_Produto`, graças ao atributo:

```csharp
[JsonProperty("Nome_Produto")]
```

Exemplo de conteúdo gerado:

```json
[
  {
    "Id": 1,
    "Nome_Produto": "Material de escritorio",
    "Preco": 25.00,
    "DataVenda": "2026-12-11T15:30:32.5011557-03:00"
  }
]
```

## Pré-requisitos

- .NET SDK compatível com o framework `net11.0`.

## Como executar

No terminal, dentro da pasta do projeto, execute:

```bash
dotnet run
```

O programa imprime o JSON serializado e, em seguida, mostra no terminal os dados das vendas deserializadas.

## Observação

Ao executar o programa, o arquivo `files/vendas.json` é sobrescrito com os novos dados gerados.
