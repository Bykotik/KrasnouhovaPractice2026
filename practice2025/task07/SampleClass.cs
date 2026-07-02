namespace task07
{
    [DisplayName("Пример класса")]
    [Version(1, 0)]
    public class SampleClass
    {
        [DisplayName("Числовое свойство")]
        public int Number { get; set; }

        [DisplayName("Текстовое свойство")]
        public string Text { get; set; }

        [DisplayName("Тестовый метод")]
        public void TestMethod()
        {
        }

        [DisplayName("Метод вычисления")]
        public int Calculate(int x, int y)
        {
            return x + y;
        }

        public void MethodWithoutAttribute()
        {
        }
    }
}