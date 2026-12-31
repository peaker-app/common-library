using Common.Application.Pagination;
using FluentAssertions;
using Xunit;

namespace Common.Application.UnitTests.Pagination;

public sealed class PageRequestTests
{
    [Theory]
    [InlineData(1, 20, 0)]
    [InlineData(3, 20, 40)]
    [InlineData(999_999_999, 20, int.MaxValue)]
    [InlineData(int.MaxValue, 100, int.MaxValue)]
    public void Skip_ForAnyValidPage_NeverOverflows(int page, int size, int expected) =>
        new PageRequest(page, size).Skip.Should().Be(expected);
}
