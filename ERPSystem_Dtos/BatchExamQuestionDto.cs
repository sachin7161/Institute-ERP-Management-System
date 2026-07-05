using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public class BatchExamQuestionDto
    {
        public int ExamQuestionId { get; set; }
        public int BatchExamId { get; set; }
        public int QuestionId { get; set; }
        public string QuestionName { get; set; }
        public int SubmittedOptionNumber {  get; set; }
    }
}
