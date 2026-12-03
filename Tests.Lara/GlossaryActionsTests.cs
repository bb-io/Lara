using Apps.Lara.Actions;
using Tests.Lara.Base;

namespace Tests.Lara;

[TestClass]
public class GlossaryActionsTests : TestBase
{
    private GlossaryActions Actions => new(InvocationContext, FileManager);
    
    [TestMethod]
    public async Task SearchGlossaries_ReturnsGlossaries()
    {
        // Arrange
        

        // Act
        var result = await Actions.SearchGlossaries();

        // Assert
        PrintJsonResult(result.Glossaries);
        Assert.IsNotNull(result);
    }
}