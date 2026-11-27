using System; // Это для вывода текста но для этого, кода это как добавка
using System.Collections.Generic; //А это для работы со списками (List) но для этого, кода это как добавка

namespace HomeWork_3_DRS
{
    class Program // Класс программы
    {
        static void Main(string[] args) // Точка старта, отсюда всё запускается
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // // Включаем русский язык в консоли

            // ПОЛИМОРФИЗМ: Список под общим типом Document. Сюда можно класть и тексты, и картинки
            List<Document> documents = new List<Document>();

            // Добавляем разные объекты в одну кучу
            documents.Add(new TextDocument("Лев Тостой", "Все счасливые семьи..."));
            documents.Add(new ImageDocument("Иван Шишкин", "3558x2180"));
            documents.Add(new TextDocument("Михаил Булгаков", "В белом плаще..."));

            Console.WriteLine("--- Рендеринг документов ---");
            Console.WriteLine("Начинаю рендеринг...");

            // Перебираем всё по очереди
            foreach (Document doc in documents)
            {
                // МАГИЯ ПОЛИМОРФИЗМА: Переменная doc одна, но если внутри текст —
                // сработает текстовый Render(), если картинка — сработает картиночный.
                doc.Render();
            }

            Console.WriteLine("--------------------");
            Console.ReadLine(); // Чтобы консоль не закрылась сразу
        }
    }
}
