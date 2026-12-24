
using BiblioXml.Core;

namespace BiblioXml.Tests;

public class Isbn13Tests
{
    [Theory]
    [InlineData("9780306406157")]
    [InlineData("9780679785897")]
    [InlineData("9780132350884")]
    [InlineData("9780596009205")]
    public void IsValid_ValidIsbn_ReturnsTrue(string isbn)
    {
        Assert.True(Isbn13.IsValid(isbn));
    }

    [Theory]
    [InlineData("9781234567890")]
    [InlineData("978030640615")]
    [InlineData("97803064061570")]
    [InlineData("97803064061A7")]
    [InlineData("")]
    public void IsValid_InvalidIsbn_ReturnsFalse(string isbn)
    {
        Assert.False(Isbn13.IsValid(isbn));
    }

    [Fact]
    public void ComputeCheckDigit_Example_ReturnsSeven()
    {
        int result = Isbn13.ComputeCheckDigit("978030640615");

        Assert.Equal(7, result);
    }
}
