namespace Zaahen.Body.Utility;

public class ZaahenSkillFamilyUtility : Concentric, ISkillFamily
{
    public IEnumerable<Concentric> GetSkillAssets() => new Concentric[] { GetAsset<DarkinDash>() };
}