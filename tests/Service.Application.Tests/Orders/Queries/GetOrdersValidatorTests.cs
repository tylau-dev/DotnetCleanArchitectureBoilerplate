using FluentValidation.TestHelper;
using Service.Application.Orders.Queries;

namespace Service.Application.Tests.Orders.Queries;

public sealed class GetOrdersValidatorTests
{
    private readonly GetOrdersValidator validator = new();

    [Fact]
    public void Should_Pass_When_ValidQuery()
    {
        var result = validator.TestValidate(new GetOrdersQuery(1, 10));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Fail_When_PageIsZero()
    {
        var result = validator.TestValidate(new GetOrdersQuery(0, 10));

        result.ShouldHaveValidationErrorFor(q => q.Page);
    }

    [Fact]
    public void Should_Fail_When_PageSizeIsZero()
    {
        var result = validator.TestValidate(new GetOrdersQuery(1, 0));

        result.ShouldHaveValidationErrorFor(q => q.PageSize);
    }

    [Fact]
    public void Should_Fail_When_PageSizeExceedsMaximum()
    {
        var result = validator.TestValidate(new GetOrdersQuery(1, 101));

        result.ShouldHaveValidationErrorFor(q => q.PageSize);
    }
}
