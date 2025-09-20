namespace MyMonkeyApp.Models;

/// <summary>
/// 서식지 정보
/// </summary>
public class HabitatInfo
{
    /// <summary>
    /// 기후 유형
    /// </summary>
    public string Climate { get; set; } = string.Empty;
    
    /// <summary>
    /// 서식지 유형 (열대우림, 사바나 등)
    /// </summary>
    public string BiomeType { get; set; } = string.Empty;
    
    /// <summary>
    /// 고도 범위 (미터)
    /// </summary>
    public string AltitudeRange { get; set; } = string.Empty;
    
    /// <summary>
    /// 주요 위협 요소
    /// </summary>
    public List<string> Threats { get; set; } = new();
}