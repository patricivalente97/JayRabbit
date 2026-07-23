// Importa funcionalidades LINQ (para filtragem de tipos)

using System.Linq;
using System.Reflection;
using NUnit.Framework;

// Permite inspecionar tipos, campos e propriedades em tempo de execução
// Importa o framework de testes NUnit

namespace Sources.Tests
{
    // Classe que agrupa os testes relacionados com a separação MVC
    public class TestSeparacaoMVC
    {
        // Testa se os controllers não referenciam diretamente nenhuma view
        [Test]
        public void Controller_Nao_Deve_Referenciar_Views()
        {
            // Vai buscar todos os tipos da assembly atual cujo nome termina em "Controller"
            var controllerTypes = Assembly.GetExecutingAssembly().GetTypes()
                .Where(t => t.Name.EndsWith("Controller"));

            // Percorre cada tipo de controller encontrado
            foreach (var type in controllerTypes)
            {
                // Obtém todos os campos (públicos e privados) da classe
                var fields = type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                
                // Percorre os campos à procura de dependências diretas a views
                foreach (var field in fields)
                {
                    // Se o tipo do campo termina em "View", falha o teste
                    if (field.FieldType.Name.EndsWith("View"))
                    {
                        Assert.Fail($"{type.Name} referencia diretamente a view: {field.FieldType.Name}");
                    }
                }
            }
        }

        // Testa se as views não referenciam diretamente model
        [Test]
        public void View_Nao_Deve_Ter_Logica_Model()
        {
            // Vai buscar todos os tipos cujo nome termina em "View"
            var viewTypes = Assembly.GetExecutingAssembly().GetTypes()
                .Where(t => t.Name.EndsWith("View"));

            // Percorre cada tipo de view
            foreach (var type in viewTypes)
            {
                // Obtém os campos da classe (privados e públicos)
                var fields = type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                
                // Verifica se algum campo é do tipo Model
                foreach (var field in fields)
                {
                    // Se o tipo do campo termina em "Model", falha o teste
                    if (field.FieldType.Name.EndsWith("Model"))
                    {
                        Assert.Fail($"{type.Name} referencia diretamente o model: {field.FieldType.Name}");
                    }
                }
            }
        }

        // Testa se os modelos não referenciam diretamente views
        [Test]
        public void Model_Nao_Deve_Conhecer_View()
        {
            // Vai buscar todos os tipos cujo nome termina em "Model"
            var modelTypes = Assembly.GetExecutingAssembly().GetTypes()
                .Where(t => t.Name.EndsWith("Model"));

            // Percorre cada tipo de model
            foreach (var type in modelTypes)
            {
                // Obtém os campos do tipo (privados e públicos)
                var fields = type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                
                // Verifica se algum campo é uma View
                foreach (var field in fields)
                {
                    // Se o tipo do campo termina em "View", falha o teste
                    if (field.FieldType.Name.EndsWith("View"))
                    {
                        Assert.Fail($"{type.Name} referencia diretamente a view: {field.FieldType.Name}");
                    }
                }
            }
        }
    }
}