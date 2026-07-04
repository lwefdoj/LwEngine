namespace LwEngine
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var engine = new Engine(800, 600, "LwEngine")) // 그 Engine.cs에서 만든 클래스 창 띄우기
            {
                engine.Run(); // 실행인가
            }
        }
    }
}

