

using AutoMapper;
using Bustan.Application.AI.RAG.DTOs;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class UserHistoryService : IUserHistoryService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly ICurrentUserService _currentUser;
        private readonly IMapper _mapper;
        public UserHistoryService(
            IUnitOfWorkRepository unit,
            ICurrentUserService currentUser,
            IMapper mapper)
        {
            _unit = unit;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        public async Task<List<ChatMessageDto>> AddUserHistoryAsync(string msg)
        {
            var userId = _currentUser.UserId;

            await _unit.UserHistoryRepository
                .AddAsync(new UserHistory()
                {
                    UserId = userId,
                    Role = "user",
                    Content = msg,
                    CreatedAt = DateTime.UtcNow,
                });

            await _unit.CompleteAsync();

            var recentHistoryQuery = _unit.UserHistoryRepository
                .FindAllAsQuarable(uh => uh.UserId == userId)
                .OrderByDescending(uh => uh.CreatedAt) 
                .Take(5);                              

            var recentHistoryList = recentHistoryQuery.ToList();

            var sortedHistory = recentHistoryList.OrderBy(uh => uh.CreatedAt);

            var userChatHistory = _mapper
                .Map<List<ChatMessageDto>>(sortedHistory);

            return userChatHistory;
        }
        public async Task AddUserHistoryFromModelAsync(string msg)
        { 
            var userId = _currentUser.UserId;

            await _unit.UserHistoryRepository
                .AddAsync(new UserHistory()
                {
                    UserId = userId,
                    Role = "model",
                    Content = msg,
                    CreatedAt = DateTime.UtcNow,
                });

            await _unit.CompleteAsync();
        }

        public Task<List<ChatMessageDto>> GetChatMessage()
        {
            var userId = _currentUser.UserId;

            var recentHistoryQuery = _unit.UserHistoryRepository
                .FindAllAsQuarable(uh => uh.UserId == userId)
                .OrderByDescending(uh => uh.CreatedAt)
                .Take(10);

            var recentHistoryList = recentHistoryQuery.ToList();

            var sortedHistory = recentHistoryList
                .OrderBy(uh => uh.CreatedAt);

            var userChatHistory = _mapper
                .Map<List<ChatMessageDto>>(sortedHistory);

            return Task.FromResult(userChatHistory);
        }

        public async Task DeleteUserMessageAsunc(string msgId)
        {
            var userId = _currentUser?.UserId;

            var msgToDelete = await _unit.UserHistoryRepository
                .FindAsync(uh => uh.Id == msgId && uh.UserId == userId);

            if(msgToDelete != null)
            {
                msgToDelete.IsDeleted = true;
                msgToDelete.DeletedAt = DateTime.UtcNow;
                _unit.UserHistoryRepository.Update(msgToDelete);
            }

            await _unit.CompleteAsync();
        }
    }
}
