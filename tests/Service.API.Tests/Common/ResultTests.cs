using Microsoft.AspNetCore.Http;
using Service.API.Common.Models;

namespace Service.API.Tests.Common;

public sealed class ResultTests
{
    [Fact]
    public void Ok_Should_SetSuccessAndData_When_NoStatusCodeProvided()
    {
        var result = Result<string>.Ok("payload");

        Assert.True(result.Success);
        Assert.Equal("payload", result.Data);
        Assert.Empty(result.Errors);
        Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
    }

    [Fact]
    public void Ok_Should_UseProvidedStatusCode_When_StatusCodeSpecified()
    {
        var result = Result<Guid>.Ok(Guid.NewGuid(), StatusCodes.Status201Created);

        Assert.True(result.Success);
        Assert.Equal(StatusCodes.Status201Created, result.StatusCode);
    }

    [Fact]
    public void Failure_Should_SetSuccessFalseAndErrors()
    {
        var result = Result<string?>.Failure(["not found"], StatusCodes.Status404NotFound);

        Assert.False(result.Success);
        Assert.Null(result.Data);
        Assert.Equal(["not found"], result.Errors);
        Assert.Equal(StatusCodes.Status404NotFound, result.StatusCode);
    }
}
