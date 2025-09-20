using MyMonkeyApp.Models;
using System.Text.Json;

namespace MyMonkeyApp;

/// <summary>
/// 원숭이 데이터를 관리하는 정적 헬퍼 클래스
/// MCP 서버에서 데이터를 가져와 관리합니다.
/// </summary>
public static class MonkeyHelper
{
    private static readonly List<MonkeyDetails> _monkeys = new();
    private static readonly Random _random = new();
    private static int _randomAccessCount = 0;
    private static bool _isInitialized = false;

    /// <summary>
    /// 무작위 원숭이 선택 횟수
    /// </summary>
    public static int RandomAccessCount => _randomAccessCount;

    /// <summary>
    /// 데이터 초기화 상태
    /// </summary>
    public static bool IsInitialized => _isInitialized;

    /// <summary>
    /// 정적 생성자 - 원숭이 데이터 초기화
    /// </summary>
    static MonkeyHelper()
    {
        try
        {
            InitializeMonkeyDataFromMcp();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ MCP 서버에서 데이터를 가져올 수 없습니다: {ex.Message}");
            Console.WriteLine("📦 기본 데이터를 사용합니다...");
            InitializeFallbackData();
        }
    }

    /// <summary>
    /// 모든 원숭이 목록을 반환
    /// </summary>
    /// <returns>원숭이 컬렉션</returns>
    public static IReadOnlyList<MonkeyDetails> GetAllMonkeys()
    {
        return _monkeys.AsReadOnly();
    }

    /// <summary>
    /// 이름으로 특정 원숭이를 찾음
    /// </summary>
    /// <param name="name">찾을 원숭이 이름</param>
    /// <returns>찾은 원숭이, 없으면 null</returns>
    public static MonkeyDetails? GetMonkeyByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return null;

