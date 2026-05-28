public abstract class Spirit
{
    public abstract long SpeciesId { get; }
    public abstract string Name { get; }

    public abstract int BaseMaxHP { get; }
    public abstract int BasePhysicalAttack { get; }
    public abstract int BaseMagicalAttack { get; }
    public abstract int BasePhysicalDefense { get; }
    public abstract int BaseMagicalDefense { get; }
    public abstract int BaseSpeed { get; }
}