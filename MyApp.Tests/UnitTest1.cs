using Xunit;
using System;
using System.Collections.Generic;

namespace MyApp.Tests;

public class UnitTest1
{
    [Fact]
    public void Test1() => Assert.True(true);

    [Fact]
    public void Test2() => Assert.Equal(2, 1 + 1);

    [Fact]
    public void Test3() => Assert.NotNull(new object());

    [Fact]
    public void Test4() => Assert.Contains(2, new List<int>{1,2,3});

    [Fact]
    public void Test5() => Assert.False(false);

    [Fact]
    public void Test6() => Assert.Equal("hello","hello");

    [Fact]
    public void Test7() => Assert.True(10 > 5);

    [Fact]
    public void Test8() => Assert.NotEmpty(new List<int>{1});

    [Fact]
    public void Test9() => Assert.Equal(4, 2 * 2);

    [Fact]
    public void Test10() => Assert.True(DateTime.Now.Year > 2000);
}