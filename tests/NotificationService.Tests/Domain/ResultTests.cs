using NotificationService.Application.Common;

namespace NotificationService.Tests.Domain;

public class ResultTests
{
    [Fact]
    public void Ok_SetsIsSuccessTrue()
    {
        var result = Result.Ok();

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public void Ok_HasNullError()
    {
        var result = Result.Ok();

        result.Error.Should().BeNull();
    }

    [Fact]
    public void Fail_SetsIsSuccessFalse()
    {
        var result = Result.Fail("something went wrong");

        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public void Fail_SetsErrorMessage()
    {
        var result = Result.Fail("something went wrong");

        result.Error.Should().Be("something went wrong");
    }
}
