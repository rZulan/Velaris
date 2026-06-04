using Application.Common;
using Application.Common.Interfaces;
using MediatR;

namespace Application.Features.RecordLists.Commands
{
    public record RevertNoUploadCommand(int CategoryId) : IRequest<Result<object>>;
    public class RevertNoUploadCommandHandler : IRequestHandler<RevertNoUploadCommand, Result<object>>
    {
        private readonly IRecordListRepository _repository;
        public RevertNoUploadCommandHandler(IRecordListRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<object>> Handle(RevertNoUploadCommand request, CancellationToken cancellationToken)
        {
            var recordList = await _repository.GetLatestByCategoryId(request.CategoryId);

            if (recordList == null)
            {
                return Result<object>.Failure("No file found in this category.", System.Net.HttpStatusCode.NotFound);
            }

            if (recordList.IsDummy == false)
            {
                return Result<object>.Failure("The latest file in this category cannot be reverted.", System.Net.HttpStatusCode.BadRequest);
            }

            recordList.IsActive = false;

            await _repository.UpdateAsync(recordList);

            return Result<object>.Success(null, "Record List updated successfully");
        }
    }
}
