namespace MyMonkeyApp.Models;

/// <summary>
/// 원숭이의 상세 정보를 포함하는 확장 클래스
/// </summary>
public class MonkeyDetails : Monkey
{
    /// <summary>
    /// 주요 먹이
    /// </summary>
    public List<string> Diet { get; set; } = new();
    
    /// <summary>
    /// 특별한 능력들
    /// </summary>
    public List<string> SpecialAbilities { get; set; } = new();
    
    /// <summary>
    /// 서식지 상세 정보
    /// </summary>
    public HabitatInfo Habitat { get; set; } = new();
    
    /// <summary>
    /// 이미지 URL
    /// </summary>
    public string ImageUrl { get; set; } = string.Empty;
    
    /// <summary>
    /// 흥미로운 사실들
    /// </summary>
    public List<string> InterestingFacts { get; set; } = new();

    /// <summary>
    /// 상세 정보를 포함한 문자열 표현
    /// </summary>
    /// <returns>원숭이의 상세 정보가 포함된 문자열</returns>
    public string ToDetailedString()
    {
        var details = new List<string>
        {
            $"🐵 {Name} ({ScientificName})",
            $"📍 위치: {Location}",
            $"👥 개체수: {Population:N0}",
            $"⚖️ 평균 체중: {AverageWeight}kg",
            $"🕐 평균 수명: {AverageLifespan}년",
            $"🌍 보존 상태: {GetStatusInKorean()}",
            $"🏷️ 분류: {GetTypeInKorean()}",
            $"👫 사회성: {GetSocialBehaviorInKorean()}",
            $"📝 설명: {Description}"
        };

        if (Diet.Any())
        {
            details.Add($"🍎 주요 먹이: {string.Join(", ", Diet)}");
        }

        if (SpecialAbilities.Any())
        {
            details.Add($"⭐ 특별한 능력: {string.Join(", ", SpecialAbilities)}");
        }

        if (InterestingFacts.Any())
        {
            details.Add("🎯 흥미로운 사실:");
            foreach (var fact in InterestingFacts)
            {
                details.Add($"   • {fact}");
            }
        }

        return string.Join(Environment.NewLine, details);
    }

    private string GetStatusInKorean() => Status switch
    {
        ConservationStatus.Extinct => "멸종",
        ConservationStatus.CriticallyEndangered => "심각한 멸종위기",
        ConservationStatus.Endangered => "멸종위기",
        ConservationStatus.Vulnerable => "취약",
        ConservationStatus.NearThreatened => "관심필요",
        ConservationStatus.LeastConcern => "안전",
        _ => "알 수 없음"
    };

    private string GetTypeInKorean() => Type switch
    {
        MonkeyType.GreatApe => "유인원",
        MonkeyType.LesserApe => "소형 유인원",
        MonkeyType.OldWorldMonkey => "구세계 원숭이",
        MonkeyType.NewWorldMonkey => "신세계 원숭이",
        _ => "알 수 없음"
    };

    private string GetSocialBehaviorInKorean() => SocialBehavior switch
    {
        SocialLevel.Solitary => "단독 생활",
        SocialLevel.SmallGroup => "소규모 그룹",
        SocialLevel.MediumGroup => "중간 규모 그룹",
        SocialLevel.LargeGroup => "대규모 그룹",
        _ => "알 수 없음"
    };
}