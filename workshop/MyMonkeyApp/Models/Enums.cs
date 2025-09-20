namespace MyMonkeyApp.Models;

/// <summary>
/// 보존 상태
/// </summary>
public enum ConservationStatus
{
    /// <summary>
    /// 멸종
    /// </summary>
    Extinct,
    
    /// <summary>
    /// 심각한 멸종위기
    /// </summary>
    CriticallyEndangered,
    
    /// <summary>
    /// 멸종위기
    /// </summary>
    Endangered,
    
    /// <summary>
    /// 취약
    /// </summary>
    Vulnerable,
    
    /// <summary>
    /// 관심필요
    /// </summary>
    NearThreatened,
    
    /// <summary>
    /// 안전
    /// </summary>
    LeastConcern
}

/// <summary>
/// 원숭이 분류
/// </summary>
public enum MonkeyType
{
    /// <summary>
    /// 유인원 (꼬리가 없는 대형 영장류)
    /// </summary>
    GreatApe,
    
    /// <summary>
    /// 소형 유인원 (긴팔원숭이 등)
    /// </summary>
    LesserApe,
    
    /// <summary>
    /// 구세계 원숭이 (아프리카, 아시아)
    /// </summary>
    OldWorldMonkey,
    
    /// <summary>
    /// 신세계 원숭이 (중남미)
    /// </summary>
    NewWorldMonkey
}

/// <summary>
/// 사회성 수준
/// </summary>
public enum SocialLevel
{
    /// <summary>
    /// 단독 생활
    /// </summary>
    Solitary,
    
    /// <summary>
    /// 소규모 그룹
    /// </summary>
    SmallGroup,
    
    /// <summary>
    /// 중간 규모 그룹
    /// </summary>
    MediumGroup,
    
    /// <summary>
    /// 대규모 그룹
    /// </summary>
    LargeGroup
}