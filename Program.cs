/*     Задача на узагальнення:
 *     (редагування умови здійснено з релігійних міркувань)
 * 
 *     Створіть generic клас PropagandaHandbook<T>, де T — тип політичного
 * гасла, що реалізує інтерфейс IPropaganda з методами Spread() - поширити 
 * гасло та GetImpactPower() - отримати рівень впливовості.
 *     Застосуйте комбіновані constraints: where T : IPropaganda, new(), 
 * IComparable<T> для сортування гасел за силою впливу, і додайте метод 
 * LearnSlogan(), що додає нові гасла з перевіркою на унікальність через 
 * IComparable.
 *     У Main() створіть PropagandaHandbook з вигаданими пропагандистськими 
 * гаслами (класи PatrioticCall та UnityMessage, обидва з IPropaganda), або 
 * натхненими реальними політичними кампаніями. Вивчіть 5 гасел, відсортуйте 
 * та симулюйте поширення найсильнішого, виводячи ефекти. Додайте умовні 
 * constraints через where T : class для "токсичних" гасел (з додатковим 
 * інтерфейсом IToxicPropaganda), і метод InvokeRitual(), що комбінує гасла 
 * лише якщо всі T задовольняють IToxicPropaganda, інакше кидає виняток. 
 * Тестуйте з мішаними типами в окремій PropagandaHandbook<MixedSlogan>.
 */


using System;
using System.Collections.Generic;  // SortedSet<T>

namespace Make_It_Great_Again
{
    // Інтерфейс для будь-якого політичного гасла
    public interface IPropaganda
    {
        string Message { get; }  // текст гасла - для виводу та перевірки
        void Spread();           // метод поширення гасла в масах
        int GetImpactPower();    // повертає рівень впливовості
    }


    // Маркерний інтерфейс для "токсичних" гасел (маніпуляція, розкол тощо)
    public interface IToxicPropaganda { }


    // Приклад "звичайного" патріотичного гасла
    public class PatrioticCall(string message, int power)
        : IPropaganda, IComparable<PatrioticCall>
    {
        // Конструктор за замовчуванням — використовується завдяки
        // constraint new()
        public PatrioticCall() : this("Make America Great Again!", 99) { }

        public string Message { get; init; } = message;
        public int Power { get; init; } = power;

        public void Spread()
        {
            Console.Write("Патріотичне гасло поширено: ");
            Console.WriteLine($"\"{Message}\" - посилено патріотичні почуття!");
        }
        public int GetImpactPower() { return Power; }

        // Порівняння за силою впливу — потрібне для SortedSet та сортування
        public int CompareTo(PatrioticCall? other)
        {
            if (other == null) return 1;
            return Power.CompareTo(other.Power);
        }
    }


    // Приклад "звичайного" гасла єднання
    public class UnityMessage(string message, int power)
        : IPropaganda, IComparable<UnityMessage>
    {
        public UnityMessage() : this("Fight! Fight! Fight!", 99) { }

        public string Message { get; init; } = message;
        public int Power { get; init; } = power;

        public void Spread()
        {
            Console.Write("Гасло єднання поширено: ");
            Console.WriteLine($"\"{Message}\" - згуртовано нарід!");
        }
        public int GetImpactPower() { return Power; }
        public int CompareTo(UnityMessage? other)
        {
            if (other == null) return 1;
            return Power.CompareTo(other.Power);
        }
    }


    // Приклад "токсичного" гасла
    public class ToxicSlogan(string message, int power)
        : IPropaganda, IToxicPropaganda, IComparable<ToxicSlogan>
    {
        public ToxicSlogan() : this("Donald Trump is a threat to our " +
            "democracy and fundamental freedoms", 98)
        { }

        public string Message { get; init; } = message;
        public int Power { get; init; } = power;

        public void Spread()
        {
            Console.Write("Токсичне гасло поширено: ");
            Console.WriteLine($"\"{Message}\" - викликано страх і розбрат!");
        }
        public int GetImpactPower() { return Power; }
        public int CompareTo(ToxicSlogan? other)
        {
            if (other == null) return 1;
            return Power.CompareTo(other.Power);
        }
    }


    // Базовий клас для тестування змішаних типів гасел.
    // Має поле IsToxic, але НЕ реалізує інтерфейс IToxicPropaganda —
    // це важливо для демонстрації обмежень!
    public class MixedSlogan(string message, int power, bool isToxic = false)
        : IPropaganda, IComparable<MixedSlogan>
    {
        public MixedSlogan() : this("We're not going back", 95) { }

        public string Message { get; init; } = message;
        public int Power { get; init; } = power;
        public bool IsToxic { get; init; } = isToxic;  // лише логічна мітка,
                                                       // не інтерфейс!

        public void Spread()
        {
            Console.Write("Гасло мішаного типу поширено: ");
            Console.WriteLine($"\"{Message}\".");
        }
        public int GetImpactPower() { return Power; }
        public int CompareTo(MixedSlogan? other)
        {
            if (other == null) return 1;
            return Power.CompareTo(other.Power);
        }
    }


