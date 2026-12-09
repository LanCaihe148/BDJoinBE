using BDJoinSN.Domain.Common;

namespace BDJoinSN.Domain;

public class Comment : BaseDomainModel<string>
{

    public string UserId { get; set; } = string.Empty;

    public string Body { get; set; } = string.Empty;

}
