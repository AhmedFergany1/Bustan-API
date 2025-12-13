using AutoMapper;
using Bustan.Application.AI.RAG.DTOs;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class AdminHistoryService : IAdminHistoryService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly ICurrentUserService _currentUser;
        private readonly IMapper _mapper;
        public AdminHistoryService(
            IUnitOfWorkRepository unit,
            ICurrentUserService currentUser,
            IMapper mapper)
        {
            _unit = unit;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        public async Task<string> AddAdminHistoryAsync(string msg)
        {
            var adminId = _currentUser.UserId;

            var message = await _unit.AdminHistoryRepository
                .AddAsync(new AdminHistory()
                {
                    AdminId = adminId,
                    Role = "user",
                    Content = msg,
                    CreatedAt = DateTime.UtcNow,
                });

            await _unit.CompleteAsync();

            //var recentHistoryQuery = _unit.AdminHistoryRepository
            //    .FindAllAsQuarable(uh => uh.AdminId == adminId)
            //    .OrderByDescending(uh => uh.CreatedAt) 
            //    .Take(5);                              

            //var recentHistoryList = recentHistoryQuery.ToList();

            //var sortedHistory = recentHistoryList.OrderBy(uh => uh.CreatedAt);

            //var userChatHistory = _mapper
            //    .Map<List<ChatMessageDto>>(sortedHistory);

            return message.Id;
        }
        public async Task AddAdminHistoryFromModelAsync(string msg)
        { 
            var adminId = _currentUser.UserId;

            await _unit.AdminHistoryRepository
                .AddAsync(new AdminHistory()
                {
                    AdminId = adminId,
                    Role = "model",
                    Content = msg,
                    CreatedAt = DateTime.UtcNow,
                });

            await _unit.CompleteAsync();
        }

        public Task<List<ChatMessageDto>> GetChatMessage()
        {
            var adminId = _currentUser.UserId;

            var recentHistoryQuery = _unit.AdminHistoryRepository
                .FindAllAsQuarable(uh => uh.AdminId == adminId)
                .OrderByDescending(uh => uh.CreatedAt)
                .Take(100);

            var recentHistoryList = recentHistoryQuery.ToList();

            var sortedHistory = recentHistoryList
                .OrderBy(uh => uh.CreatedAt);

            var adminChatHistory = _mapper
                .Map<List<ChatMessageDto>>(sortedHistory);

            return Task.FromResult(adminChatHistory);
        }

        public async Task DeleteAdminMessageAsunc(string msgId)
        {
            var adminId = _currentUser?.UserId;

            var msgToDelete = await _unit.AdminHistoryRepository
                .FindAsync(uh => uh.Id == msgId && uh.AdminId == adminId);

            if(msgToDelete != null)
            {
                msgToDelete.IsDeleted = true;
                msgToDelete.DeletedAt = DateTime.UtcNow;
                _unit.AdminHistoryRepository.Update(msgToDelete);
            }

            await _unit.CompleteAsync();
        }
    }
}