    // Головний generic клас — "методичка пропаганди"!
    // Обмеження (constraints):
    // - class          — T має бути посилальним типом
    // - IPropaganda    — кожен елемент має реалізовувати базовий інтерфейс
    // - IComparable<T> — елементи можна порівнювати між собою (для сортування)
    // - new()          — має бути public конструктор без параметрів
    // https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/generics/constraints-on-type-parameters
    public class PropagandaHandbook<T> where T : class, IPropaganda,
        IComparable<T>, new()
    {
        // Замість List<T> — SortedSet<T>
        private readonly SortedSet<T> _slogans = [];
        // SortedSet автоматично тримає елементи відсортованими за
        // IComparable<T> і не дозволяє дублікатів (порівняння через CompareTo)
        // https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.sortedset-1

        // Додавання гасла з перевіркою унікальності (тобто за силою впливу,
        // про порівняння за текстом начебто в умові не сказано)
        public void LearnSlogan(T slogan)
        {
            // Add повертає false, якщо елемент вже є
            if (!_slogans.Add(slogan))
            {
                Console.Write("Увага! Гасло з такою ж силою впливу ");
                Console.Write($"{slogan.GetImpactPower()} вже є в методичці");
                Console.Write($" - рівносильне гасло \"{slogan.Message}\"");
                Console.WriteLine(" відхилено.");
                return;
            }
            Console.Write($"Вивчено нове гасло \"{slogan.Message}\" ");
            Console.WriteLine($"(сила {slogan.GetImpactPower()}).");
        }

        // Сортування більше не потрібне — колекція завжди відсортована!
        // public void SortByImpact() { _slogans.Sort(); }

        // Демонстрація використання constraint new() — створюємо
        // об'єкт за замовчуванням
        // https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/new-constraint
        public T GenerateDefaultSlogan()
        {
            T defaultSlogan = new();
            Console.Write("Згенеровано стандартне гасло ");
            Console.Write($"\"{defaultSlogan.Message}\" ");
            Console.WriteLine($"(сила {defaultSlogan.GetImpactPower()}).");
            return defaultSlogan;
        }

        // Поширює найвпливовіше гасло (завдяки SortedSet — це _slogans.Max)
        public void SpreadMostPowerful()
        {
            if (_slogans.Count == 0)
            {
                Console.WriteLine("Handbook порожній - нічого поширювати");
                return;
            }

            var strongest = _slogans.Max;  // O(1) доступ до максимуму
            strongest!.Spread();
            if (strongest is not IToxicPropaganda)
            {
                Console.WriteLine("Найпотужніше гасло сучасності (сила " +
                $"{strongest!.GetImpactPower()}) успішно поширено!\n");
            }
            else
            {
                Console.WriteLine("Найтоксичніше гасло вразило електорат!\n");
            }
        }

        // Політтехнологічний "ритуал" - комбінована кампанія, можлива тільки
        // якщо всі гасла в наборі є токсичними (реалізують IToxicPropaganda)
        public void InvokeRitual()
        {
            foreach (var slogan in _slogans)
            {
                // Спеціальна перевірка для MixedSlogan — навіть якщо
                // поле IsToxic = true, тип не реалізує інтерфейс,
                // тому ритуал заборонений
                if (_slogans.Count > 0 && typeof(T) == typeof(MixedSlogan))
                {
                    throw new InvalidOperationException(
                        "Ритуал неможливий для мішаного набору гасел " +
                        "(тип MixedSlogan).\n" +
                        "Клас MixedSlogan не реалізує IToxicPropaganda, " +
                        "незалежно від значення поля IsToxic.\n" +
                        "Використовуйте спеціалізований тип, що реалізує " +
                        "IToxicPropaganda, наприклад ToxicSlogan.");
                }
                // Перевіряємо кожен елемент на наявність інтерфейсу
                // IToxicPropaganda
                if (slogan is not IToxicPropaganda)
                {
                    throw new InvalidOperationException(
                        "Ритуал неможливий: не всі гасла є токсичними.\n" +
                        $"Знайдено нетоксичне гасло: \"{slogan.Message}\" " +
                        $"(сила {slogan.GetImpactPower()}).");
                }
            }

            // Якщо всі токсичні — виконуємо комбіноване поширення
            Console.WriteLine("Запущено потужний пропагандистський ритуал " +
                "(комбінація токсичних гасел):");
            int index = 1;
            foreach (var slogan in _slogans)
            {
                Console.Write($"{index}. ");  // додаємо нумерацію
                slogan.Spread();
                index++;
            }
            Console.WriteLine("\tРитуал завершено.\n\n");
        }
    }


    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("\tПропагандистська методичка: тестування\n\n");

