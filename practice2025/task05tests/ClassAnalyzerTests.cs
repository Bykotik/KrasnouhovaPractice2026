using System;
using System.Linq;
using Xunit;
using task05;

namespace task05tests
{
    public class TestClass
    {
        public int PublicField = 0;
        private string _privateField = "";
        public int Property { get; set; }

        public void Method() { }
    }

    [Serializable]
    public class AttributedClass { }

    public class PlainClass { }

    public class MethodWithParamsClass
    {
        public int Calculate(int x, string y) => 0;
    }

    public class MethodWithoutParamsClass
    {
        public string GetMessage() => "Hello";
    }

    public class ClassAnalyzerTests
    {
        [Fact]
        public void GetPublicMethods_ReturnsCorrectMethods()
        {
            var analyzer = new ClassAnalyzer(typeof(TestClass));
            var methods = analyzer.GetPublicMethods();

            Assert.Contains("Method", methods);
        }

        [Fact]
        public void GetAllFields_IncludesPrivateFields()
        {
            var analyzer = new ClassAnalyzer(typeof(TestClass));
            var fields = analyzer.GetAllFields();

            Assert.Contains("_privateField", fields);
        }

        [Fact]
        public void GetAllFields_IncludesPublicFields()
        {
            var analyzer = new ClassAnalyzer(typeof(TestClass));
            var fields = analyzer.GetAllFields();

            Assert.Contains("PublicField", fields);
        }

        [Fact]
        public void GetProperties_ReturnsPropertyNames()
        {
            var analyzer = new ClassAnalyzer(typeof(TestClass));
            var properties = analyzer.GetProperties();

            Assert.Contains("Property", properties);
        }

        [Fact]
        public void HasAttribute_ReturnsTrueForAttributedClass()
        {
            var analyzer = new ClassAnalyzer(typeof(AttributedClass));

            Assert.True(analyzer.HasAttribute<SerializableAttribute>());
        }

        [Fact]
        public void HasAttribute_ReturnsFalseForPlainClass()
        {
            var analyzer = new ClassAnalyzer(typeof(PlainClass));

            Assert.False(analyzer.HasAttribute<SerializableAttribute>());
        }

        [Fact]
        public void GetMethodParams_ReturnsParametersAndReturnType()
        {
            var analyzer = new ClassAnalyzer(typeof(MethodWithParamsClass));
            var result = analyzer.GetMethodParams("Calculate").ToList();

            Assert.Contains("x", result);
            Assert.Contains("y", result);
            Assert.Contains("return: Int32", result);
        }

        [Fact]
        public void GetMethodParams_WorksForMethodWithoutParameters()
        {
            var analyzer = new ClassAnalyzer(typeof(MethodWithoutParamsClass));
            var result = analyzer.GetMethodParams("GetMessage").ToList();

            Assert.Single(result);
            Assert.Contains("return: String", result);
        }

        [Fact]
        public void GetMethodParams_ReturnsEmptyForNonExistentMethod()
        {
            var analyzer = new ClassAnalyzer(typeof(TestClass));
            var result = analyzer.GetMethodParams("NonExistentMethod");

            Assert.Empty(result);
        }

        [Fact]
        public void GetPublicMethods_DoesNotReturnInheritedMethods()
        {
            var analyzer = new ClassAnalyzer(typeof(TestClass));
            var methods = analyzer.GetPublicMethods();

            Assert.DoesNotContain("ToString", methods);
            Assert.DoesNotContain("Equals", methods);
        }
    }
}