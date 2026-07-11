using System;
using Xunit;
using task14;

namespace task14tests
{
    public class DefiniteIntegralTests
    {
        private readonly Func<double, double> X = (double x) => x;
        private readonly Func<double, double> SIN = (double x) => Math.Sin(x);
        private readonly Func<double, double> CONST = (double x) => 1.0;
        private readonly Func<double, double> X_SQUARE = (double x) => x * x;

        [Fact]
        public void IntegralOfX_FromMinus1To1_ShouldBeZero()
        {
            double result = DefiniteIntegral.Solve(-1, 1, X, 1e-4, 2);
            Assert.Equal(0, result, 1e-4);
        }

        [Fact]
        public void IntegralOfSin_FromMinus1To1_ShouldBeZero()
        {
            double result = DefiniteIntegral.Solve(-1, 1, SIN, 1e-5, 8);
            Assert.Equal(0, result, 1e-4);
        }

        [Fact]
        public void IntegralOfX_From0To5_ShouldBe12_5()
        {
            double result = DefiniteIntegral.Solve(0, 5, X, 1e-6, 8);
            Assert.Equal(12.5, result, 1e-5);
        }



        [Fact]
        public void IntegralOfConst_From0To10_ShouldBe10()
        {
            double result = DefiniteIntegral.Solve(0, 10, CONST, 1e-4, 4);
            Assert.Equal(10, result, 1e-3);
        }

        [Fact]
        public void IntegralOfXSquare_From0To3_ShouldBe9()
        {
            double result = DefiniteIntegral.Solve(0, 3, X_SQUARE, 1e-5, 4);
            Assert.Equal(9, result, 1e-2);
        }

        [Fact]
        public void IntegralOfX_From0To10_WithOneThread()
        {
            double result = DefiniteIntegral.Solve(0, 10, X, 1e-5, 1);
            Assert.Equal(50, result, 1e-3);
        }

        [Fact]
        public void IntegralOfX_From0To10_WithManyThreads()
        {
            double result = DefiniteIntegral.Solve(0, 10, X, 1e-5, 16);
            Assert.Equal(50, result, 1e-3);
        }

        [Fact]
        public void IntegralOfSin_From0ToPi_ShouldBe2()
        {
            double result = DefiniteIntegral.Solve(0, Math.PI, SIN, 1e-5, 4);
            Assert.Equal(2, result, 1e-3);
        }

        [Fact]
        public void Solve_WithNullFunction_ShouldThrow()
        {
            Assert.Throws<ArgumentNullException>(() =>
                DefiniteIntegral.Solve(0, 1, null, 1e-4, 2));
        }

        [Fact]
        public void Solve_WithZeroThreads_ShouldThrow()
        {
            Assert.Throws<ArgumentException>(() =>
                DefiniteIntegral.Solve(0, 1, X, 1e-4, 0));
        }

        [Fact]
        public void Solve_WithNegativeStep_ShouldThrow()
        {
            Assert.Throws<ArgumentException>(() =>
                DefiniteIntegral.Solve(0, 1, X, -1e-4, 2));
        }

        [Fact]
        public void Integral_SameResultWithDifferentThreadCounts()
        {
            double result1 = DefiniteIntegral.Solve(0, 5, X, 1e-4, 2);
            double result2 = DefiniteIntegral.Solve(0, 5, X, 1e-4, 4);
            double result3 = DefiniteIntegral.Solve(0, 5, X, 1e-4, 8);

            Assert.Equal(result1, result2, 1e-2);
            Assert.Equal(result2, result3, 1e-2);
        }
    }
}