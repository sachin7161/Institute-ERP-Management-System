using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IContentQuestionService
    {
        Task<int>AddContentQuestion(ContentQuestionDto contentQuestion);
        Task<int>UpdateContentQuestion(ContentQuestionDto contentQuestion);
        Task<int>DeleteContentQuestion(int  questionId);
        Task<int>RestoreContentQuestion(int questionId);
        Task<List<ContentQuestionDto>> GetAllContentQuestions();
        Task<List<ContentQuestionDto>> GetDeletedQiestion();
        Task<ContentQuestionDto> GetContentQuestion(int questionId);
    }
}
