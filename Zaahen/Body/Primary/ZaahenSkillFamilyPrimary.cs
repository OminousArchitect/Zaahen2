namespace Zaahen.Body.Primary;

public class ZaahenSkillFamilyPrimary : Concentric, ISkillFamily
{
    public IEnumerable<Concentric> GetSkillAssets() => new Concentric[] { GetAsset<DarkinGlaive>() };
}