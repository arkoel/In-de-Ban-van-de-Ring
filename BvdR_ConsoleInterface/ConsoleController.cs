using BvdR_Lib;
using BvdR_Lib.Cards;
using BvdR_Lib.Game.Players;
using BvdR_Lib.Game.Scenarios;

namespace BvdR_ConsoleInterface
{
    internal class ConsoleController : BvdR_Lib.BvdR_UserInput
    {
        public ConsoleController() { }

        public Task<object> MakeChoice(object[] Options)
        {
            throw new NotImplementedException();
        }

        Task<BaseCard[]> BvdR_UserInput.ChooseCards(BaseCard[] cards, int amount)
        {
            throw new NotImplementedException();
        }

        Task<bool> BvdR_UserInput.ChooseForAPlayerToDiscardTwoCards()
        {
            throw new NotImplementedException();
        }

        Task<Scenario.PathType> BvdR_UserInput.ChoosePath(Scenario.PathType[] paths)
        {
            throw new NotImplementedException();
        }

        Task<Player> BvdR_UserInput.ChoosePlayer(Player[] players)
        {
            throw new NotImplementedException();
        }

        Task<int> BvdR_UserInput.ChooseShield(int amountOfShields)
        {
            throw new NotImplementedException();
        }

        Task<bool> BvdR_UserInput.ChooseToRoll()
        {
            throw new NotImplementedException();
        }

        Task<Player[]> BvdR_UserInput.DevideCardsBetweenPlayers(BaseCard[] cards)
        {
            throw new NotImplementedException();
        }
    }
}
