using NUnit.Framework;
using System.Reflection.Emit;

[TestFixture]
public class TreeBuilderTests
{
    [Test]
    public void BuildTree_PreservesNesting()
    {
        string[] lines = {
            "A",
            "BEGIN B",
            "BEGIN C",
            "END",
            "BEGIN D",
            "END",
            "END",
            "BEGIN E",
            "END"
        };

        var tree = TreeBuilder.Build(lines);

        Assert.That(tree.Children[0].Name, Is.EqualTo("B"));
        Assert.That(tree.Children[0].Children[0].Name, Is.EqualTo("C"));
        Assert.That(tree.Children[0].Children[1].Name, Is.EqualTo("D"));
        Assert.That(tree.Children[1].Name, Is.EqualTo("E"));
    }
}