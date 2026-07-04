using Xunit;
using task11;

namespace task11tests
{
    public class CalculatorTests
    {
        private ICalculator CreateCalculator()
        {
            return CalculatorGenerator.CreateCalculator();
        }

        [Fact]
        public void Add_ShouldReturnSum()
        {
            var calc = CreateCalculator();
            Assert.Equal(5, calc.Add(2, 3));
        }

        [Fact]
        public void Add_ShouldHandleNegativeNumbers()
        {
            var calc = CreateCalculator();
            Assert.Equal(-1, calc.Add(2, -3));
        }

        [Fact]
        public void Minus_ShouldReturnDifference()
        {
            var calc = CreateCalculator();
            Assert.Equal(7, calc.Minus(10, 3));
        }

        [Fact]
        public void Minus_ShouldHandleNegativeResult()
        {
            var calc = CreateCalculator();
            Assert.Equal(-5, calc.Minus(2, 7));
        }

        [Fact]
        public void Mul_ShouldReturnProduct()
        {
            var calc = CreateCalculator();
            Assert.Equal(12, calc.Mul(3, 4));
        }

        [Fact]
        public void Mul_ShouldHandleZero()
        {
            var calc = CreateCalculator();
            Assert.Equal(0, calc.Mul(5, 0));
        }

        [Fact]
        public void Div_ShouldReturnQuotient()
        {
            var calc = CreateCalculator();
            Assert.Equal(3, calc.Div(15, 5));
        }

        [Fact]
        public void Div_ShouldHandleIntegerDivision()
        {
            var calc = CreateCalculator();
            Assert.Equal(2, calc.Div(7, 3));
        }

        [Fact]
        public void Calculator_IsInstanceOfICalculator()
        {
            var calc = CreateCalculator();
            Assert.IsAssignableFrom<ICalculator>(calc);
        }

        [Fact]
        public void Calculator_TypeNameIsCalculator()
        {
            var calc = CreateCalculator();
            Assert.Equal("Calculator", calc.GetType().Name);
        }
    }
}