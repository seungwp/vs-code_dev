namespace MyMonkeyApp.Models;

/// <summary>
/// 원숭이 종을 나타내는 기본 모델 클래스
/// </summary>
public class Monkey
{
    /// <summary>
    /// 원숭이의 이름
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// 서식지 위치
    /// </summary>
    public string Location { get; set; } = string.Empty;
    
    /// <summary>
    /// 추정 개체수
    /// </summary>
    public int Population { get; set; }
    
    /// <summary>
    /// 상세 설명
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// 학명 (Scientific Name)
    /// </summary>
    public string ScientificName { get; set; } = string.Empty;
    
    /// <summary>
    /// 보존 상태
    /// </summary>
    public ConservationStatus Status { get; set; }
    
    /// <summary>
    /// 원숭이 분류 (유인원, 구세계 원숭이, 신세계 원숭이)
    /// </summary>
    public MonkeyType Type { get; set; }
    
    /// <summary>
    /// 평균 체중 (kg)
    /// </summary>
    public double AverageWeight { get; set; }
    
    /// <summary>
    /// 평균 수명 (년)
    /// </summary>
    public int AverageLifespan { get; set; }
    
    /// <summary>
    /// 사회성 수준
    /// </summary>
    public SocialLevel SocialBehavior { get; set; }
    
    /// <summary>
    /// 멸종위기 여부
    /// </summary>
    public bool IsEndangered => Status == ConservationStatus.CriticallyEndangered 
                                || Status == ConservationStatus.Endangered 
                                || Status == ConservationStatus.Vulnerable;

    /// <summary>
    /// 원숭이 정보를 문자열로 표현
    /// </summary>
    /// <returns>원숭이의 기본 정보가 포함된 문자열</returns>
    public override string ToString()
    {
        var endangeredStatus = IsEndangered ? " ⚠️ 멸종위기" : "";
        return $"{Name} ({ScientificName}){endangeredStatus} - {Location} | 개체수: {Population:N0}";
    }
}