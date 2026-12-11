using serializacao.models;
using Newtonsoft.Json;


//-------------SERIALIZAÇÃO DE OBJETOS EM JSON-----------------
DateTime dataAtual = DateTime.Now;

List<Venda> listaVendas = new List<Venda>();

Venda v1 = new Venda(1, "Material de escritorio", 25.00m, dataAtual);
Venda v2 = new Venda(2, "Notebook", 1500.00m, dataAtual);

listaVendas.Add(v1);
listaVendas.Add(v2);

string serializado = JsonConvert.SerializeObject(listaVendas, Formatting.Indented);

File.WriteAllText("files/vendas.json", serializado);

Console.WriteLine(serializado);

//-------------DESERIALIZAÇÃO DE JSON EM OBJETOS-----------------
string conteudoArquivo = File.ReadAllText("files/vendas.json");

List<Venda> listaVendasDeserializada = JsonConvert.DeserializeObject<List<Venda>>(conteudoArquivo);

foreach(Venda venda in listaVendasDeserializada)
{
    Console.WriteLine($"Id: {venda.Id} - Produto: {venda.Produto} - Preço: {venda.Preco} - Data da Venda: {venda.DataVenda.ToString("dd/MM/yyyy HH:mm:ss")}");
}