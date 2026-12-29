

namespace SurveyBasket.Contracts.Questions;

public record QuestionResponse(
    int id,
    string content,
    IEnumerable<AnswerResponse> Answers

    );