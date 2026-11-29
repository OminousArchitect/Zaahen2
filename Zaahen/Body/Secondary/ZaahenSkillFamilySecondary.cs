namespace Zaahen.Body.Secondary;

public class ZaahenSkillFamilySecondary : Concentric, ISkillFamily
{
    public IEnumerable<Concentric> GetSkillAssets() => new Concentric[] { GetAsset<XinZhaoThrust>() };
}