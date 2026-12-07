using DragonSpark.Model.Results;
using System.Data;

namespace DragonSpark.Application.AspNet.Entities.Transactions;

public interface ICurrentTransaction : IResult<IDbTransaction>;