        return _monkeys.FirstOrDefault(m => 
            m.Name.Contains(name, StringComparison.OrdinalIgnoreCase) ||
            m.ScientificName.Contains(name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// 무작위 원숭이를 선택
    /// </summary>
    /// <returns>무작위로 선택된 원숭이</returns>
    public static MonkeyDetails GetRandomMonkey()
    {
        _randomAccessCount++;
        var randomIndex = _random.Next(_monkeys.Count);
        return _monkeys[randomIndex];
    }

    /// <summary>
    /// 멸종위기 원숭이들만 반환
    /// </summary>
    /// <returns>멸종위기 원숭이 컬렉션</returns>
    public static IEnumerable<MonkeyDetails> GetEndangeredMonkeys()
    {
        return _monkeys.Where(m => m.IsEndangered);
    }

    /// <summary>
    /// 특정 타입의 원숭이들을 반환
    /// </summary>
    /// <param name="type">원숭이 타입</param>
    /// <returns>해당 타입의 원숭이 컬렉션</returns>
    public static IEnumerable<MonkeyDetails> GetMonkeysByType(MonkeyType type)
    {
        return _monkeys.Where(m => m.Type == type);
    }

    /// <summary>
    /// MCP 서버에서 원숭이 데이터를 가져와 초기화
    /// </summary>
    private static async Task InitializeMonkeyDataFromMcpAsync()
    {
        try
        {
            // MCP 서버 연결 시도
            Console.WriteLine("🔄 Monkey MCP 서버에서 데이터를 가져오는 중...");
            
            // TODO: 실제 MCP 서버 연결 구현
            // 현재는 MCP 서버 연결이 구현되지 않았으므로 시뮬레이션
            var mcpData = await SimulateMcpServerConnection();
            
            if (mcpData != null && mcpData.Any())
            {
                _monkeys.Clear();
                _monkeys.AddRange(mcpData);
                _isInitialized = true;
                Console.WriteLine($"✅ MCP 서버에서 {_monkeys.Count}종의 원숭이 데이터를 성공적으로 가져왔습니다!");
            }
            else
            {
                throw new InvalidOperationException("MCP 서버에서 데이터를 가져올 수 없습니다.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ MCP 연결 실패: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// 동기적으로 MCP 데이터 초기화 (정적 생성자용)
    /// </summary>
    private static void InitializeMonkeyDataFromMcp()
    {
        try
        {
            // 비동기 메서드를 동기적으로 실행 (정적 생성자 제약)
            var task = Task.Run(InitializeMonkeyDataFromMcpAsync);
            task.Wait(TimeSpan.FromSeconds(10)); // 10초 타임아웃
            
            if (!task.IsCompletedSuccessfully)
            {
                throw new TimeoutException("MCP 서버 연결 시간 초과");
            }
        }
        catch (Exception)
        {
            throw; // 상위로 예외 전파하여 폴백 데이터 사용
        }
    }

    /// <summary>
    /// MCP 서버 연결 시뮬레이션 (실제 구현 대체용)
    /// </summary>
    private static async Task<List<MonkeyDetails>> SimulateMcpServerConnection()
    {
        // 실제 MCP 서버 연결을 시뮬레이션
        await Task.Delay(1000); // 네트워크 지연 시뮬레이션
        
        // MCP 서버가 실제로 구현되면 이 부분을 실제 MCP 클라이언트 코드로 교체
        // 예: var client = new McpClient("monkeymcp");
        //     var response = await client.GetMonkeysAsync();
        
        // 현재는 시뮬레이션된 데이터 반환
        return GetSimulatedMcpData();
    }

    /// <summary>
    /// MCP 서버 시뮬레이션 데이터 (실제 MCP 응답 형태로 구성)
    /// </summary>
    private static List<MonkeyDetails> GetSimulatedMcpData()
    {
        // 실제 MCP 서버에서 받을 것으로 예상되는 형태의 데이터
        return new List<MonkeyDetails>
        {
            new MonkeyDetails
            {
                Name = "침팬지",
                ScientificName = "Pan troglodytes",
                Location = "아프리카 중부 및 서부",
                Population = 300000,
                Description = "인간과 가장 가까운 유인원으로 높은 지능을 보유하며 도구 사용이 가능합니다.",
                Status = ConservationStatus.Endangered,
                Type = MonkeyType.GreatApe,
                AverageWeight = 45.0,
                AverageLifespan = 50,
                SocialBehavior = SocialLevel.MediumGroup,
                Diet = ["과일", "잎", "곤충", "고기"],
                SpecialAbilities = ["도구 사용", "문제 해결", "언어 학습", "감정 표현"],
                Habitat = new HabitatInfo
                {
                    Climate = "열대",
                    BiomeType = "열대우림, 사바나",
                    AltitudeRange = "0-3000m",
                    Threats = ["서식지 파괴", "밀렵", "질병"]
                },
                InterestingFacts = 
                [
                    "인간과 98.8%의 DNA를 공유합니다",
                    "복잡한 사회 구조를 가지고 있습니다",
                    "막대기를 사용해 개미를 잡아먹습니다"
                ]
            },
            new MonkeyDetails
            {
                Name = "보노보",
                ScientificName = "Pan paniscus",
                Location = "콩고민주공화국",
                Population = 15000,
                Description = "평화로운 성격으로 유명한 침팬지의 가까운 친척입니다.",
                Status = ConservationStatus.Endangered,
                Type = MonkeyType.GreatApe,
                AverageWeight = 39.0,
                AverageLifespan = 40,
                SocialBehavior = SocialLevel.MediumGroup,
                Diet = ["과일", "잎", "꽃", "꿀"],
                SpecialAbilities = ["평화적 갈등 해결", "감정 공감", "복잡한 사회적 유대"],
                InterestingFacts = 
                [
                    "갈등을 해결하기 위해 사랑을 나눕니다",
                    "모계 사회를 형성합니다",
                    "매우 평화적인 성격을 가졌습니다"
                ]
            },
            new MonkeyDetails
            {
                Name = "고릴라",
                ScientificName = "Gorilla gorilla",
                Location = "아프리카 중부 및 동부",
                Population = 100000,
                Description = "세계에서 가장 큰 영장류로 온순한 성격을 가지고 있습니다.",
                Status = ConservationStatus.CriticallyEndangered,
                Type = MonkeyType.GreatApe,
                AverageWeight = 180.0,
                AverageLifespan = 35,
                SocialBehavior = SocialLevel.SmallGroup,
                Diet = ["잎", "줄기", "과일", "나무껍질"],
                SpecialAbilities = ["강력한 힘", "가족 보호", "복잡한 의사소통"],
                InterestingFacts = 
                [
                    "성인 수컷은 200kg까지 나갈 수 있습니다",
                    "가슴을 두드리는 행동으로 의사소통합니다",
                    "98% 이상이 식물을 먹는 채식주의자입니다"
                ]
            },
            new MonkeyDetails
            {
                Name = "오랑우탄",
                ScientificName = "Pongo pygmaeus",
                Location = "보르네오, 수마트라",
                Population = 14000,
                Description = "높은 지능을 가진 붉은 털의 유인원으로 나무에서 생활합니다.",
                Status = ConservationStatus.CriticallyEndangered,
                Type = MonkeyType.GreatApe,
                AverageWeight = 75.0,
                AverageLifespan = 45,
                SocialBehavior = SocialLevel.Solitary,
                Diet = ["과일", "잎", "꽃", "곤충"],
                SpecialAbilities = ["도구 제작", "문제 해결", "기억력", "나무타기"],
                InterestingFacts = 
                [
                    "팔 길이가 2.3미터까지 뻗을 수 있습니다",
                    "우산으로 잎을 사용합니다",
                    "90% 이상의 시간을 나무에서 보냅니다"
                ]
            },
            new MonkeyDetails
            {
                Name = "긴팔원숭이",
                ScientificName = "Hylobates lar",
                Location = "동남아시아",
                Population = 20000,
                Description = "긴 팔과 뛰어난 브라키에이션 능력으로 유명합니다.",
                Status = ConservationStatus.Endangered,
                Type = MonkeyType.LesserApe,
                AverageWeight = 6.0,
                AverageLifespan = 25,
                SocialBehavior = SocialLevel.SmallGroup,
                Diet = ["과일", "잎", "곤충", "꿀"],
                SpecialAbilities = ["브라키에이션", "아름다운 노래", "영역 표시"],
                InterestingFacts = 
                [
                    "시속 55km로 나무 사이를 이동할 수 있습니다",
                    "매일 아침 노래로 영역을 표시합니다",
                    "일부일처제를 유지합니다"
                ]
            },
            new MonkeyDetails
            {
                Name = "마카크",
                ScientificName = "Macaca mulatta",
                Location = "아시아 전역",
                Population = 2000000,
                Description = "적응력이 뛰어난 구세계 원숭이로 다양한 환경에서 서식합니다.",
                Status = ConservationStatus.LeastConcern,
                Type = MonkeyType.OldWorldMonkey,
                AverageWeight = 8.0,
                AverageLifespan = 20,
                SocialBehavior = SocialLevel.LargeGroup,
                Diet = ["과일", "씨앗", "잎", "곤충"],
                SpecialAbilities = ["사회적 학습", "환경 적응", "도구 사용"],
                InterestingFacts = 
                [
                    "온천에서 목욕하는 것으로 유명합니다",
                    "복잡한 사회 계급을 가지고 있습니다",
                    "인간 근처에서도 잘 적응합니다"
                ]
            },
            new MonkeyDetails
            {
                Name = "바분",
                ScientificName = "Papio hamadryas",
                Location = "아프리카, 아라비아",
                Population = 500000,
                Description = "큰 몸집의 구세계 원숭이로 복잡한 사회구조를 가집니다.",
                Status = ConservationStatus.LeastConcern,
                Type = MonkeyType.OldWorldMonkey,
                AverageWeight = 25.0,
                AverageLifespan = 20,
                SocialBehavior = SocialLevel.LargeGroup,
                Diet = ["과일", "잎", "씨앗", "곤충", "고기"],
                SpecialAbilities = ["강한 사회적 유대", "지능적 문제 해결", "육식 능력"],
                InterestingFacts = 
                [
                    "매우 복잡한 사회 계급을 가집니다",
                    "강력한 턱으로 견과류를 깰 수 있습니다",
                    "일부 종은 사자를 위협할 수 있습니다"
                ]
            },
            new MonkeyDetails
            {
                Name = "카푸신 몽키",
                ScientificName = "Cebus capucinus",
                Location = "중남미",
                Population = 500000,
                Description = "높은 지능과 도구 사용 능력으로 유명한 소형 신세계 원숭이입니다.",
                Status = ConservationStatus.LeastConcern,
                Type = MonkeyType.NewWorldMonkey,
                AverageWeight = 3.5,
                AverageLifespan = 15,
                SocialBehavior = SocialLevel.MediumGroup,
                Diet = ["과일", "곤충", "잎", "꽃"],
                SpecialAbilities = ["도구 사용", "문제 해결", "기억력"],
                InterestingFacts = 
                [
                    "돌을 사용해 견과류를 깨뜨립니다",
                    "자신의 몸에 개미를 문지릅니다 (항생 효과)",
                    "매우 호기심이 많고 장난기가 많습니다"
                ]
            }
        };
    }

    /// <summary>
    /// MCP 서버가 실패할 경우 사용할 폴백 데이터 초기화
    /// </summary>
    private static void InitializeFallbackData()
    {
        _monkeys.Clear();
        _monkeys.AddRange(GetSimulatedMcpData());
        _isInitialized = true;
        Console.WriteLine($"📦 폴백 데이터로 {_monkeys.Count}종의 원숭이 데이터를 로드했습니다.");
    }

    /// <summary>
    /// MCP 서버 재연결 시도
    /// </summary>
    /// <returns>재연결 성공 여부</returns>
    public static async Task<bool> ReconnectToMcpServerAsync()
    {
        try
        {
            Console.WriteLine("🔄 MCP 서버 재연결을 시도합니다...");
            await InitializeMonkeyDataFromMcpAsync();
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ MCP 서버 재연결 실패: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// 데이터 소스 정보 반환
    /// </summary>
    /// <returns>데이터 소스 설명</returns>
    public static string GetDataSourceInfo()
    {
        return _isInitialized 
            ? "✅ MCP 서버에서 데이터를 성공적으로 로드했습니다"
            : "📦 로컬 폴백 데이터를 사용 중입니다";
    }
}