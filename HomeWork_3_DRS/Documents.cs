using System; // Это для ввода в консоль но для этого кода, это как добавка

namespace HomeWork_3_DRS
{
    // АБСТРАКТНЫЙ РОДИТЕЛЬ: сам по себе не создаётся, служит шаблоном
    public abstract class Document
    {
        public string Author { get; set; } // Свойство "Автор" (есть у всех)

        protected Document(string author) // Конструктор: как давать имя автору при создании
        {
            Author = author; // Запоминаем у автора
        }

        public abstract void Render(); // Абстрактный метод: обязан быть у всех наследников
    }

    // НАСЛЕДНИК ТЕКСТ: берёт всё от Document и добовляет своё
    public class TextDocument : Document
    {
        public string Content { get; set; } // Своё свойство: текст документа

        // Конструктор: принимает автора и текст. Автора отдает наверх родителю (:base)
        public TextDocument(string author, string content) : base(author)
        {
            Content = content; // Запоминаем текст
        }

        public override void Render() // Переопределяем (override) метод под текст
        {
            Console.WriteLine("--------------------");
            Console.WriteLine($"[Текст] Автор: {Author}");
            Console.WriteLine($"Содержимое: {Content}");
        }
    }

    // НАСЛЕДНИК КАРТИНКА: берет всё от Document и добавляет своё
    public class ImageDocument : Document
    {
        public string Resolution { get; set; } // Своё свойство: разрешение (напр. 1920х1080)

        // Конструктор: принимает автора и разрешение. Автора отдает родителю (:base)
        public ImageDocument(string author, string resolution) : base(author)
        {
            Resolution = resolution; // Своё свойство: разрешение (напр. 1920х1080)
        }

        public override void Render() // Переопределяем (override) метод под картинку
        {
            Console.WriteLine("--------------------");
            Console.WriteLine($"[Изображение] Автор: {Author}");
            Console.WriteLine($"Рендеринг изображения с разрешением {Resolution}");
        }
    }
}
