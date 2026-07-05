using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface ITopicContentsService
    {
        Task<int> AddContent(TopicContentDto Tcontent);
        Task<int> UpdateContent(TopicContentDto Tcontent);
        Task<int>DeleteContent(int  contentId);
        Task<int>RestoreContent(int contentId);
        Task<List<TopicContentDto>> GetAllContent();
        Task<List<TopicContentDto>> GetDeleteContetn();
        Task<TopicContentDto> GetContentById(int contentId);
        Task<List<TopicContentDto>> GetContentByTopicId(int topicId);
    }
}
