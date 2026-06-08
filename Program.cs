using Models.MathUtilities;
using Models.StringHelper;
using Models.Exteension;

string strUserChoice = string.Empty;

do
{
    Console.WriteLine("\nBizning  loyihamizga xush kelibsiz. \n\t1 Polidrom  \n\t2 String Reverse \n\t3 Count text \n\t4 Factorial, Odd, Even  \nAmallardan birini tanleng: ");

    string userInput = Console.ReadLine();


    switch (userInput)
    {
        case "1":
            {
                string textPolidrom = "level";
                var polidrom = StringHelper.IsPalindrome(textPolidrom);
                Console.WriteLine($"{textPolidrom} => {polidrom}");
                break;
            }

        case "2":
            {
                Console.WriteLine("================");
                string textReverse = "hello";
                var strReverse = StringHelper.Reverse(textReverse);
                Console.WriteLine($"{textReverse} => {strReverse}");
                break;
            }

        case "3":
            {
                Console.WriteLine("================");
                string text3 = "C# is awesome";
                var stringCount = StringHelper.CountWords(text3);
                Console.WriteLine($"{text3} => {stringCount}");
                break;
            }

        case "4":
            {
                Console.WriteLine($"IsEven(4): {MathUtilities.IsEven(4)}");
                Console.WriteLine($"IsOdd(5): {MathUtilities.IsOdd(5)}");
                MathUtilities.FactorialNum(5);
                Console.WriteLine($"Power(2, 5): {MathUtilities.Power(2, 5)}");

                var raqamlar = Enumerable.Range(1, 100);

                var ikkinchiSahifa = raqamlar.Paginate(2, 10);

                foreach (var raqam in ikkinchiSahifa)
                {
                    Console.Write(raqam + " ");
                }
                break;
            }

        default:
            Console.WriteLine("Boshqa mavhud emas!!!");
            break;
    }

    Console.WriteLine("Dasturni davom ettirishni xoxlaysizmi: ha/yoq");
    strUserChoice = Console.ReadLine();

} while (strUserChoice.ToLower() == "ha");






