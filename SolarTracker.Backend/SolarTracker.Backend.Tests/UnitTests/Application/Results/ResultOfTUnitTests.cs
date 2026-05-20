using SolarTracker.Application.Results;

using SolarTracker.Application.Enums;
namespace SolarTracker.Tests.UnitTests.Application.Results;

public sealed class ResultOfTUnitTests
{
    [Fact]
    public void Success_ShouldReturnValueAndSuccessStatus_WhenCalled()
    {

        Result<string> result = Result<string>.Success("ok");

        Assert.Equal(ResultStatus.Success, result.Status);
        Assert.True(result.IsSuccess);
        Assert.False(result.IsNotFound);
        Assert.Equal("ok", result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void NotFound_ShouldReturnErrorWithoutValue_WhenCalled()
    {

        const string code = "installation-site-not-found";
        const string message = "Installation site 3 was not found.";

        Result<string> result = Result<string>.NotFound(code, message);

        Assert.Equal(ResultStatus.NotFound, result.Status);
        Assert.False(result.IsSuccess);
        Assert.True(result.IsNotFound);
        Assert.Null(result.Value);
        Assert.Equal(new ResultError(code, message), result.Error);
    }

    [Fact]
    public void NotFound_ShouldUseProvidedResultError_WhenCalledWithResultError()
    {

        ResultError error = new("installation-site-not-found", "Installation site 3 was not found.");

        Result<string> result = Result<string>.NotFound(error);

        Assert.Equal(ResultStatus.NotFound, result.Status);
        Assert.Null(result.Value);
        Assert.Equal(error, result.Error);
    }

    [Fact]
    public void Failure_ShouldReturnErrorWithoutValue_WhenCalled()
    {

        const string code = "validation-failed";
        const string message = "The input was invalid.";

        Result<string> result = Result<string>.Failure(code, message);

        Assert.Equal(ResultStatus.Failure, result.Status);
        Assert.False(result.IsSuccess);
        Assert.False(result.IsNotFound);
        Assert.Null(result.Value);
        Assert.Equal(new ResultError(code, message), result.Error);
    }

    [Fact]
    public void Failure_ShouldUseProvidedResultError_WhenCalledWithResultError()
    {

        ResultError error = new("validation-failed", "The input was invalid.");

        Result<string> result = Result<string>.Failure(error);

        Assert.Equal(ResultStatus.Failure, result.Status);
        Assert.Null(result.Value);
        Assert.Equal(error, result.Error);
    }
}
