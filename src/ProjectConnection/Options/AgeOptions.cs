using ProjectConnection.Storage.Models;

namespace ProjectConnection.Options;

public class AgeOptions
{
    public static readonly ImmutableList<string> AgeGroupOptions = ImmutableList.Create(
        "Young Child", "Child", "Teen", "Young Adult", Profile.DefaultAgeGroup);
}
