// Importa funcionalidades LINQ (para filtragem de tipos)

using System.Linq;
using System.Reflection;
using NUnit.Framework;

// Permite inspecionar tipos, campos e propriedades em tempo de execução
// Importa o framework de testes NUnit

namespace Sources.Tests
{
    // Classe que agrupa os testes sobre o acoplamento entre menus
    public class TestAcoplamentoMenus
    {
        // Testa se os menus (Start, Pause, GameOver) não se referenciam uns aos outros
        [Test]
        public void Menus_Nao_Devem_Referenciar_Uns_Aos_Outros()
        {
            // Lista com nomes dos menus a verificar
            string[] menuNames = { "StartMenu", "PauseMenu", "GameOverView" };

            // Obtém todos os tipos da assembly atual que correspondem a estes nomes
            var menuTypes = Assembly.GetExecutingAssembly().GetTypes()
                .Where(t => menuNames.Contains(t.Name));

            // Percorre cada tipo de menu
            foreach (var type in menuTypes)
            {
                // Obtém os campos da classe (públicos e privados)
                var fields = type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

                // Verifica se o menu atual referencia outro menu
                foreach (var field in fields)
                {
                    if (menuNames.Any(name => field.FieldType.Name.Contains(name) && field.FieldType.Name != type.Name))
                    {
                        Assert.Fail($"{type.Name} referencia diretamente {field.FieldType.Name}, violando independência entre menus.");
                    }
                }
            }
        }
    }
}