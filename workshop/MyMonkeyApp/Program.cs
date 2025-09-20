using MyMonkeyApp.Models;

namespace MyMonkeyApp;

/// <summary>
/// 메인 프로그램 클래스
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        DisplayWelcomeMessage();
        
        while (true)
        {
            DisplayMenu();
            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        ListAllMonkeys();
                        break;
                    case "2":
                        SearchMonkeyByName();
                        break;
                    case "3":
                        GetRandomMonkey();
                        break;
                    case "4":
                        Console.WriteLine("🐵 안녕히 가세요! 원숭이들과 함께해서 즐거웠습니다! 🐵");
                        DisplayRandomAsciiArt();
                        return;
                    default:
                        Console.WriteLine("❌ 잘못된 선택입니다. 1-4 사이의 숫자를 입력해주세요.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ 오류가 발생했습니다: {ex.Message}");
            }

            Console.WriteLine("\n계속하려면 아무 키나 누르세요...");
            Console.ReadKey();
            Console.Clear();
            DisplayRandomAsciiArt(); // 각 화면 전환 시 무작위 ASCII 아트 표시
        }
    }

    /// <summary>
    /// 환영 메시지 및 ASCII 아트 표시
    /// </summary>
    static void DisplayWelcomeMessage()
    {
        Console.Clear();
        DisplayRandomAsciiArt();
        Console.WriteLine("🌟 원숭이 정보 시스템에 오신 것을 환영합니다! 🌟");
        Console.WriteLine("이 프로그램으로 다양한 원숭이 종들에 대해 알아보세요!\n");
        Console.WriteLine($"📡 {MonkeyHelper.GetDataSourceInfo()}\n");
        
        Console.WriteLine("아무 키나 눌러서 시작하세요...");
        Console.ReadKey();
        Console.Clear();
    }

    /// <summary>
    /// 메인 메뉴 표시
    /// </summary>
    static void DisplayMenu()
    {
        Console.WriteLine("🐵 원숭이 정보 시스템 🐵");
        Console.WriteLine("".PadRight(35, '='));
        Console.WriteLine("1. 모든 원숭이 나열");
        Console.WriteLine("2. 이름으로 특정 원숭이의 세부 정보 가져오기");
        Console.WriteLine("3. 무작위 원숭이 가져오기");
        Console.WriteLine("4. 앱 종료");
        Console.WriteLine("".PadRight(35, '='));
        Console.Write("선택하세요 (1-4): ");
    }

    /// <summary>
    /// 모든 원숭이 목록 표시
    /// </summary>
    static void ListAllMonkeys()
    {
        Console.Clear();
        Console.WriteLine("🐵 모든 원숭이 목록 🐵\n");
        
        var monkeys = MonkeyHelper.GetAllMonkeys();
        
        for (int i = 0; i < monkeys.Count; i++)
        {
            var monkey = monkeys[i];
            Console.WriteLine($"{i + 1}. {monkey}");
        }
        
        Console.WriteLine($"\n총 {monkeys.Count}종의 원숭이가 등록되어 있습니다.");
        
        // 멸종위기 종 표시
        var endangered = MonkeyHelper.GetEndangeredMonkeys().Count();
        if (endangered > 0)
        {
            Console.WriteLine($"⚠️  그 중 {endangered}종이 멸종위기에 처해있습니다.");
        }
    }

    /// <summary>
    /// 이름으로 원숭이 검색
    /// </summary>
    static void SearchMonkeyByName()
    {
        Console.Clear();
        Console.WriteLine("🔍 원숭이 검색 🔍\n");
        Console.Write("검색할 원숭이 이름을 입력하세요: ");
        
        var searchName = Console.ReadLine();
        
        if (string.IsNullOrWhiteSpace(searchName))
        {
            Console.WriteLine("❌ 검색어를 입력해주세요.");
            return;
        }

        var monkey = MonkeyHelper.GetMonkeyByName(searchName);
        
        if (monkey != null)
        {
            Console.WriteLine("\n✅ 검색 결과:\n");
            Console.WriteLine(monkey.ToDetailedString());
        }
        else
        {
            Console.WriteLine($"❌ '{searchName}'과(와) 일치하는 원숭이를 찾을 수 없습니다.");
            Console.WriteLine("\n💡 사용 가능한 원숭이들:");
            var availableMonkeys = MonkeyHelper.GetAllMonkeys();
            foreach (var availableMonkey in availableMonkeys)
            {
                Console.WriteLine($"   • {availableMonkey.Name}");
            }
        }
    }

    /// <summary>
    /// 무작위 원숭이 선택
    /// </summary>
    static void GetRandomMonkey()
    {
        Console.Clear();
        DisplayRandomAsciiArt();
        Console.WriteLine("🎲 무작위 원숭이 선택 🎲\n");
        
        var randomMonkey = MonkeyHelper.GetRandomMonkey();
        
        Console.WriteLine("🎉 당신의 행운의 원숭이는...\n");
        Console.WriteLine(randomMonkey.ToDetailedString());
        
        Console.WriteLine($"\n🎯 지금까지 {MonkeyHelper.RandomAccessCount}번 무작위 선택이 이루어졌습니다!");
    }

    /// <summary>
    /// 무작위 ASCII 아트 표시
    /// </summary>
    static void DisplayRandomAsciiArt()
    {
        Console.WriteLine(GetRandomAsciiArt());
        Console.WriteLine();
    }

    /// <summary>
    /// 무작위 ASCII 아트 반환
    /// </summary>
    /// <returns>ASCII 아트 문자열</returns>
    static string GetRandomAsciiArt()
    {
        var arts = new[]
        {
            // 귀여운 원숭이 1
            """
                  __
             w  c(..)o   (
              \__(-)    __)
                  /\   (
                 /(_)___)
                 w /|
                  | \
                 m  m
            🐵 행복한 원숭이 🐵
            """,
            
            // 원숭이 얼굴 2
            """
                    .="=.
                  _/.-.-.\_     _
                 ( ( o o ) )    ))
                  |/  "  \|    //
                   \'---'/    //
               jgs  /`"""`\\  ((
                   / /_,_\ \\  \\
                   \_\\_'__/ /  ))
                   /`  /`~\  |  //
                  /   /    \  \ ((
                 / '__  /___\_ _\\\
                 \    \_/        \
            🙈 장난꾸러기 원숭이 🙈
            """,
            
            // 시끄러운 원숭이 3
            """
                      .-"-.
                     /  _  \
                    | (o)_(o)
                     \  ___
                      \ \_/
               .------'   '------.
              /  o   ___   o    \
             |      (___)       |
              \  '._  U  _.'   /
               '-----'---'-----'
            🙊 놀란 원숭이 🙊
            """,
            
            // 춤추는 원숭이 4
            """
                 \o/  \o/  \o/
                  |    |    |
                 / \  / \  / \
            
            🎉 춤추는 원숭이들 🎉
            """,
            
            // 생각하는 원숭이 5
            """
                     .-..-. 
                    (  o o  )
                     \  <  /
                      )\_/(
                     /     \
                    (  \_/  )
                     \__|__/
            
            🤔 생각하는 원숭이 🤔
            """,
            
            // 바나나와 원숭이 6
            """
                 🍌    __
                     c(..)o   
                      \(-)    
                       /\     
                      /(_)___ 
                      w /|
                       | \
                      m  m
            🍌 바나나를 좋아하는 원숭이 🍌
            """,
            
            // 매달린 원숭이 7
            """
                ~~~~~~~~~~~~~~~~~~~~
                      |     |
                      o-----o
                     ( o   o )
                      \  ^  /
                       )\_/(
                      /     \
                     |  \_/  |
                      \     /
                       |___|
            
            🌿 매달린 원숭이 🌿
            """
        };
        
        var random = new Random();
        return arts[random.Next(arts.Length)];
    }
}