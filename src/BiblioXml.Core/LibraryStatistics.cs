namespace BiblioXml.Core;

public record LibraryStatistics(
    int Books,
    int Articles,
    int Theses,
    int Citations,
    int DistinctCreators,
    int? EarliestYear,
    int? LatestYear)
{
    public int Publications => Books + Articles + Theses;
}