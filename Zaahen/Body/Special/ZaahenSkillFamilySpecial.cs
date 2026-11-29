namespace Zaahen.Body.Special;

public class ZaahenSkillFamilySpecial : Concentric, ISkillFamily
{
    public IEnumerable<Concentric> GetSkillAssets() => new Concentric[] { GetAsset<GrimDeliverance>() };
}