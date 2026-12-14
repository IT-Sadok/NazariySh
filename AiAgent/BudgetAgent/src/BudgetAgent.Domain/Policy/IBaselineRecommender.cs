using BudgetAgent.Domain.Models;

namespace BudgetAgent.Domain.Policy;

public interface IBaselineRecommender
{
    BaselineRecommendation Recommend(BudgetSnapshot snapshot);
}