            // 1. Патріотичні гасла (MAGA / Трамп / Адміністрація 2025-2029)
            var patrioticBook = new PropagandaHandbook<PatrioticCall>();

            Console.WriteLine("\tНавчаємо патріотичних гасел!");
            // patrioticBook.GenerateDefaultSlogan();  // new() в дії!
            patrioticBook.LearnSlogan(patrioticBook.GenerateDefaultSlogan());
            patrioticBook.LearnSlogan(new PatrioticCall("America First!", 95));
            patrioticBook.LearnSlogan(new PatrioticCall(
                "Patriotism, Not Globalism!", 89));
            patrioticBook.LearnSlogan(new PatrioticCall(
                "Drill, Baby, Drill!", 87));
            patrioticBook.LearnSlogan(new PatrioticCall(
                "Peace Through Strength!", 93));
            patrioticBook.LearnSlogan(new PatrioticCall(
                "Golden age of America begins right now", 95));
            // Увага! Гасло з такою ж силою впливу 95 вже є в методичці

            Console.WriteLine("\n\tПоширення сильного патріотичного гасла");
            patrioticBook.SpreadMostPowerful();

            // Спроба ритуалу — має провалитися (не токсичні)
            try { patrioticBook.InvokeRitual(); }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Очікувана помилка! {ex.Message}\n\n");
            }   // Виводить найслабкіше гасло


            // 2. Гасла єднання (Трамп / Адміністрація 2025-2029)
            var unityBook = new PropagandaHandbook<UnityMessage>();

            Console.WriteLine("\tНавчаємо гасел єднання!");
            unityBook.LearnSlogan(unityBook.GenerateDefaultSlogan());
            unityBook.LearnSlogan(new UnityMessage(
                "Success will bring us together!", 98));
            unityBook.LearnSlogan(new UnityMessage(
                "National unity is returning to America!", 97));
            unityBook.LearnSlogan(new UnityMessage("Together, we fulfill " +
                "the mission to restore America's greatness!", 94));
            unityBook.LearnSlogan(new UnityMessage("We are one people, " +
                "one family, one glorious nation under God!!", 96));

            Console.WriteLine("\n\tПоширення найсильнішого гасла єднання");
            unityBook.SpreadMostPowerful();

            try { unityBook.InvokeRitual(); }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Очікувана помилка! {ex.Message}\n\n");
            }


            // 3. Токсичні гасла (Гарріс / Байден / Демпартія)
            var toxicBook = new PropagandaHandbook<ToxicSlogan>();

            Console.WriteLine("\tВивчаємо токсичні гасла...");
            toxicBook.LearnSlogan(toxicBook.GenerateDefaultSlogan());
            toxicBook.LearnSlogan(new ToxicSlogan(
                "MAGA extremists want to destroy our democracy!", 95));
            toxicBook.LearnSlogan(new ToxicSlogan(
                "Donald Trump admires dictators and is a fascist!", 99));
            toxicBook.LearnSlogan(new ToxicSlogan(
                "This is a battle for the soul of America", 94));
            toxicBook.LearnSlogan(new ToxicSlogan("" +
                "If Trump wins, we may never have another election!", 96));

            Console.WriteLine("\n\tПоширення найтоксичнішого гасла");
            toxicBook.SpreadMostPowerful();

            Console.WriteLine("\tЗапуск токсичного ритуалу!!!");  // відбувся
            toxicBook.InvokeRitual();


            // 4. Мішані гасла — використовуємо третій параметр isToxic,
            // але ритуал все одно провалиться
            var mixedBook = new PropagandaHandbook<MixedSlogan>();

            Console.WriteLine("\tНавчаємо гаслам змішаних типів (деякі " +
                "звучать \"токсично\", але технічно не є IToxicPropaganda)");
            mixedBook.LearnSlogan(mixedBook.GenerateDefaultSlogan());
            mixedBook.LearnSlogan(new MixedSlogan("Freedom!", 96,
                isToxic: true));
            mixedBook.LearnSlogan(new MixedSlogan("Joy is coming!", 89,
                isToxic: true));
            mixedBook.LearnSlogan(new MixedSlogan("Too Big to Rig!", 94,
                isToxic: false));
            mixedBook.LearnSlogan(new MixedSlogan("Fight! Fight! Fight!", 97,
                isToxic: false));

            Console.WriteLine("\n\tПоширення найвпливовішого в мішаному " +
                "наборі політичних гасел");
            mixedBook.SpreadMostPowerful();

            // Спроба ритуалу має провалитися, бо немає жодного об'єкта,
            // що реалізує інтерфейс IToxicPropaganda
            try { mixedBook.InvokeRitual(); }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Очікувана помилка! {ex.Message}\n\n");
            }

            Console.WriteLine("Тестування завершено успішно!");
        }
    }
}