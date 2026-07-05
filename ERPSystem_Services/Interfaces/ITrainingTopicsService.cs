using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface ITrainingTopicsService
    {
       
        Task<int>AddTrainingTopic(TrainingTopicDto TTopic);
        Task<int>UpdateTrainingTopic(TrainingTopicDto TTopic);
        Task<int> DeleteTrainingTopic(int TopicId);
        Task<int> RestoreTopic(int TopicId);
        Task<List<TrainingTopicDto>> GetAllTrainingeTopic();
        Task<List<TrainingTopicDto>> GetDeletedTrainingTopic();
        Task<TrainingTopicDto> GetTrainingTopic(int TopicId);
    }
}
