using System.Data;
using Dapper;

namespace ProjectConnection.Core.Handlers;

public class GuidTypeHandler : SqlMapper.TypeHandler<Guid>
{
    public override void SetValue(IDbDataParameter parameter, Guid value)
    {
        parameter.Value = value.ToString();
        parameter.DbType = DbType.String;
    }

    public override Guid Parse(object value)
    {
        return value is Guid g ? g : Guid.Parse((string)value);
    }
}
